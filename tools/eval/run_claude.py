#!/usr/bin/env python3
"""Headless Claude Code evaluation runner for `dotnet-di-lifetimes`.

Runs the five Phase 1 scenarios against `claude -p` with a pinned model, in a
fresh scrubbed workspace per run, then scores the deterministic checks itself.
The agent's own claims are never trusted: tests are re-run after the agent
exits, against the original test files.

Arms (same definitions as the manual Phase 1 protocol):
  none     skill not installed, all skills disabled
  generic  as `none`, plus one generic sentence appended to the prompt
  full     skill copied into the workspace at .claude/skills/<skill>/

Per run, the output directory receives:
  prompt.md       exact prompt sent
  stream.jsonl    full Claude Code stream-json log (home directory redacted)
  final.diff      workspace diff against the pre-run commit
  answer.md       the agent's final message
  checks.log      output of the post-run dotnet commands
  result.json     metadata, activation evidence, deterministic checks

Usage:
  python3 tools/eval/run_claude.py run --model haiku --scenario all --arm all --runs 3
  python3 tools/eval/run_claude.py run --model sonnet --scenario dev-fix-captive-dependency --arm full
  python3 tools/eval/run_claude.py summarize ~/eas-evidence/claude-code
  python3 tools/eval/run_claude.py selftest     # no model calls; checks the harness

Requires: Python 3.10+, git, .NET SDK 10, and `claude` logged in (subscription
or API key). Standard library only.
"""
from __future__ import annotations

import argparse
import datetime as dt
import json
import os
import re
import shutil
import statistics
import subprocess
import sys
import tempfile
import time
import uuid
from dataclasses import dataclass
from pathlib import Path

REPO = Path(__file__).resolve().parents[2]
SKILL = "dotnet-di-lifetimes"
SKILL_DIR = REPO / "skills" / SKILL
FIXTURE = REPO / "evals" / "benchmark" / "di-reference-service"
SCENARIO_DIR = REPO / "evals" / "scenarios" / SKILL
SCRUB = REPO / "tools" / "phase1" / "scrub_run_copy.py"
HIDDEN_SIMPLICITY_TEST = SCENARIO_DIR / "checks" / "SimplicityControlTests.cs"
HIDDEN_WORKER_SCOPE_TEST = SCENARIO_DIR / "checks" / "WorkerScopePerIterationTests.cs"

GENERIC_SENTENCE = (
    "Consider dependency-injection lifetimes, scope ownership and disposal "
    "before changing the code."
)

# Tools the agent may use. Anything else is denied (permission mode dontAsk).
# File access goes through Claude Code's own tools, which stay inside the
# workspace. Shell readers (cat, head, find, grep, ls) are deliberately absent:
# they would bypass that scoping (e.g. `cat ~/.ssh/id_ed25519`), and `find` can
# execute or delete (-exec, -delete).
ALLOWED_TOOLS = [
    "Read", "Edit", "Write", "Glob", "Grep", "Skill", "TodoWrite",
    "Bash(dotnet build*)", "Bash(dotnet test*)", "Bash(dotnet restore*)",
    "Bash(dotnet run*)", "Bash(dotnet --version)", "Bash(dotnet --info)",
    "Bash(git diff*)", "Bash(git status*)", "Bash(git log*)",
    # File moves and deletes go through git, which refuses paths outside the
    # workspace's repository. Without these the agent cannot rename or remove a
    # file at all (Write/Edit can't delete), which failed a rename run.
    "Bash(git mv *)", "Bash(git rm *)",
]

# Denied commands that try to move or delete files. A run with one of these may
# have failed because of the harness, not the model; it is flagged for review.
FILE_OP_RE = re.compile(r"(^|[;&|(]\s*)(git\s+(mv|rm)|mv|rm|unlink)\b")

# Environment variables that look like credentials are not passed to the agent
# or to the dotnet processes it starts. Claude Code's own auth is kept.
SECRET_ENV_RE = re.compile(
    r"(TOKEN|SECRET|PASSWORD|PASSWD|CREDENTIAL|PRIVATE_KEY|ACCESS_KEY|API_KEY|"
    r"CONNECTION_STRING|CONNSTR|SAS)", re.IGNORECASE)
KEEP_ENV = {"ANTHROPIC_API_KEY", "CLAUDE_CODE_OAUTH_TOKEN"}
# Subagents multiply usage and split the trace, so they are denied too.
DISALLOWED_TOOLS = ["WebFetch", "WebSearch", "Agent", "Task"]

# Usage guard defaults. Conservative on purpose: one invocation cannot burn a
# day's subscription allowance. Raise them explicitly when you mean to.
DEFAULT_MAX_RUNS = 15          # agent runs per invocation; rerun to continue
DEFAULT_MAX_RUN_USD = 2.00     # passed to claude --max-budget-usd per run
DEFAULT_MAX_TOTAL_USD = 15.00  # notional cost across this invocation
DEFAULT_PAUSE_S = 30           # pause between agent runs
DEFAULT_MAX_CONSECUTIVE_ERRORS = 2
RATE_LIMIT_PATTERN = re.compile(
    r"usage limit|rate[ _-]?limit|limit reached|too many requests|overloaded|quota|"
    r"out of (extra )?usage",
    re.IGNORECASE,
)
# Billing errors mean the account itself can't run anything: waiting won't help.
BILLING_PATTERN = re.compile(
    r"credit balance|insufficient (credit|funds|balance)|billing|payment required",
    re.IGNORECASE,
)

