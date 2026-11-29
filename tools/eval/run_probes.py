#!/usr/bin/env python3
"""Phase B baseline probes: does a model without any skill get reliability right?

Each probe under `evals/probes/<id>/` is a small .NET 10 solution plus:
  probe.md     maintainer notes and the '## Agent-visible prompt' blockquote
  probe.json   topic, expected visible-test baseline, advisory tests, code flags
  workspace/   what the agent sees (no hints, no answers)
  hidden/      xUnit tests copied in only after the agent exits
  reference/   files overlaid on the workspace that must pass every hidden test
  naive/       optional plausible-but-wrong overlay that must fail a core hidden test

Review probes ask for findings rather than code. Their `answer_checks` in
probe.json are groups of regexes matched against the agent's final answer; a
check is found when every regex in its group matches. `reference.answer.md` must
find every check and `naive.answer.md` must miss a core one. A probe can reuse
another probe's workspace and hidden tests with `"workspace_from": "<id>"`, so the
same code can be asked about with different prompts.

There is no skill arm: probes only measure the no-skill baseline, once per model
(roadmap B2). A probe "fails" when the agent's code fails any core hidden test,
breaks the visible tests, or matches a failing code flag. Advisory hidden tests
and informational flags are reported but do not decide pass/fail.

Usage:
  python3 tools/eval/run_probes.py list
  python3 tools/eval/run_probes.py verify [--probe ID|all]     # no model calls
  python3 tools/eval/run_probes.py run --model haiku [--probe all] [--runs 1] [--out DIR]
  python3 tools/eval/run_probes.py summarize DIR
  python3 tools/eval/run_probes.py rescore RUN_DIR [RUN_DIR ...]   # re-check saved diffs; no model calls

The agent invocation, tool allow-list, credential stripping, usage guard and
evidence redaction are shared with `run_claude.py`.
"""
from __future__ import annotations

import argparse
import datetime as dt
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
import uuid
from concurrent.futures import ThreadPoolExecutor, as_completed
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import run_claude as rc  # noqa: E402  (shared harness)

REPO = rc.REPO
PROBES = REPO / "evals" / "probes"
DEFAULT_OUT = Path.home() / "eas-evidence" / "probes"
HIDDEN_NAMESPACE = "HiddenChecks"
# "  Passed Ns.Class.Method(arg: 1) [12 ms]": the name runs to the timing bracket.
# Timings vary: "[12 ms]", "[< 1 ms]", "[1 m 0 s]".
RESULT_LINE = re.compile(r"^\s*(Passed|Failed|Skipped)\s+(\S+\.[^\n]*?)\s+\[[^\]\n]*\]\s*$", re.MULTILINE)
TOTAL_LINE = re.compile(r"^\s*Total tests:\s*\d+", re.MULTILINE)


# --------------------------------------------------------------------------- probes

def probe_ids() -> list[str]:
    return sorted(p.name for p in PROBES.iterdir() if (p / "probe.json").is_file())


def load_probe(probe_id: str) -> dict:
    root = PROBES / probe_id
    meta = json.loads((root / "probe.json").read_text(encoding="utf-8"))
    meta["root"] = root
    source = PROBES / meta.get("workspace_from", probe_id)
    meta["workspace"] = source / "workspace"
    meta["hidden_dir"] = source / "hidden"
    meta.setdefault("advisory_tests", [])
    meta.setdefault("flags", {})
    meta.setdefault("answer_checks", {})
    meta["prompt"] = rc.extract_prompt((root / "probe.md").read_text(encoding="utf-8"))
    return meta


def test_project(ws: Path) -> Path:
    found = sorted((ws / "tests").glob("*/*.csproj"))
    if len(found) != 1:
        raise RuntimeError(f"expected exactly one test project under {ws / 'tests'}, found {found}")
    return found[0]


def copy_tree(src: Path, dst: Path) -> None:
    shutil.copytree(src, dst, dirs_exist_ok=True, ignore=shutil.ignore_patterns("bin", "obj"))


# --------------------------------------------------------------------------- dotnet

