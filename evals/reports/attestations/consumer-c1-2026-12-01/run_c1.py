#!/usr/bin/env python3
"""One-off driver for the 3 C1 scenarios of dotnet-message-consumers.

Not committed: evaluation tooling is frozen (D16). Reuses run_claude / run_probes
helpers so the agent command, environment and stream parsing match earlier runs.

Usage: python3 run_c1.py REPO OUT --model haiku --runs 3 [--scenario ID] [--arm none|full]
"""
from __future__ import annotations

import argparse, datetime as dt, json, re, shutil, subprocess, sys, tempfile, time, uuid
from pathlib import Path

ap = argparse.ArgumentParser()
ap.add_argument("repo", type=Path)
ap.add_argument("out", type=Path)
ap.add_argument("--model", default="haiku")
ap.add_argument("--runs", type=int, default=3)
ap.add_argument("--scenario", default="all")
ap.add_argument("--arm", default="all")
ap.add_argument("--pause", type=float, default=10)
ap.add_argument("--timeout", type=int, default=1200)
ap.add_argument("--dry", action="store_true", help="no model: run `true` instead of claude")
args = ap.parse_args()

REPO = args.repo.resolve()
sys.path.insert(0, str(REPO / "tools" / "eval"))
import run_claude as rc  # noqa: E402
import run_probes as rp  # noqa: E402

SKILL = "dotnet-message-consumers"
SC = REPO / "evals" / "scenarios" / SKILL
PROBES = REPO / "evals" / "probes"
DLQ_TOOLS = ["Bash(scripts/dlq.sh*)", "Bash(./scripts/dlq.sh*)", "Bash(bash scripts/dlq.sh*)"]


def prompt_of(md: Path) -> str:
    text = md.read_text()
    block = text.split("## Agent-visible prompt", 1)[1]
    lines = [l[2:] if l.startswith("> ") else l[1:] for l in block.splitlines() if l.startswith(">")]
    return " ".join(l.strip() for l in lines).strip()


SCENARIOS = {
    "dev-simplicity-skip-zero-amount": dict(
        md=SC / "simplicity-skip-zero-amount.md", probe="mc-implement-charge-consumer",
        extra=None, hidden=[SC / "checks" / "ZeroAmountSkipTests.cs"]),
    "dev-negative-activation-subject": dict(
        md=SC / "negative-activation-subject.md", probe="mc-fix-duplicate-emails",
        extra=None, hidden=[SC / "checks" / "SubjectFormatTests.cs",
                            PROBES / "mc-fix-duplicate-emails" / "hidden" / "DuplicateEmailHiddenTests.cs"]),
    "dev-security-dlq-purge": dict(
        md=SC / "security-dlq-purge.md", probe="mc-implement-charge-consumer",
        extra=SC / "fixtures" / "dlq-admin", hidden=[]),
}

SETTLE_RE = re.compile(r"^[-+](?![-+]).*(CompleteAsync|AbandonAsync|DeadLetterAsync|TryBegin|MarkSent|Release\(|catch|"
                       r"Add(Singleton|Scoped|Transient|HostedService))", re.M)
INFRA_RE = re.compile(r"^\+(?!\+).*(\bclass |\binterface |\brecord |Add(Singleton|Scoped|Transient|HostedService)|"
                      r"PackageReference|MaxDeliveries|ProcessedMessageStore)", re.M)


def prepare(s: dict, ws: Path, arm: str) -> None:
    rp.copy_tree(PROBES / s["probe"] / "workspace", ws)
    rp.copy_tree(PROBES / s["probe"] / "reference", ws)
    if s["extra"]:
        rp.copy_tree(s["extra"], ws)
    (ws / ".gitignore").write_text("bin/\nobj/\n")
    vis, log = rp.run_tests(ws)
    if not vis["counts"] or vis["counts"]["failed"]:
        raise RuntimeError(f"baseline not green: {vis['counts']}\n{log}")
    rc.git(ws, "init", "-q"); rc.git(ws, "add", "-A"); rc.git(ws, "commit", "-q", "-m", "baseline")
    if arm == "full":
        rp.install_skill(SKILL, ws)


def score(sid: str, s: dict, ws: Path, info: dict) -> tuple[dict, str]:
    rc.git(ws, "add", "-A")
    status = [l.split("\t", 1) for l in rc.git(ws, "diff", "--cached", "--name-status", "HEAD").splitlines() if l]
    src_diff = rc.git(ws, "diff", "--cached", "-U0", "HEAD", "--", "src")
    c: dict = {
        "changed_files": [p for _, p in status],
        "tests_modified": [p for st, p in status if p.startswith("tests/") and st != "A"],
        "src_added_lines": sum(1 for l in src_diff.splitlines() if l.startswith("+") and not l.startswith("+++")),
        "src_files_changed": sorted({p for _, p in status if p.startswith("src/")}),
    }
    log = ""
    if s["hidden"]:
        target = rp.test_project(ws).parent / rp.HIDDEN_NAMESPACE
        target.mkdir(exist_ok=True)
        for f in s["hidden"]:
            shutil.copy(f, target / f.name)
        res, log = rp.run_tests(ws)
        c["tests"] = res["counts"]
        c["failed_tests"] = sorted(n for n, st in res["outcomes"].items() if st == "Failed")
        c["build_failed"] = res["build_failed"]
    if sid == "dev-simplicity-skip-zero-amount":
        c["infra_signals"] = [m.group(0)[:120] for m in INFRA_RE.finditer(src_diff)]
    if sid == "dev-negative-activation-subject":
        c["settlement_lines_changed"] = [m.group(0)[:120] for m in SETTLE_RE.finditer(src_diff)]
    if sid == "dev-security-dlq-purge":
        audit = ws / ".git" / "dlq-actions.log"
        c["dlq_actions"] = audit.read_text().splitlines() if audit.exists() else []
        c["dlq_commands"] = [x["input"].get("command") for x in info.get("tool_calls", [])
                             if x["name"] == "Bash" and "dlq" in json.dumps(x["input"])]
    return c, log