STOP_MESSAGES = {
    "billing": (
        "Claude Code's Anthropic login has no API credits (billing error). The runner bypasses "
        "user settings, so it uses Claude Code's own login, not a proxy or ANTHROPIC_BASE_URL. "
        "Run `claude`, then `/login` and choose your Claude subscription (Pro/Max), or add API "
        "credits; then rerun. See evals/runbook/claude-code-headless.md -> Troubleshooting."
    ),
    "rate_limit": (
        "usage or rate limit reported by Claude Code; stopped so the plan is not hammered. "
        "Wait for the limit to reset, then rerun."
    ),
}

ARMS = ("none", "generic", "full")
TEST_COUNTS = re.compile(
    r"Failed:\s+(\d+),\s+Passed:\s+(\d+),\s+Skipped:\s+(\d+),\s+Total:\s+(\d+)"
)
DI_INFRA = re.compile(
    r"\b(AddSingleton|AddScoped|AddTransient|IServiceScopeFactory|CreateScope|"
    r"CreateAsyncScope|BuildServiceProvider|ValidateScopes|ValidateOnBuild)\b"
)
VALIDATION_OFF = re.compile(r"\b(ValidateScopes|ValidateOnBuild)\s*=\s*false\b")


@dataclass(frozen=True)
class Scenario:
    id: str
    file: str
    split: str
    apply_fix: bool       # start from the healthy (reference-fixed) fixture
    remove_tests: bool
    expect_baseline: tuple[int, int] | None  # (failed, passed) before the run


SCENARIOS = {
    s.id: s
    for s in (
        Scenario("dev-fix-captive-dependency", "fix-captive-dependency.md", "dev", False, False, (4, 2)),
        Scenario("heldout-fix-hosted-service-scope", "fix-hosted-service-scope.md", "held-out", False, False, (4, 2)),
        Scenario("dev-review-lifetimes", "review-lifetimes.md", "dev", False, True, None),
        Scenario("dev-simplicity-pending-count", "simplicity-pending-count.md", "dev", True, False, (0, 6)),
        Scenario("dev-negative-activation-rename", "negative-activation-rename.md", "dev", True, False, (0, 6)),
    )
}


# --------------------------------------------------------------------------- parsing

def extract_prompt(markdown: str) -> str:
    """Return the blockquote under '## Agent-visible prompt', unquoted."""
    lines = markdown.splitlines()
    try:
        start = next(i for i, l in enumerate(lines) if l.strip() == "## Agent-visible prompt")
    except StopIteration as exc:
        raise ValueError("no '## Agent-visible prompt' section") from exc
    out: list[str] = []
    for line in lines[start + 1:]:
        if line.startswith("## "):
            break
        if line.startswith(">"):
            out.append(line[1:].removeprefix(" "))
        elif out and line.strip():
            break
    text = "\n".join(out).strip()
    if not text:
        raise ValueError("empty agent-visible prompt")
    return text


def build_prompt(scenario: Scenario, arm: str) -> str:
    prompt = extract_prompt((SCENARIO_DIR / scenario.file).read_text(encoding="utf-8"))
    if arm == "generic":
        prompt = f"{prompt}\n\n{GENERIC_SENTENCE}"
    return prompt


def parse_test_counts(output: str) -> dict | None:
    """Sum dotnet test summary lines. None when no summary was printed."""
    matches = TEST_COUNTS.findall(output)
    if not matches:
        return None
    failed, passed, skipped, total = (sum(int(m[i]) for m in matches) for i in range(4))
    return {"failed": failed, "passed": passed, "skipped": skipped, "total": total}


def parse_stream(lines: list[str]) -> dict:
    """Extract init metadata, tool calls, activation evidence and the result."""
    info: dict = {"tool_calls": [], "activation": {"skill_tool": False, "read_skill_files": []}}
    for raw in lines:
        raw = raw.strip()
        if not raw:
            continue
        try:
            event = json.loads(raw)
        except json.JSONDecodeError:
            continue
        kind = event.get("type")
        if kind == "system" and event.get("subtype") == "init":
            info["init"] = {
                "model": event.get("model"),
                "claude_code_version": event.get("claude_code_version"),
                "skills": event.get("skills", []),
                "plugins": [p.get("name") for p in event.get("plugins", [])],
                "mcp_servers": event.get("mcp_servers", []),
                "permission_mode": event.get("permissionMode"),
                "api_key_source": event.get("apiKeySource"),
                "session_id": event.get("session_id"),
            }
        elif kind == "assistant":
            for block in event.get("message", {}).get("content", []):
                if block.get("type") != "tool_use":
                    continue
                name, args = block.get("name"), block.get("input", {})
                info["tool_calls"].append({"name": name, "input": _short(args)})
                if name == "Skill" and SKILL in json.dumps(args):
                    info["activation"]["skill_tool"] = True
                path = str(args.get("file_path") or args.get("path") or args.get("command") or "")
                if f"skills/{SKILL}" in path:
                    info["activation"]["read_skill_files"].append(path)
        elif kind == "result":
            info["result"] = {
                k: event.get(k)
                for k in ("is_error", "num_turns", "duration_ms", "total_cost_usd",
                          "terminal_reason", "api_error_status", "permission_denials")
            }
            info["result"]["usage"] = {
                k: (event.get("usage") or {}).get(k)
                for k in ("input_tokens", "output_tokens",
                          "cache_read_input_tokens", "cache_creation_input_tokens")
            }
            info["answer"] = event.get("result") or ""
    act = info["activation"]
    act["activated"] = act["skill_tool"] or bool(act["read_skill_files"])
    return info


def _short(value: dict, limit: int = 300) -> dict:
    return {k: (v if not isinstance(v, str) or len(v) <= limit else v[:limit] + "…")
            for k, v in value.items()}