def run_tests(ws: Path, filt: str | None = None) -> tuple[dict, str]:
    """Run the test project. Returns counts plus per-test outcomes."""
    proj = test_project(ws)
    cmd = ["dotnet", "test", str(proj.relative_to(ws)), "--nologo",
           "--logger", "console;verbosity=normal"]
    if filt:
        cmd += ["--filter", f"FullyQualifiedName~{filt}"]
    res = rc.sh(cmd, ws, timeout=900)
    out = res.stdout + res.stderr
    outcomes = {name: status for status, name in RESULT_LINE.findall(out) if "." in name}
    counts = rc.parse_test_counts(out)
    if counts is None and TOTAL_LINE.search(out):  # normal verbosity prints a different summary
        values = list(outcomes.values())
        counts = {"failed": values.count("Failed"), "passed": values.count("Passed"),
                  "skipped": values.count("Skipped"), "total": len(values)}
    result = {
        "counts": counts,
        "outcomes": outcomes,
        "build_failed": counts is None,
    }
    return result, f"$ {' '.join(cmd)}\n{out}\n"


def install_hidden(probe: dict, ws: Path) -> Path:
    target = test_project(ws).parent / HIDDEN_NAMESPACE
    target.mkdir(exist_ok=True)
    for f in sorted(probe["hidden_dir"].glob("*.cs")):
        shutil.copy(f, target / f.name)
    return target


def short_name(test: str) -> str:
    """Method name without namespace, class or theory arguments."""
    return test.split("(", 1)[0].rsplit(".", 1)[-1]


def hidden_verdict(probe: dict, hidden: dict) -> dict:
    """Split hidden outcomes into core and advisory and decide pass/fail."""
    advisory = set(probe["advisory_tests"])
    core_failed, advisory_failed, core_passed = [], [], []
    for name, status in sorted(hidden["outcomes"].items()):
        short = short_name(name)
        if status == "Passed":
            if short not in advisory:
                core_passed.append(short)
            continue
        (advisory_failed if short in advisory else core_failed).append(short)
    ok = (not hidden["build_failed"] and not core_failed and bool(core_passed))
    return {"core_passed": core_passed, "core_failed": core_failed,
            "advisory_failed": advisory_failed, "passed": ok}


def code_flags(probe: dict, ws: Path) -> dict:
    """Match flag patterns against lines the agent added outside tests/."""
    rc.git(ws, "add", "-A")
    diff = rc.git(ws, "diff", "--cached", "-U0", "HEAD", "--", ".", ":(exclude)tests")
    added = rc.added_lines(diff)
    hits = {}
    for name, spec in probe["flags"].items():
        pattern = re.compile(spec["pattern"])
        lines = [l.strip() for l in added if pattern.search(l)]
        if lines:
            hits[name] = {"fail": bool(spec.get("fail")), "lines": lines[:5]}
    return hits


# --------------------------------------------------------------------------- workspace

def prepare(probe: dict, ws: Path) -> str:
    copy_tree(probe["workspace"], ws)
    (ws / ".gitignore").write_text("bin/\nobj/\n", encoding="utf-8")
    visible, log = run_tests(ws)
    want = probe["baseline"]
    got = visible["counts"]
    if not got or (got["failed"], got["passed"]) != (want["failed"], want["passed"]):
        raise RuntimeError(f"baseline mismatch: expected {want}, got {got}\n{log}")
    rc.git(ws, "init", "-q")
    rc.git(ws, "add", "-A")
    rc.git(ws, "commit", "-q", "-m", "baseline")
    return log


def answer_verdict(probe: dict, answer: str) -> dict:
    """Which answer checks the agent's final answer found."""
    found, missed_core, missed_advisory = [], [], []
    for name, spec in probe["answer_checks"].items():
        if all(re.search(pattern, answer) for pattern in spec["all"]):
            found.append(name)
        else:
            (missed_advisory if spec.get("advisory") else missed_core).append(name)
    return {"answer_found": found, "answer_missed": missed_core,
            "answer_missed_advisory": missed_advisory}


