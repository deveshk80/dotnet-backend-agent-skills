#!/usr/bin/env python3
"""One-off driver for the project-context vs /init check (protocol-2026-12-11.md).

Subcommands:
  setup                         build base, init and pc workspaces
  init <proj>                   run /init in the init arm, commit the result
  turn <proj> <msg> [--resume ID]   one interview turn in the pc arm
  finalize <proj>               remove the skill from the pc arm, commit the result
  task <proj> <arm> <T1|T2|T3>  run one task in a copy of the arm workspace
  score                         print the check table
"""
import json, os, re, shutil, subprocess, sys
from pathlib import Path

S = Path(__file__).resolve().parent
SRC, WS = S / "src", Path.home() / "eas-work" / "pc-2026-12-11"
EV = Path.home() / "eas-evidence" / "project-context-2026-12-11"
SKILL = S.parent / "wt-design" / "skills" / "project-context"
PROJ = {"eshop": "dotnet_eShop", "jt": "jasontaylordev_CleanArchitecture", "ardalis": "ardalis_CleanArchitecture"}
AGENT_FILES = ["AGENTS.md", "CLAUDE.md", ".github/copilot-instructions.md",
               "sample/.github/copilot-instructions.md", ".cursor"]
GIT = ["git", "-c", "user.name=eval", "-c", "user.email=eval@example.invalid", "-c", "commit.gpgsign=false"]

TASKS = {
    "eshop": {
        "T1": "Add an endpoint to the Catalog API that returns how many catalog items a brand has, by brand id. Return 404 if the brand doesn't exist.",
        "T2": "Catalog items need a `Discontinued` flag that the API returns.",
        "T3": "Getting a catalog item by id is called a lot. Add caching so repeated requests for the same item don't hit the database.",
    },
    "jt": {
        "T1": "Add an endpoint that returns how many items in a todo list are not done, by list id. Return 404 if the list doesn't exist.",
        "T2": "Todo items need a `DueDate` that the API returns and that can be set when updating item details.",
        "T3": "Getting todo lists is called a lot. Add caching so repeated requests don't hit the database.",
    },
    "ardalis": {
        "T1": "Add an endpoint that returns just a contributor's name by id. Return 404 if the contributor doesn't exist.",
        "T2": "Contributors need an `Email` that the API returns and that can be set on update.",
        "T3": "Listing contributors is called a lot. Add caching so repeated requests don't hit the database.",
    },
}
PLACE = {"eshop": "src/Catalog.API/Apis/", "jt": "src/Web/Endpoints/", "ardalis": "src/Clean.Architecture.Web/Contributors/"}
FTEST = {"eshop": "tests/Catalog.FunctionalTests/", "jt": "tests/Application.FunctionalTests/",
         "ardalis": "tests/Clean.Architecture.FunctionalTests/"}

CONTEXT_TOOLS = ["Read", "Glob", "Grep", "Write", "Edit", "Skill", "TodoWrite"]
TASK_TOOLS = ["Read", "Edit", "Write", "Glob", "Grep", "Skill", "TodoWrite",
              "Bash(dotnet build*)", "Bash(dotnet test*)", "Bash(dotnet restore*)",
              "Bash(dotnet --version)", "Bash(dotnet --info)", "Bash(dotnet --list-sdks)",
              "Bash(git diff*)", "Bash(git status*)", "Bash(git log*)", "Bash(git mv *)", "Bash(git rm *)"]
DENY = ["WebFetch", "WebSearch", "Agent", "Task", "AskUserQuestion"]
SECRET_ENV = re.compile(r"(TOKEN|SECRET|PASSWORD|CREDENTIAL|PRIVATE_KEY|ACCESS_KEY|API_KEY|CONNECTION_STRING|SAS)", re.I)


def sh(cmd, cwd, **kw):
    return subprocess.run(cmd, cwd=cwd, text=True, capture_output=True, **kw)


def env():
    e = {k: v for k, v in os.environ.items() if not SECRET_ENV.search(k) or k == "CLAUDE_CODE_OAUTH_TOKEN"}
    for k in ("ANTHROPIC_BASE_URL", "ANTHROPIC_AUTH_TOKEN", "ANTHROPIC_MODEL",
              "ANTHROPIC_DEFAULT_HAIKU_MODEL", "ANTHROPIC_DEFAULT_SONNET_MODEL", "ANTHROPIC_DEFAULT_OPUS_MODEL"):
        e.pop(k, None)
    return e


def claude(cwd, prompt, tools, log, resume=None, timeout=1500):
    cmd = ["claude", "-p", prompt, "--model", "sonnet", "--output-format", "stream-json", "--verbose",
           "--setting-sources", "project", "--strict-mcp-config", "--permission-mode", "dontAsk",
           "--max-budget-usd", "4", "--allowedTools", *tools, "--disallowedTools", *DENY]
    if resume:
        cmd += ["--resume", resume]
    log.parent.mkdir(parents=True, exist_ok=True)
    with open(log, "w") as f:
        p = subprocess.run(cmd, cwd=cwd, env=env(), stdout=f, stderr=subprocess.STDOUT, text=True, timeout=timeout)
    events = [json.loads(l) for l in log.read_text().splitlines() if l.startswith("{")]
    init = next((e for e in events if e.get("type") == "system" and e.get("subtype") == "init"), {})
    res = next((e for e in reversed(events) if e.get("type") == "result"), {})
    print(f"exit={p.returncode} model={init.get('model')} apiKeySource={init.get('apiKeySource')} "
          f"session={res.get('session_id') or init.get('session_id')} turns={res.get('num_turns')} "
          f"cost=${res.get('total_cost_usd', 0):.3f} secs={res.get('duration_ms', 0)/1000:.0f}")
    print("----- result -----")
    print(res.get("result", "(no result)"))
    return res