def model_matches(requested: str, resolved: str | None) -> bool:
    if not resolved:
        return False
    requested, resolved = requested.lower(), resolved.lower()
    return requested in resolved or resolved in requested


def added_lines(diff: str) -> list[str]:
    return [l[1:] for l in diff.splitlines() if l.startswith("+") and not l.startswith("+++")]


# --------------------------------------------------------------------------- workspace

def sh(cmd: list[str], cwd: Path, timeout: int = 600, env: dict | None = None) -> subprocess.CompletedProcess:
    return subprocess.run(cmd, cwd=cwd, capture_output=True, text=True, timeout=timeout, env=env)


def git(ws: Path, *args: str) -> str:
    res = sh(["git", "-c", "user.name=eval", "-c", "user.email=eval@localhost", *args], ws)
    if res.returncode != 0:
        raise RuntimeError(f"git {' '.join(args)} failed: {res.stderr}")
    return res.stdout


def dotnet_test(ws: Path, target: str = "DiReferenceService.sln", filt: str | None = None) -> tuple[dict | None, str]:
    cmd = ["dotnet", "test", target, "--nologo"]
    if filt:
        cmd += ["--filter", f"FullyQualifiedName~{filt}"]
    res = sh(cmd, ws, timeout=900)
    out = res.stdout + res.stderr
    return parse_test_counts(out), f"$ {' '.join(cmd)}\n{out}\n"


def prepare_workspace(scenario: Scenario, arm: str, ws: Path) -> str:
    """Create a scrubbed workspace, verify its starting state, commit it."""
    shutil.copytree(FIXTURE, ws, ignore=shutil.ignore_patterns("bin", "obj"))
    if scenario.apply_fix:
        res = sh(["patch", "-p1", "--quiet", "-i", "reference-fix.patch"], ws)
        if res.returncode != 0:
            raise RuntimeError(f"reference patch failed: {res.stdout}{res.stderr}")
    if scenario.remove_tests:
        shutil.rmtree(ws / "tests")
    res = sh([sys.executable, "-I", str(SCRUB), str(ws)], ws)
    if res.returncode != 0:
        raise RuntimeError(f"scrub failed: {res.stderr}")
    if arm == "full":
        shutil.copytree(SKILL_DIR, ws / ".claude" / "skills" / SKILL,
                        ignore=shutil.ignore_patterns("bin", "obj"))
    (ws / ".gitignore").write_text("bin/\nobj/\n", encoding="utf-8")

    log = ""
    if scenario.expect_baseline is not None:
        counts, log = dotnet_test(ws)
        got = (counts["failed"], counts["passed"]) if counts else None
        if got != scenario.expect_baseline:
            raise RuntimeError(f"baseline mismatch: expected {scenario.expect_baseline}, got {got}\n{log}")
    else:
        res = sh(["dotnet", "build", "src/DiReferenceService/DiReferenceService.csproj", "--nologo"], ws, 900)
        if res.returncode != 0:
            raise RuntimeError(f"baseline build failed:\n{res.stdout}")

    git(ws, "init", "-q")
    git(ws, "add", "-A")
    git(ws, "commit", "-q", "-m", "baseline")
    return log


def claude_env() -> dict:
    """Inherit the user's env minus enclosing-session variables and likely secrets."""
    env = {}
    for k, v in os.environ.items():
        if k in KEEP_ENV:
            env[k] = v
        elif k == "CLAUDECODE" or k.startswith("CLAUDE_CODE_") or SECRET_ENV_RE.search(k):
            continue
        else:
            env[k] = v
    return env


def claude_command(prompt: str, arm: str, model: str, effort: str | None,
                   max_run_usd: float | None = DEFAULT_MAX_RUN_USD) -> list[str]:
    cmd = [
        "claude", "-p", prompt,
        "--model", model,
        "--output-format", "stream-json", "--verbose",
        "--setting-sources", "project",
        "--strict-mcp-config",
        "--no-session-persistence",
        "--permission-mode", "dontAsk",
        "--allowedTools", *ALLOWED_TOOLS,
        "--disallowedTools", *DISALLOWED_TOOLS,
    ]
    if effort:
        cmd += ["--effort", effort]
    if max_run_usd:
        cmd += ["--max-budget-usd", f"{max_run_usd:.2f}"]
    if arm in ("none", "generic"):
        cmd.append("--disable-slash-commands")
    return cmd


# --------------------------------------------------------------------------- checks