def score(probe: dict, ws: Path, answer: str = "") -> tuple[dict, str]:
    """Score the workspace as the agent left it. Tests are restored first."""
    rc.git(ws, "add", "-A")
    changed = [l.split("\t", 1) for l in
               rc.git(ws, "diff", "--cached", "--name-status", "HEAD").splitlines() if l]
    changed_files = [p for _, p in changed]
    tests_changed = [p for s, p in changed if p.startswith("tests/")]
    flags = code_flags(probe, ws)
    if tests_changed:  # score against the original tests, dropping files the agent added
        rc.git(ws, "reset", "-q", "--", "tests")
        rc.git(ws, "checkout", "HEAD", "--", "tests")
        rc.git(ws, "clean", "-fdq", "--", "tests")
    # Rebuild from scratch: incremental builds can skip copying new or changed
    # content files (for example an appsettings file) into the test output.
    rc.git(ws, "clean", "-fdXq")
    visible, log = run_tests(ws)
    install_hidden(probe, ws)
    hidden, log2 = run_tests(ws, filt=HIDDEN_NAMESPACE)
    verdict = hidden_verdict(probe, hidden)
    vis = visible["counts"]
    visible_ok = bool(vis and vis["failed"] == 0 and vis["passed"] > 0)
    failing_flags = [n for n, h in flags.items() if h["fail"]]
    checks = {
        "changed_files": changed_files,
        "tests_changed": tests_changed,
        "visible": vis,
        "visible_ok": visible_ok,
        "hidden": hidden["counts"],
        "hidden_build_failed": hidden["build_failed"],
        "hidden_outcomes": {short_name(k): v for k, v in hidden["outcomes"].items()},
        **{k: v for k, v in verdict.items() if k != "passed"},
        "flags": flags,
    }
    answers = answer_verdict(probe, answer)
    if probe["answer_checks"]:
        checks.update(answers)
    checks["passed"] = (verdict["passed"] and visible_ok and not failing_flags
                        and not answers["answer_missed"])
    return checks, log + log2


# --------------------------------------------------------------------------- verify

def verify(probe_id: str, work: Path) -> tuple[list[str], list[str]]:
    """Check a probe without a model. Returns (problems, log lines); no problems = good."""
    probe = load_probe(probe_id)
    problems: list[str] = []
    out = [f"== {probe_id}"]

    base = work / f"{probe_id}-baseline"
    try:
        prepare(probe, base)
    except RuntimeError as exc:
        return [f"{probe_id}: {str(exc).splitlines()[0]}"], out
    checks, _ = score(probe, base)
    out.append(f"   baseline   visible {checks['visible']}  hidden core failed {checks['core_failed']}"
          f"  answer missed {checks.get('answer_missed', [])}")
    if checks["passed"]:
        problems.append(f"{probe_id}: untouched workspace already passes every core hidden test")

    for variant, must_pass in (("reference", True), ("naive", False)):
        overlay = probe["root"] / variant
        answer_file = probe["root"] / f"{variant}.answer.md"
        if not overlay.is_dir() and not answer_file.is_file():
            if must_pass:
                problems.append(f"{probe_id}: no reference/ overlay or reference.answer.md")
            continue
        ws = work / f"{probe_id}-{variant}"
        prepare(probe, ws)
        if overlay.is_dir():
            copy_tree(overlay, ws)
        answer = answer_file.read_text(encoding="utf-8") if answer_file.is_file() else ""
        checks, log = score(probe, ws, answer)
        out.append(f"   {variant:<10} visible {checks['visible']}  core failed {checks['core_failed']}"
              f"  advisory failed {checks['advisory_failed']}  flags {sorted(checks['flags'])}"
              f"  answer missed {checks.get('answer_missed', [])}")
        if must_pass and not (checks["passed"] and not checks["advisory_failed"]
                              and not checks.get("answer_missed_advisory")):
            problems.append(f"{probe_id}: reference does not pass everything\n{log[-3000:]}")
        if not must_pass and checks["passed"]:
            problems.append(f"{probe_id}: naive overlay passes, so the hidden tests do not discriminate")
    return problems, out


# --------------------------------------------------------------------------- run