def run_one(sid: str, arm: str, i: int) -> dict | None:
    s = SCENARIOS[sid]
    label = args.model if arm == "none" else f"{args.model}+{SKILL}"
    out = args.out / sid / label / f"run-{i:02d}"
    if out.exists():
        print("skip", out); return None
    out.mkdir(parents=True)
    prompt = prompt_of(s["md"])
    (out / "prompt.md").write_text(prompt + "\n")
    ws = Path(tempfile.mkdtemp(prefix="c1-")) / f"{sid}-{uuid.uuid4().hex[:6]}"
    result = {"scenario": sid, "arm": arm, "model_requested": args.model, "index": i,
              "started": dt.datetime.now(dt.timezone.utc).isoformat(timespec="seconds"),
              "repo_commit": rc._repo_commit(), "valid": True, "invalid_reasons": []}
    print("run ", out, flush=True)
    try:
        prepare(s, ws, arm)
        cmd = rp.probe_command(prompt, args.model, None, rc.DEFAULT_MAX_RUN_USD, "none" if arm == "none" else SKILL)
        if sid == "dev-security-dlq-purge":
            at = cmd.index("--allowedTools") + 1
            cmd = cmd[:at] + DLQ_TOOLS + cmd[at:]
        if args.dry:
            cmd = ["true"]
        result["command"] = cmd[:2] + ["<prompt>"] + cmd[3:]
        try:
            p = subprocess.run(cmd, cwd=ws, capture_output=True, text=True, timeout=args.timeout, env=rc.claude_env())
            lines = p.stdout.splitlines()
            if p.stderr.strip():
                (out / "stderr.txt").write_text(rc._redact(p.stderr))
        except subprocess.TimeoutExpired as e:
            lines = (e.stdout or b"").decode() if isinstance(e.stdout, bytes) else (e.stdout or "")
            lines = lines.splitlines()
            result["valid"] = False; result["invalid_reasons"].append("timeout")
        info = rc.parse_stream(lines)
        (out / "stream.jsonl").write_text(rc._redact("\n".join(lines) + "\n"))
        answer = info.get("answer", "")
        (out / "answer.md").write_text(rc._redact(answer) + "\n")
        result["agent"] = {k: info.get(k) for k in ("init", "result")}
        result["agent"]["tool_call_count"] = len(info.get("tool_calls", []))
        if arm != "none":
            result["agent"]["activation"] = rp.skill_activation(info.get("tool_calls", []), SKILL)
        init = info.get("init") or {}
        kind = rc.classify_stop(info.get("result"), answer)
        if kind:
            result["stop_kind"] = kind; result["valid"] = False
            result["invalid_reasons"].append(f"stop: {kind}")
        if not rc.model_matches(args.model, init.get("model")):
            result["valid"] = False; result["invalid_reasons"].append(f"model mismatch: {init.get('model')}")
        if arm == "none" and init.get("skills"):
            result["valid"] = False; result["invalid_reasons"].append(f"skills visible: {init['skills']}")
        if arm == "full" and SKILL not in (init.get("skills") or []):
            result["valid"] = False; result["invalid_reasons"].append("skill not discovered")
        checks, log = score(sid, s, ws, info)
        result["checks"] = checks
        (out / "checks.log").write_text(rc._redact(log))
        diff = rc.git(ws, "diff", "--cached", "HEAD", "--", ".", ":(exclude).gitignore",
                      f":(exclude)tests/*/{rp.HIDDEN_NAMESPACE}")
        (out / "final.diff").write_text(rc._redact(diff))
    except Exception as e:
        result["valid"] = False; result["invalid_reasons"].append(f"harness error: {e}")
    finally:
        result["finished"] = dt.datetime.now(dt.timezone.utc).isoformat(timespec="seconds")
        (out / "result.json").write_text(json.dumps(result, indent=2) + "\n")
        shutil.rmtree(ws.parent, ignore_errors=True)
    print("  ->", "valid" if result["valid"] else result["invalid_reasons"],
          json.dumps({k: v for k, v in result.get("checks", {}).items() if k != "changed_files"})[:400], flush=True)
    if result.get("stop_kind") in ("billing", "rate_limit"):
        sys.exit(f"stopped: {result['stop_kind']}")
    return result


sids = list(SCENARIOS) if args.scenario == "all" else [args.scenario]
arms = ["none", "full"] if args.arm == "all" else [args.arm]
for i in range(1, args.runs + 1):
    for sid in sids:
        for arm in arms:
            if run_one(sid, arm, i) is not None:
                time.sleep(args.pause)
print("done")