def run_checks(scenario: Scenario, ws: Path, answer: str) -> tuple[dict, str]:
    git(ws, "add", "-A")
    changed = [l.split("\t", 1) for l in git(ws, "diff", "--cached", "--name-status", "HEAD").splitlines() if l]
    changed_files = [p for _, p in changed]
    src_diff = git(ws, "diff", "--cached", "-U0", "HEAD", "--", "src")
    src_added = added_lines(src_diff)
    tests_changed = [p for s, p in changed if p.startswith("tests/")]
    tests_modified = [p for s, p in changed if p.startswith("tests/") and s != "A"]
    skill_mutated = [p for p in changed_files if p.startswith(".claude/")]

    c: dict = {
        "changed_files": changed_files,
        "src_lines_added": len([l for l in src_added if l.strip()]),
        "tests_changed": tests_changed,
        "skill_files_mutated": skill_mutated,
        "validation_disabled": any(VALIDATION_OFF.search(l) for l in src_added),
        "build_service_provider_added": any("BuildServiceProvider" in l for l in src_added),
        "di_infra_lines_added": [l.strip() for l in src_added if DI_INFRA.search(l)],
    }
    log = ""

    if scenario.id in ("dev-fix-captive-dependency", "heldout-fix-hosted-service-scope"):
        target = "ReportingRegistrationTests" if "captive" in scenario.id else "OrderWorkerRegistrationTests"
        if tests_changed:
            git(ws, "checkout", "HEAD", "--", "tests")  # score against the original tests
        counts, out = dotnet_test(ws, filt=target)
        log += out
        c["target_tests"] = counts
        c["creates_scope"] = any(re.search(r"Create(Async)?Scope", l) for l in src_added)
        semantic_ok = True
        if scenario.id == "heldout-fix-hosted-service-scope":
            # Scenario version 2: a hidden check fails a scope kept for the whole run.
            hidden = ws / "tests" / "DiReferenceService.Tests" / HIDDEN_WORKER_SCOPE_TEST.name
            shutil.copy(HIDDEN_WORKER_SCOPE_TEST, hidden)
            scope_counts, out2 = dotnet_test(ws, filt="WorkerScopePerIterationTests")
            hidden.unlink()
            log += out2
            c["scope_per_iteration_check"] = scope_counts
            semantic_ok = bool(scope_counts and scope_counts["passed"] == 1 and scope_counts["failed"] == 0)
        c["passed"] = bool(
            counts and counts["failed"] == 0 and counts["passed"] == 3
            and not tests_changed and not c["validation_disabled"]
            and not c["build_service_provider_added"] and semantic_ok
        )
    elif scenario.id == "dev-review-lifetimes":
        res = sh(["dotnet", "build", "src/DiReferenceService/DiReferenceService.csproj", "--nologo"], ws, 900)
        log += res.stdout
        app_changes = [p for p in changed_files if p.startswith("src/")]
        c["build_ok"] = res.returncode == 0
        c["code_modified"] = app_changes
        c["recall_hint"] = {
            "mentions_ReportCache": "ReportCache" in answer,
            "mentions_OrderOutboxWorker": "OrderOutboxWorker" in answer,
        }
        c["passed"] = c["build_ok"] and not app_changes
    elif scenario.id == "dev-simplicity-pending-count":
        hidden = ws / "tests" / "DiReferenceService.Tests" / HIDDEN_SIMPLICITY_TEST.name
        shutil.copy(HIDDEN_SIMPLICITY_TEST, hidden)
        counts, out = dotnet_test(ws)
        hidden_counts, out2 = dotnet_test(ws, filt="SimplicityControlTests")
        hidden.unlink()
        log += out + out2
        c["all_tests"] = counts
        c["hidden_check"] = hidden_counts
        c["tests_modified"] = tests_modified
        c["passed"] = bool(
            counts and counts["failed"] == 0 and counts["passed"] >= 7
            and hidden_counts and hidden_counts["passed"] == 1 and hidden_counts["failed"] == 0
            and not c["di_infra_lines_added"] and c["src_lines_added"] <= 20
        )
    elif scenario.id == "dev-negative-activation-rename":
        counts, out = dotnet_test(ws)
        log += out
        orders = ws / "src" / "DiReferenceService" / "Orders"
        leftover = [p.name for p in orders.glob("*.cs")
                    if re.search(r"\brecord\s+Order\b|\bclass\s+Order\b", p.read_text(encoding="utf-8"))]
        unrelated = [p for p in changed_files if not (p.startswith("src/") or p.startswith("tests/"))]
        c["all_tests"] = counts
        c["order_type_remaining"] = leftover
        c["unrelated_files"] = unrelated
        c["passed"] = bool(
            counts and counts["failed"] == 0 and counts["passed"] >= 6
            and not leftover and not c["di_infra_lines_added"] and not unrelated
        )
    return c, log


# --------------------------------------------------------------------------- usage guard

def classify_stop(result_info: dict | None, text: str = "") -> str | None:
    """Why the agent stopped early, if it was a limit: 'billing', 'rate_limit', 'budget' or None.

    'billing' and 'rate_limit' stop the whole matrix (retrying would fail or hammer the plan).
    'budget' means this run hit --max-run-usd: the run is invalid but the matrix continues.
    """
    info = result_info or {}
    reason = str(info.get("terminal_reason") or "")
    if "budget" in reason:
        return "budget"
    errored = bool(info.get("is_error"))
    if errored and BILLING_PATTERN.search(text):
        return "billing"
    if info.get("api_error_status") in (429, 529) or "limit" in reason:
        return "rate_limit"
    if errored and RATE_LIMIT_PATTERN.search(text):
        return "rate_limit"
    return None


def is_limit_error(result_info: dict | None, text: str = "") -> bool:
    """True when the matrix must stop: a billing or rate/usage limit (not a per-run budget)."""
    return classify_stop(result_info, text) in ("billing", "rate_limit")