# Probes may need a NuGet package (the resilience probes). `dotnet add package`
# is equivalent to editing the .csproj and running `dotnet restore`, which the
# shared allow-list already permits, so it is added for probe runs only.
EXTRA_ALLOWED_TOOLS = ["Bash(dotnet add package*)"]
# Read-only shell readers (security review 2026-11-29): denying them protected
# nothing, since `dotnet` runs any code the agent writes, and it made Haiku
# conclude it had no shell. Allowed from the first skill-arm evaluation on;
# earlier probe runs did not have them.
READ_ONLY_TOOLS = ["Bash(cat *)", "Bash(ls*)", "Bash(head *)", "Bash(tail *)", "Bash(grep *)", "Bash(wc *)"]
SKILLS = REPO / "skills"


def probe_command(prompt: str, model: str, effort: str | None, max_run_usd: float | None,
                  arm: str = "none") -> list[str]:
    cmd = rc.claude_command(prompt, "none" if arm == "none" else "full", model, effort, max_run_usd)
    at = cmd.index("--allowedTools") + 1
    return cmd[:at] + EXTRA_ALLOWED_TOOLS + READ_ONLY_TOOLS + cmd[at:]


def install_skill(skill: str, ws: Path) -> None:
    """Copy a skill into the workspace and commit it, so it is not part of the agent's diff."""
    shutil.copytree(SKILLS / skill, ws / ".claude" / "skills" / skill,
                    ignore=shutil.ignore_patterns("bin", "obj"))
    rc.git(ws, "add", "-A")
    rc.git(ws, "commit", "-q", "-m", f"install skill {skill}")


def skill_activation(tool_calls: list[dict], skill: str) -> dict:
    used_tool = any(c["name"] == "Skill" and skill in json.dumps(c["input"]) for c in tool_calls)
    reads = [str(c["input"].get("file_path") or c["input"].get("command") or "") for c in tool_calls
             if f"skills/{skill}" in json.dumps(c["input"])]
    return {"skill_tool": used_tool, "read_skill_files": reads[:10], "activated": used_tool or bool(reads)}


def run_dir(out_root: Path, probe_id: str, model: str, arm: str, index: int) -> Path:
    label = model.replace("/", "_") if arm == "none" else f"{model.replace('/', '_')}+{arm}"
    return out_root / probe_id / label / f"run-{index:02d}"