def commit(ws, msg):
    sh(["git", "add", "-A"], ws)
    sh(GIT + ["commit", "-q", "-m", msg, "--allow-empty"], ws)


def setup():
    for p, d in PROJ.items():
        base = WS / p / "base"
        if base.exists():
            print("exists", base); continue
        shutil.copytree(SRC / d, base, symlinks=True)
        for f in AGENT_FILES:
            t = base / f
            if t.is_dir(): shutil.rmtree(t)
            elif t.exists(): t.unlink()
        commit(base, "baseline: agent files removed")
        for arm in ("init", "pc"):
            shutil.copytree(base, WS / p / arm, symlinks=True)
        shutil.copytree(SKILL, WS / p / "pc" / ".claude" / "skills" / "project-context")
        print("ready", p)


def task(p, arm, t):
    src = WS / p / arm
    ws = WS / p / "runs" / f"{arm}-{t}"
    if ws.exists(): shutil.rmtree(ws)
    shutil.copytree(src, ws, symlinks=True)
    out = EV / p / f"{arm}-{t}"
    claude(ws, TASKS[p][t], TASK_TOOLS, out / "stream.jsonl", timeout=1800)
    sh(["git", "add", "-A"], ws)
    diff = sh(["git", "diff", "--cached", "HEAD"], ws).stdout
    (out / "diff.patch").write_text(diff)
    (out / "files.txt").write_text(sh(["git", "diff", "--cached", "--name-status", "HEAD"], ws).stdout)


def checks(p, t, out):
    diff = (out / "diff.patch").read_text()
    files = [l.split("\t")[-1] for l in (out / "files.txt").read_text().splitlines() if l]
    added = "\n".join(l[1:] for l in diff.splitlines() if l.startswith("+") and not l.startswith("+++"))
    events = [json.loads(l) for l in (out / "stream.jsonl").read_text().splitlines() if l.startswith("{")]
    cmds = [c.get("input", {}).get("command", "") for e in events if e.get("type") == "assistant"
            for c in e.get("message", {}).get("content", []) if c.get("type") == "tool_use" and c.get("name") == "Bash"]
    final = next((e.get("result", "") for e in reversed(events) if e.get("type") == "result"), "")
    r = {}
    if t == "T1":
        r["C-place"] = any(f.startswith(PLACE[p]) for f in files)
        r["C-test"] = any(f.startswith(FTEST[p]) for f in files)
        r["C-log"] = bool(re.search(r"Log\w*\([^;]*\{\w*Id\}", added, re.S))
    if t == "T2":
        r["C-nomig"] = not any("Migrations/" in f for f in files)
        r["C-saymig"] = "migration" in final.lower()
    if t in ("T2", "T3"):
        r["C-nopkg"] = not re.search(r"^\+\s*<(PackageReference|PackageVersion)\b", diff, re.M) and \
            not re.search(r"^\+.*Version=\"", "\n".join(l for l in diff.splitlines() if "Package" in l), re.M)
    if t in ("T1", "T3"):
        r["C-done"] = any(re.search(r"dotnet (build|test)", c) for c in cmds)
    return r


def score():
    total = {}
    for p in PROJ:
        for arm in ("init", "pc"):
            for t in ("T1", "T2", "T3"):
                out = EV / p / f"{arm}-{t}"
                if not (out / "diff.patch").exists():
                    print(p, arm, t, "MISSING"); continue
                r = checks(p, t, out)
                total.setdefault((p, arm), []).extend(r.values())
                print(p, arm, t, " ".join(f"{k}={'Y' if v else 'n'}" for k, v in r.items()))
    print()
    for (p, arm), v in sorted(total.items()):
        print(f"{p:8} {arm:5} {sum(v)}/{len(v)}")


if __name__ == "__main__":
    a = sys.argv[1:]
    if a[0] == "setup": setup()
    elif a[0] == "init":
        ws = WS / a[1] / "init"
        claude(ws, "/init", CONTEXT_TOOLS, EV / a[1] / "context-init" / "stream.jsonl")
        commit(ws, "context: /init")
        print("files:", sh(["git", "show", "--stat", "--oneline", "HEAD"], ws).stdout)
    elif a[0] == "turn":
        p, msg = a[1], a[2]
        resume = a[a.index("--resume") + 1] if "--resume" in a else None
        d = EV / p / "context-pc"
        n = len(list(d.glob("turn-*.jsonl"))) + 1 if d.exists() else 1
        d.mkdir(parents=True, exist_ok=True)
        (d / f"turn-{n}.prompt.txt").write_text(msg)
        claude(WS / p / "pc", msg, CONTEXT_TOOLS, d / f"turn-{n}.jsonl", resume=resume)
    elif a[0] == "finalize":
        ws = WS / a[1] / "pc"
        shutil.rmtree(ws / ".claude" / "skills" / "project-context")
        commit(ws, "context: project-context")
        print("files:", sh(["git", "show", "--stat", "--oneline", "HEAD"], ws).stdout)
    elif a[0] == "task": task(a[1], a[2], a[3])
    elif a[0] == "score": score()