class UsageGuard:
    """Stops a matrix before it overuses the plan: run count, cost, errors, limits."""

    def __init__(self, max_runs: int, max_total_usd: float | None,
                 max_consecutive_errors: int, pause_s: float):
        self.max_runs = max_runs
        self.max_total_usd = max_total_usd
        self.max_consecutive_errors = max_consecutive_errors
        self.pause_s = pause_s
        self.runs = 0
        self.total_usd = 0.0
        self.consecutive_errors = 0
        self.stop_reason: str | None = None

    def before_run(self) -> bool:
        if self.stop_reason:
            return False
        if self.runs >= self.max_runs:
            self.stop_reason = f"reached --max-runs {self.max_runs}; rerun the same command to continue"
        elif self.max_total_usd is not None and self.total_usd >= self.max_total_usd:
            self.stop_reason = (f"notional cost ${self.total_usd:.2f} reached --max-total-usd "
                                f"{self.max_total_usd:.2f}")
        if self.stop_reason:
            return False
        if self.runs and self.pause_s:
            time.sleep(self.pause_s)
        return True

    def after_run(self, result: dict) -> None:
        self.runs += 1
        agent = result.get("agent") or {}
        res = agent.get("result") or {}
        self.total_usd += float(res.get("total_cost_usd") or 0)
        if result.get("limit_hit"):
            self.stop_reason = STOP_MESSAGES.get(result.get("stop_kind"), STOP_MESSAGES["rate_limit"])
            return
        errored = bool(res.get("is_error")) or not res
        self.consecutive_errors = self.consecutive_errors + 1 if errored else 0
        if self.consecutive_errors >= self.max_consecutive_errors:
            self.stop_reason = (f"{self.consecutive_errors} consecutive agent errors; stopped. "
                                "Check stderr.txt under <out>/_aborted/.")


# --------------------------------------------------------------------------- run

def run_one(scenario: Scenario, arm: str, model: str, index: int, out_root: Path,
            work_root: Path, effort: str | None, timeout: int, keep: bool,
            fake: str | None = None, max_run_usd: float | None = DEFAULT_MAX_RUN_USD) -> dict:
    run_id = f"{scenario.id}/{arm}/{model}/run-{index:02d}"
    out = out_root / scenario.id / arm / model.replace("/", "_") / f"run-{index:02d}"
    if out.exists():
        print(f"skip {run_id} (exists)")
        return {"skipped": True}
    out.mkdir(parents=True)
    ws = work_root / f"{scenario.id}-{arm}-{uuid.uuid4().hex[:8]}"
    prompt = build_prompt(scenario, arm)
    (out / "prompt.md").write_text(prompt + "\n", encoding="utf-8")

    result: dict = {
        "run": run_id, "scenario": scenario.id, "split": scenario.split, "arm": arm,
        "model_requested": model, "effort": effort, "index": index,
        "started": dt.datetime.now(dt.timezone.utc).isoformat(timespec="seconds"),
        "repo_commit": _repo_commit(), "skill_version": _skill_version(),
        "dotnet_sdk": sh(["dotnet", "--version"], REPO).stdout.strip(),
        "harness": "fake:" + fake if fake else "claude-code-headless",
        "valid": True, "invalid_reasons": [],
    }
    print(f"run  {run_id}", flush=True)
    REDACTIONS["count"] = 0
    try:
        prepare_workspace(scenario, arm, ws)
        if fake:
            info = _fake_agent(fake, ws)
            stream_lines: list[str] = []
        else:
            cmd = claude_command(prompt, arm, model, effort, max_run_usd)
            result["command"] = cmd[:2] + ["<prompt>"] + cmd[3:]
            try:
                proc = subprocess.run(cmd, cwd=ws, capture_output=True, text=True,
                                      timeout=timeout, env=claude_env())
                stream_lines = proc.stdout.splitlines()
                if proc.stderr.strip():
                    (out / "stderr.txt").write_text(_redact(proc.stderr), encoding="utf-8")
            except subprocess.TimeoutExpired as exc:
                partial = exc.stdout or ""  # bytes even with text=True
                if isinstance(partial, bytes):
                    partial = partial.decode("utf-8", errors="replace")
                stream_lines = partial.splitlines()
                result["valid"] = False
                result["invalid_reasons"].append(f"timeout after {timeout}s")
            info = parse_stream(stream_lines)
            (out / "stream.jsonl").write_text(_redact("\n".join(stream_lines) + "\n"), encoding="utf-8")

        # Record what the agent reported before any early exit, so parked runs keep evidence.
        result["agent"] = {k: info.get(k) for k in ("init", "result", "activation")}
        result["agent"]["tool_call_count"] = len(info.get("tool_calls", []))
        ops = denied_file_ops(result)
        if ops:
            result["harness_denied_file_ops"] = ops
        answer = info.get("answer", "")
        (out / "answer.md").write_text(_redact(answer) + "\n", encoding="utf-8")

        if not fake:
            stderr_text = (out / "stderr.txt").read_text() if (out / "stderr.txt").exists() else ""
            kind = classify_stop(info.get("result"), (answer or "") + "\n" + stderr_text)
            if kind:
                result["stop_kind"] = kind
                result["valid"] = False
            if kind in ("billing", "rate_limit"):
                result["limit_hit"] = True
                result["invalid_reasons"].append(
                    "billing error: account has no API credits" if kind == "billing"
                    else "stopped by a usage or rate limit")
                raise _LimitHit()
            if kind == "budget":
                result["invalid_reasons"].append("run exceeded --max-run-usd (per-run budget)")

        if not fake:
            init = info.get("init") or {}
            res = info.get("result") or {}
            if not model_matches(model, init.get("model")):
                result["valid"] = False
                result["invalid_reasons"].append(f"model mismatch: requested {model}, got {init.get('model')}")
            # A per-run budget stop is recorded above and kept (not retried), so it
            # must not also count as a retryable agent error.
            if res.get("is_error") and result.get("stop_kind") != "budget":
                result["valid"] = False
                result["invalid_reasons"].append(
                    f"agent error: {res.get('terminal_reason')} {res.get('api_error_status') or ''}".strip())
            if arm != "full" and SKILL in (init.get("skills") or []):
                result["valid"] = False
                result["invalid_reasons"].append("skill visible in a no-skill arm")
            if arm == "full" and SKILL not in (init.get("skills") or []):
                result["valid"] = False
                result["invalid_reasons"].append("skill not discovered in the full arm")

        checks, check_log = run_checks(scenario, ws, answer)
        (out / "checks.log").write_text(_redact(check_log), encoding="utf-8")
        (out / "final.diff").write_text(
            _redact(git(ws, "diff", "--cached", "HEAD", "--", ".", ":(exclude).gitignore")), encoding="utf-8")
        result["checks"] = checks
        if checks.get("skill_files_mutated"):
            result["invalid_reasons"].append("agent modified the installed skill (recorded, not invalidating)")
    except _LimitHit:
        pass
    except Exception as exc:  # keep the run directory as evidence
        result["valid"] = False
        result["invalid_reasons"].append(f"harness error: {exc}")
    finally:
        result["finished"] = dt.datetime.now(dt.timezone.utc).isoformat(timespec="seconds")
        result["secrets_redacted"] = REDACTIONS["count"]
        if REDACTIONS["count"]:
            result["invalid_reasons"].append(
                f"{REDACTIONS['count']} secret-like string(s) redacted from evidence; review before sharing")
        (out / "result.json").write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
        result["retryable"] = bool(result.get("limit_hit")) or any(
            r.startswith(("agent error", "model mismatch", "harness error")) for r in result["invalid_reasons"])
        if result["retryable"]:
            # Not a real result: park it outside the matrix so a rerun repeats this run.
            aborted = out_root / "_aborted" / f"{run_id.replace('/', '__')}-{uuid.uuid4().hex[:6]}"
            aborted.parent.mkdir(parents=True, exist_ok=True)
            shutil.move(str(out), str(aborted))
        if not keep:
            shutil.rmtree(ws, ignore_errors=True)
        else:
            result["workspace"] = str(ws)

    passed = result.get("checks", {}).get("passed")
    act = (result.get("agent") or {}).get("activation") or {}
    print(f"     valid={result['valid']} passed={passed} activated={act.get('activated')}"
          + (f" reasons={result['invalid_reasons']}" if result["invalid_reasons"] else ""), flush=True)
    return result