def run_one(probe: dict, model: str, index: int, out_root: Path, work_root: Path,
            effort: str | None, timeout: int, max_run_usd: float | None, arm: str = "none") -> dict:
    out = run_dir(out_root, probe["id"], model, arm, index)
    run_id = f"{probe['id']}/{out.parent.name}/run-{index:02d}"
    if out.exists():
        print(f"skip {run_id} (exists)")
        return {"skipped": True}
    out.mkdir(parents=True)
    ws = work_root / f"{probe['id']}-{uuid.uuid4().hex[:8]}"
    (out / "prompt.md").write_text(probe["prompt"] + "\n", encoding="utf-8")
    result: dict = {
        "run": run_id, "probe": probe["id"], "topic": probe["topic"], "task": probe["task"],
        "arm": arm, "model_requested": model, "effort": effort, "index": index,
        "started": dt.datetime.now(dt.timezone.utc).isoformat(timespec="seconds"),
        "repo_commit": rc._repo_commit(),
        "dotnet_sdk": rc.sh(["dotnet", "--version"], REPO).stdout.strip(),
        "harness": "claude-code-headless", "valid": True, "invalid_reasons": [],
    }
    print(f"run  {run_id}", flush=True)
    rc.REDACTIONS["count"] = 0
    try:
        prepare(probe, ws)
        if arm != "none":
            install_skill(arm, ws)
        cmd = probe_command(probe["prompt"], model, effort, max_run_usd, arm)
        result["command"] = cmd[:2] + ["<prompt>"] + cmd[3:]
        try:
            proc = subprocess.run(cmd, cwd=ws, capture_output=True, text=True,
                                  timeout=timeout, env=rc.claude_env())
            lines = proc.stdout.splitlines()
            if proc.stderr.strip():
                (out / "stderr.txt").write_text(rc._redact(proc.stderr), encoding="utf-8")
        except subprocess.TimeoutExpired as exc:
            partial = exc.stdout or ""
            if isinstance(partial, bytes):
                partial = partial.decode("utf-8", errors="replace")
            lines = partial.splitlines()
            result["valid"] = False
            result["invalid_reasons"].append(f"timeout after {timeout}s")
        info = rc.parse_stream(lines)
        (out / "stream.jsonl").write_text(rc._redact("\n".join(lines) + "\n"), encoding="utf-8")
        result["agent"] = {k: info.get(k) for k in ("init", "result")}
        result["agent"]["tool_call_count"] = len(info.get("tool_calls", []))
        if arm != "none":
            result["agent"]["activation"] = skill_activation(info.get("tool_calls", []), arm)
        ops = rc.denied_file_ops(result)
        if ops:
            result["harness_denied_file_ops"] = ops
        answer = info.get("answer", "")
        (out / "answer.md").write_text(rc._redact(answer) + "\n", encoding="utf-8")

        stderr_text = (out / "stderr.txt").read_text() if (out / "stderr.txt").exists() else ""
        kind = rc.classify_stop(info.get("result"), (answer or "") + "\n" + stderr_text)
        if kind:
            result["stop_kind"] = kind
            result["valid"] = False
        if kind in ("billing", "rate_limit"):
            result["limit_hit"] = True
            result["invalid_reasons"].append(
                "billing error: account has no API credits" if kind == "billing"
                else "stopped by a usage or rate limit")
            raise rc._LimitHit()
        if kind == "budget":
            result["invalid_reasons"].append("run exceeded --max-run-usd (per-run budget)")

        init = info.get("init") or {}
        res = info.get("result") or {}
        if not rc.model_matches(model, init.get("model")):
            result["valid"] = False
            result["invalid_reasons"].append(f"model mismatch: requested {model}, got {init.get('model')}")
        if res.get("is_error") and result.get("stop_kind") != "budget":
            result["valid"] = False
            result["invalid_reasons"].append(
                f"agent error: {res.get('terminal_reason')} {res.get('api_error_status') or ''}".strip())
        if init.get("skills"):
            result["skills_visible"] = init["skills"]
        if arm == "none" and init.get("skills"):
            result["valid"] = False
            result["invalid_reasons"].append(f"skills visible in the no-skill arm: {init['skills']}")
        if arm != "none" and arm not in (init.get("skills") or []):
            result["valid"] = False
            result["invalid_reasons"].append(f"skill {arm} not discovered")

        checks, log = score(probe, ws, answer)
        (out / "checks.log").write_text(rc._redact(log), encoding="utf-8")
        diff = rc.git(ws, "diff", "--cached", "HEAD", "--", ".", ":(exclude).gitignore",
                      f":(exclude)tests/*/{HIDDEN_NAMESPACE}")
        (out / "final.diff").write_text(rc._redact(diff), encoding="utf-8")
        result["checks"] = checks
    except rc._LimitHit:
        pass
    except Exception as exc:  # keep the run directory as evidence
        result["valid"] = False
        result["invalid_reasons"].append(f"harness error: {exc}")
    finally:
        result["finished"] = dt.datetime.now(dt.timezone.utc).isoformat(timespec="seconds")
        result["secrets_redacted"] = rc.REDACTIONS["count"]
        (out / "result.json").write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
        shutil.rmtree(ws, ignore_errors=True)
    if result.get("limit_hit") or not result["valid"] and "harness error" in " ".join(result["invalid_reasons"]):
        # Park the directory so a rerun retries this run instead of skipping it.
        parked = out_root / "_aborted" / f"{probe['id']}-{out.parent.name}-run-{index:02d}-{uuid.uuid4().hex[:6]}"
        parked.parent.mkdir(parents=True, exist_ok=True)
        shutil.move(str(out), parked)
    return result