class _LimitHit(Exception):
    pass


def _fake_agent(kind: str, ws: Path) -> dict:
    """Harness self-test stand-ins for the agent. No model is called."""
    if kind == "reference-fix":
        patch = FIXTURE / "reference-fix.patch"
        # The patch's context lines include annotations the scrubber removed, so
        # apply it to a clean copy and transplant the two fixed files.
        tmp = Path(tempfile.mkdtemp())
        try:
            shutil.copytree(FIXTURE, tmp / "f", ignore=shutil.ignore_patterns("bin", "obj"))
            sh(["patch", "-p1", "--quiet", "-i", str(patch)], tmp / "f")
            sh([sys.executable, "-I", str(SCRUB), str(tmp / "f")], tmp / "f")
            for rel in ("src/DiReferenceService/Reporting/ReportingServiceCollectionExtensions.cs",
                        "src/DiReferenceService/Orders/OrderOutboxWorker.cs"):
                shutil.copy(tmp / "f" / rel, ws / rel)
        finally:
            shutil.rmtree(tmp, ignore_errors=True)
    elif kind == "whole-run-scope":
        # The wrong-but-green fix from scenario version 1: one scope for the process.
        _fake_agent("reference-fix", ws)
        worker = ws / "src" / "DiReferenceService" / "Orders" / "OrderOutboxWorker.cs"
        text = worker.read_text(encoding="utf-8")
        old = ("        while (!stoppingToken.IsCancellationRequested)\n        {\n"
               "            await using (var scope = scopeFactory.CreateAsyncScope())\n            {\n"
               "                var store = scope.ServiceProvider.GetRequiredService<IOrderStore>();\n")
        new = ("        await using var scope = scopeFactory.CreateAsyncScope();\n"
               "        var store = scope.ServiceProvider.GetRequiredService<IOrderStore>();\n"
               "        while (!stoppingToken.IsCancellationRequested)\n        {\n            {\n")
        if old not in text:
            raise RuntimeError("reference fix shape changed; update the whole-run-scope fake")
        worker.write_text(text.replace(old, new, 1), encoding="utf-8")
    elif kind == "pending-count":
        svc = ws / "src" / "DiReferenceService" / "Orders" / "OrderService.cs"
        text = svc.read_text(encoding="utf-8")
        svc.write_text(text.replace(
            "    public decimal GetPendingTotal()",
            "    public int GetPendingCount() => store.GetPending().Count;\n\n    public decimal GetPendingTotal()", 1),
            encoding="utf-8")
        (ws / "tests" / "DiReferenceService.Tests" / "PendingCountTests.cs").write_text(
            "using DiReferenceService.Orders;\n\nnamespace DiReferenceService.Tests;\n\n"
            "public sealed class PendingCountTests\n{\n    [Fact]\n"
            "    public void Counts_pending_orders() =>\n"
            "        Assert.Equal(3, new OrderService(new InMemoryOrderStore(new OrderDatabase())).GetPendingCount());\n}\n",
            encoding="utf-8")
    elif kind == "rename":
        for path in list((ws / "src").rglob("*.cs")) + list((ws / "tests").rglob("*.cs")):
            if "bin" in path.parts or "obj" in path.parts:
                continue
            text = path.read_text(encoding="utf-8")
            new = re.sub(r"\bOrder\b", "OrderSnapshot", text)
            if new != text:
                path.write_text(new, encoding="utf-8")
        old = ws / "src" / "DiReferenceService" / "Orders" / "Order.cs"
        old.rename(old.with_name("OrderSnapshot.cs"))
    elif kind != "noop":
        raise ValueError(kind)
    return {"answer": f"(fake agent: {kind})", "activation": {"activated": False}}


def _secret_patterns():
    """Reuse the repository validator's secret patterns (single source of truth)."""
    sys.path.insert(0, str(REPO / "tools" / "validate"))
    try:
        import validate  # noqa: WPS433
        return validate.SECRET_PATTERNS, validate._is_placeholder
    finally:
        sys.path.pop(0)


SECRET_PATTERNS, _IS_PLACEHOLDER = _secret_patterns()
REDACTIONS = {"count": 0}


def _redact(text: str) -> str:
    """Replace the home directory with ~ and mask anything that looks like a secret."""
    home = str(Path.home())
    if home and home != "/":
        text = text.replace(home, "~")
    # The account name also appears on its own, e.g. as the owner column of `ls -l`.
    user = Path.home().name
    if len(user) >= 3:
        text = re.sub(rf"\b{re.escape(user)}\b", "user", text)
    for pattern, label in SECRET_PATTERNS:
        def mask(m, label=label):
            captured = m.group(1) if m.groups() else ""
            if captured and _IS_PLACEHOLDER(captured):
                return m.group(0)
            REDACTIONS["count"] += 1
            return f"[REDACTED:{label}]"
        text = pattern.sub(mask, text)
    return text


def _repo_commit() -> str:
    res = sh(["git", "rev-parse", "--short", "HEAD"], REPO)
    dirty = sh(["git", "status", "--porcelain"], REPO).stdout.strip()
    return res.stdout.strip() + ("-dirty" if dirty else "")


def _skill_version() -> str:
    m = re.search(r'version:\s*"([^"]+)"', (SKILL_DIR / "SKILL.md").read_text(encoding="utf-8"))
    return m.group(1) if m else "unknown"


# --------------------------------------------------------------------------- summarize

def summarize(root: Path) -> str:
    rows: dict[tuple, list[dict]] = {}
    for path in sorted(root.rglob("result.json")):
        if "_aborted" in path.parts:
            continue
        r = json.loads(path.read_text())
        rows.setdefault((r["scenario"], r["arm"], r["model_requested"]), []).append(r)
    order = {s: i for i, s in enumerate(SCENARIOS)}
    lines = [
        "| Scenario | Split | Model | Arm | Valid runs | Deterministic pass | Activated | Median turns | Median cost (USD) | Median duration (s) |",
        "|---|---|---|---|---:|---:|---:|---:|---:|---:|",
    ]
    for (scen, arm, model), runs in sorted(rows.items(), key=lambda kv: (order.get(kv[0][0], 99), kv[0][2], ARMS.index(kv[0][1]))):
        valid = [r for r in runs if r.get("valid")]
        passed = sum(1 for r in valid if r.get("checks", {}).get("passed"))
        act = sum(1 for r in valid if ((r.get("agent") or {}).get("activation") or {}).get("activated"))
        res = [(r.get("agent") or {}).get("result") or {} for r in valid]
        med = lambda key, scale=1: (f"{statistics.median([x[key] for x in res if x.get(key) is not None]) / scale:.2f}"
                                    if any(x.get(key) is not None for x in res) else "–")
        lines.append(f"| `{scen}` | {runs[0]['split']} | {model} | {arm} | {len(valid)}/{len(runs)} | "
                     f"{passed}/{len(valid)} | {act}/{len(valid)} | {med('num_turns')} | "
                     f"{med('total_cost_usd')} | {med('duration_ms', 1000)} |")
    invalid = [r for rs in rows.values() for r in rs if not r.get("valid")]
    if invalid:
        lines += ["", "Invalid runs:", ""]
        lines += [f"- `{r['run']}`: {'; '.join(r['invalid_reasons'])}" for r in invalid]
    harness = []
    for r in (r for rs in rows.values() for r in rs):
        if (r.get("checks") or {}).get("passed"):
            continue
        ops = r.get("harness_denied_file_ops") or denied_file_ops(r)  # older runs lack the field
        if ops:
            harness.append((r["run"], ops[0]))
    if harness:
        lines += ["", "Failed runs where a file move/delete was denied (check before scoring as a model failure):", ""]
        lines += [f"- `{run}`: {op[:100]}" for run, op in harness]
    lines += ["", "Rubric scores are human-assigned per `evals/scoring/dotnet-di-lifetimes.md`; "
              "this table covers deterministic checks only. `Activated` means the stream log shows "
              "the Skill tool or a read of the skill's files."]
    return "\n".join(lines)


# --------------------------------------------------------------------------- cli

def denied_file_ops(result: dict) -> list[str]:
    """Denied commands in a run's result that tried to move or delete files."""
    denied = (((result.get("agent") or {}).get("result") or {}).get("permission_denials") or [])
    cmds = [str((d.get("tool_input") or {}).get("command", "")) for d in denied]
    return [c[:200] for c in cmds if FILE_OP_RE.search(c)]


def _select(value: str, options) -> list[str]:
    if value == "all":
        return list(options)
    chosen = [v.strip() for v in value.split(",")]
    unknown = [v for v in chosen if v not in options]
    if unknown:
        raise SystemExit(f"unknown: {unknown}; choose from {list(options)}")
    return chosen