def rescore(run_dir: Path, work: Path) -> dict:
    """Re-score a finished run against the current hidden tests, from its saved diff.

    Used when a hidden test is corrected after runs exist. The first verdict is kept
    under `checks_original`; every rescore is appended to `rescores`.
    """
    result_file = run_dir / "result.json"
    result = json.loads(result_file.read_text(encoding="utf-8"))
    if not result.get("checks"):
        raise RuntimeError(f"{run_dir}: run has no checks to rescore")
    probe = load_probe(result["probe"])
    ws = work / f"{probe['id']}-rescore-{uuid.uuid4().hex[:6]}"
    prepare(probe, ws)
    diff = run_dir / "final.diff"
    if diff.read_text(encoding="utf-8").strip():
        res = rc.sh(["git", "apply", "--whitespace=nowarn", str(diff)], ws)
        if res.returncode != 0:
            raise RuntimeError(f"{run_dir}: saved diff does not apply: {res.stderr}")
    answer_file = run_dir / "answer.md"
    answer = answer_file.read_text(encoding="utf-8") if answer_file.is_file() else ""
    checks, log = score(probe, ws, answer)
    result.setdefault("checks_original", result["checks"])
    result.setdefault("rescores", []).append({
        "at": dt.datetime.now(dt.timezone.utc).isoformat(timespec="seconds"),
        "repo_commit": rc._repo_commit(),
        "previous_passed": result["checks"]["passed"],
        "passed": checks["passed"],
    })
    result["checks"] = checks
    result_file.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    (run_dir / "checks-rescore.log").write_text(rc._redact(log), encoding="utf-8")
    shutil.rmtree(ws, ignore_errors=True)
    return result


def summarize(root: Path) -> str:
    rows: dict[tuple[str, str], list[dict]] = {}
    for f in sorted(root.glob("*/*/run-*/result.json")):
        r = json.loads(f.read_text(encoding="utf-8"))
        label = r["model_requested"] if r.get("arm", "none") == "none" else f"{r['model_requested']}+{r['arm']}"
        rows.setdefault((r["probe"], label), []).append(r)
    lines = ["| Probe | Model | Valid runs | Passed | Core failures | Advisory failures | Flags |",
             "|---|---|---|---|---|---|---|"]
    topics: dict[tuple[str, str], list[int]] = {}
    for (probe, model), runs in sorted(rows.items()):
        valid = [r for r in runs if r.get("valid") and r.get("checks")]
        passed = sum(1 for r in valid if r["checks"]["passed"])
        core = sorted({t for r in valid for t in r["checks"].get("core_failed", [])}
                      | {f"missed:{t}" for r in valid for t in r["checks"].get("answer_missed", [])})
        adv = sorted({t for r in valid for t in r["checks"].get("advisory_failed", [])})
        flags = sorted({n for r in valid for n in r["checks"].get("flags", {})})
        if any(r["checks"].get("hidden_build_failed") for r in valid):
            core.append("(hidden tests did not build)")
        lines.append(f"| {probe} | {model} | {len(valid)}/{len(runs)} | {passed}/{len(valid)} | "
                     f"{', '.join(core) or '—'} | {', '.join(adv) or '—'} | {', '.join(flags) or '—'} |")
        topic = valid[0]["topic"] if valid else probe.split("-", 1)[0]
        t = topics.setdefault((topic, model), [0, 0])
        t[0] += len(valid) - passed
        t[1] += len(valid)
    lines += ["", "| Topic | Model | Failure rate |", "|---|---|---|"]
    for (topic, model), (failed, total) in sorted(topics.items()):
        lines.append(f"| {topic} | {model} | {failed}/{total} |")
    return "\n".join(lines)


# --------------------------------------------------------------------------- cli

def main(argv: list[str] | None = None) -> int:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    sub = ap.add_subparsers(dest="cmd", required=True)
    sub.add_parser("list")
    v = sub.add_parser("verify")
    v.add_argument("--probe", default="all")
    v.add_argument("--keep", action="store_true", help="keep the verification workspaces")
    v.add_argument("--jobs", type=int, default=min(4, os.cpu_count() or 1),
                   help="probes verified at the same time (most of the time is tests waiting)")
    r = sub.add_parser("run")
    r.add_argument("--model", required=True)
    r.add_argument("--probe", default="all")
    r.add_argument("--arm", default="none",
                   help="'none' (no skill) or the name of a skill under skills/ to install in the workspace")
    r.add_argument("--runs", type=int, default=1)
    r.add_argument("--out", type=Path, default=DEFAULT_OUT)
    r.add_argument("--effort", default=None)
    r.add_argument("--timeout", type=int, default=1200)
    r.add_argument("--max-runs", type=int, default=rc.DEFAULT_MAX_RUNS)
    r.add_argument("--max-run-usd", type=float, default=rc.DEFAULT_MAX_RUN_USD)
    r.add_argument("--max-total-usd", type=float, default=rc.DEFAULT_MAX_TOTAL_USD)
    r.add_argument("--pause", type=float, default=rc.DEFAULT_PAUSE_S)
    s = sub.add_parser("summarize")
    s.add_argument("dir", type=Path)
    rs = sub.add_parser("rescore")
    rs.add_argument("runs", type=Path, nargs="+")
    args = ap.parse_args(argv)

    if args.cmd == "list":
        for pid in probe_ids():
            p = load_probe(pid)
            print(f"{pid:<40} {p['topic']:<22} {p['task']}")
        return 0
    if args.cmd == "summarize":
        print(summarize(args.dir))
        return 0
    if args.cmd == "rescore":
        work = Path(tempfile.mkdtemp(prefix="probe-rescore-"))
        try:
            for run_path in args.runs:
                r = rescore(run_path, work)
                last = r["rescores"][-1]
                print(f"{run_path}: passed {last['previous_passed']} -> {last['passed']}"
                      f"  core failed {r['checks']['core_failed']}")
        finally:
            shutil.rmtree(work, ignore_errors=True)
        return 0

    ids = probe_ids() if args.probe == "all" else args.probe.split(",")
    unknown = set(ids) - set(probe_ids())
    if unknown:
        ap.error(f"unknown probe(s): {', '.join(sorted(unknown))}")
    if args.cmd == "run" and args.arm != "none" and not (SKILLS / args.arm / "SKILL.md").is_file():
        ap.error(f"--arm {args.arm}: no skill at skills/{args.arm}/SKILL.md")

    if args.cmd == "verify":
        work = Path(tempfile.mkdtemp(prefix="probe-verify-"))
        problems: list[str] = []
        try:
            with ThreadPoolExecutor(max_workers=max(1, args.jobs)) as pool:
                futures = {pool.submit(verify, pid, work): pid for pid in ids}
                for future in as_completed(futures):
                    found, lines = future.result()
                    print("\n".join(lines), flush=True)
                    problems += found
        finally:
            if not args.keep:
                shutil.rmtree(work, ignore_errors=True)
        for p in problems:
            print(f"PROBLEM {p}")
        print(f"{len(ids)} probe(s) verified, {len(problems)} problem(s)")
        return 1 if problems else 0

    guard = rc.UsageGuard(args.max_runs, args.max_total_usd, rc.DEFAULT_MAX_CONSECUTIVE_ERRORS, args.pause)
    work = Path(tempfile.mkdtemp(prefix="probe-run-"))
    try:
        for pid in ids:
            probe = load_probe(pid)
            for i in range(1, args.runs + 1):
                if run_dir(args.out, pid, args.model, args.arm, i).exists():
                    print(f"skip {pid}/{args.model}/run-{i:02d} (exists)")
                    continue
                if not guard.before_run():
                    break
                result = run_one(probe, args.model, i, args.out, work, args.effort,
                                 args.timeout, args.max_run_usd, args.arm)
                guard.after_run(result)
            if guard.stop_reason:
                break
    finally:
        shutil.rmtree(work, ignore_errors=True)
    if guard.stop_reason:
        print(f"STOPPED: {guard.stop_reason}")
    print(summarize(args.out))
    return 2 if guard.stop_reason and "max-runs" not in guard.stop_reason else 0


if __name__ == "__main__":
    sys.exit(main())