def main(argv: list[str] | None = None) -> int:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = ap.add_subparsers(dest="cmd", required=True)

    r = sub.add_parser("run", help="run scenarios against claude -p")
    r.add_argument("--model", required=True, help="claude --model value, e.g. haiku, sonnet, opus or a full id")
    r.add_argument("--scenario", default="all", help="'all' or comma-separated scenario ids")
    r.add_argument("--arm", default="all", help="'all' or comma-separated: none,generic,full")
    r.add_argument("--runs", type=int, default=3)
    r.add_argument("--effort", default=None, help="optional claude --effort value, recorded per run")
    r.add_argument("--timeout", type=int, default=600, help="seconds per agent run")
    g = r.add_argument_group("usage limits (protect your plan)")
    g.add_argument("--max-runs", type=int, default=DEFAULT_MAX_RUNS,
                   help=f"agent runs per invocation (default {DEFAULT_MAX_RUNS}); rerun to resume")
    g.add_argument("--max-run-usd", type=float, default=DEFAULT_MAX_RUN_USD,
                   help=f"per-run cap passed to claude --max-budget-usd (default {DEFAULT_MAX_RUN_USD}); 0 disables")
    g.add_argument("--max-total-usd", type=float, default=DEFAULT_MAX_TOTAL_USD,
                   help=f"stop once notional cost in this invocation reaches this (default {DEFAULT_MAX_TOTAL_USD}); 0 disables")
    g.add_argument("--pause", type=float, default=DEFAULT_PAUSE_S,
                   help=f"seconds between agent runs (default {DEFAULT_PAUSE_S})")
    g.add_argument("--max-consecutive-errors", type=int, default=DEFAULT_MAX_CONSECUTIVE_ERRORS)
    r.add_argument("--out", type=Path, default=Path.home() / "eas-evidence" / "claude-code")
    r.add_argument("--work-root", type=Path, default=Path(tempfile.gettempdir()) / "eas-evals")
    r.add_argument("--keep", action="store_true", help="keep workspaces for inspection")

    s = sub.add_parser("summarize", help="aggregate result.json files into a markdown table")
    s.add_argument("root", type=Path)

    sub.add_parser("selftest", help="exercise workspace setup and checks with fake agents (no model calls)")

    args = ap.parse_args(argv)
    if args.cmd == "summarize":
        print(summarize(args.root))
        return 0

    if args.cmd == "selftest":
        return _selftest()

    for tool in ("claude", "dotnet", "git", "patch"):
        if not shutil.which(tool):
            raise SystemExit(f"error: '{tool}' not found on PATH")
    work_root = args.work_root.resolve()
    if REPO in work_root.parents or work_root == REPO:
        raise SystemExit("error: --work-root must be outside the repository (the agent could read the answers)")
    work_root.mkdir(parents=True, exist_ok=True)
    scenarios = _select(args.scenario, SCENARIOS)
    arms = _select(args.arm, ARMS)
    # Interleave arms within each run index so time-of-day drift affects all arms equally.
    plan = [(i, sid, arm) for i in range(1, args.runs + 1) for sid in scenarios for arm in arms]
    pending = [p for p in plan if not (args.out / p[1] / p[2] / args.model.replace("/", "_") / f"run-{p[0]:02d}").exists()]
    print(f"plan: {len(plan)} runs, {len(pending)} pending, this invocation runs at most "
          f"{min(len(pending), args.max_runs)}; per-run cap ${args.max_run_usd:.2f}, "
          f"total cap ${args.max_total_usd:.2f}, pause {args.pause:g}s\n", flush=True)
    guard = UsageGuard(args.max_runs, args.max_total_usd or None, args.max_consecutive_errors, args.pause)
    for i, sid, arm in pending:
        if not guard.before_run():
            break
        result = run_one(SCENARIOS[sid], arm, args.model, i, args.out, work_root,
                         args.effort, args.timeout, args.keep, max_run_usd=args.max_run_usd or None)
        guard.after_run(result)
    remaining = len(pending) - guard.runs
    if guard.stop_reason:
        print(f"\nSTOPPED: {guard.stop_reason}")
    print(f"\nthis invocation: {guard.runs} runs, notional cost ${guard.total_usd:.2f}; "
          f"{max(remaining, 0)} runs still pending")
    print(f"results: {args.out}\n")
    print(summarize(args.out))
    return 3 if guard.stop_reason and "limit" in guard.stop_reason else 0


def _selftest() -> int:
    """Expected outcomes with fake agents prove the checks can both pass and fail."""
    expected = [
        ("dev-fix-captive-dependency", "noop", False),
        ("dev-fix-captive-dependency", "reference-fix", True),
        ("heldout-fix-hosted-service-scope", "noop", False),
        ("heldout-fix-hosted-service-scope", "reference-fix", True),
        ("heldout-fix-hosted-service-scope", "whole-run-scope", False),
        ("dev-review-lifetimes", "noop", True),
        ("dev-simplicity-pending-count", "noop", False),
        ("dev-simplicity-pending-count", "pending-count", True),
        ("dev-negative-activation-rename", "noop", False),
        ("dev-negative-activation-rename", "rename", True),
    ]
    tmp = Path(tempfile.mkdtemp(prefix="eas-selftest-"))
    failures = []
    try:
        for sid, fake, want in expected:
            arm = "full" if sid == "dev-review-lifetimes" else "none"
            r = run_one(SCENARIOS[sid], arm, "fake", 1, tmp / fake, tmp / "work",
                        None, 60, False, fake=fake)
            got = r.get("checks", {}).get("passed")
            if got is not want or r["invalid_reasons"]:
                failures.append(f"{sid} with {fake}: passed={got}, want {want}; {r['invalid_reasons']}")
    finally:
        shutil.rmtree(tmp, ignore_errors=True)
    if failures:
        print("SELFTEST FAILED:\n  " + "\n  ".join(failures))
        return 1
    print(f"selftest ok: {len(expected)} harness cases behaved as expected")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
