#!/usr/bin/env python3
"""Stage, wait for, and capture one activation prompt (runbook §7 / task 1.4).

    activation.py stage should-activate 1 --run 2
    activation.py wait  should-activate 2 --timeout 900
    activation.py status

`stage` writes prompt.md and prints the exact text to paste. `wait` polls
~/.copilot/session-store.db until a session in the workspace answers that
prompt, then writes transcript.md, session-id, evidence.json and meta.md.

Read-only against the store. Never claims a session another run already owns.
"""
from __future__ import annotations

import argparse
import json
import os
import re
import sqlite3
import time
from datetime import datetime, timedelta, timezone

REPO = os.environ.get(
    "REPO",
    os.path.expanduser("~/Documents/Github development codes/engineering-agent-skills"),
)
EV = os.environ.get("EV", os.path.expanduser("~/di-evidence/phase1"))
ACT = os.path.join(EV, "activation")
MD = os.path.join(REPO, "evals/activation/dotnet-di-lifetimes.md")
DB = os.path.expanduser("~/.copilot/session-store.db")
WORKSPACE = "/tmp/p1-activation"
SKILL = "dotnet-di-lifetimes"


# ---------------------------------------------------------------- prompts
def parse_prompts() -> dict:
    """Read both tables of the activation sheet, numbered per table."""
    out, table = {}, None
    for line in open(MD, encoding="utf-8").read().splitlines():
        s = line.strip()
        if s.startswith("## "):
            low = s.lower()
            table = (
                "should-activate" if low.startswith("## should activate")
                else "should-not-activate" if low.startswith("## should not activate")
                else None
            )
            continue
        if not table or not s.startswith("|"):
            continue
        cells = [c.strip() for c in s.strip("|").split("|")]
        if len(cells) < 3 or not cells[0].isdigit():
            continue
        text = cells[1]
        if len(text) >= 2 and text.startswith('"') and text.endswith('"'):
            text = text[1:-1]
        out[(table, int(cells[0]))] = {
            "table": table, "n": int(cells[0]), "text": text, "expected": cells[2],
        }
    return out


def run_dir(table: str, run: int) -> str:
    return os.path.join(ACT, table, f"run-{run:02d}")


def next_run(table: str) -> int:
    """Next free run number in a table, so prompt N never collides with a retry."""
    tdir = os.path.join(ACT, table)
    nums = []
    if os.path.isdir(tdir):
        for name in os.listdir(tdir):
            m = re.fullmatch(r"run-(\d+)", name)
            if m:
                nums.append(int(m.group(1)))
    return max(nums, default=0) + 1


def latest_staged(table: str):
    """Highest run dir that has a prompt but no captured session yet."""
    tdir = os.path.join(ACT, table)
    best = None
    if os.path.isdir(tdir):
        for name in os.listdir(tdir):
            m = re.fullmatch(r"run-(\d+)", name)
            d = os.path.join(tdir, name)
            if not m or not os.path.isdir(d):
                continue
            if os.path.exists(os.path.join(d, "prompt.md")) and not os.path.exists(
                os.path.join(d, "session-id")
            ):
                best = max(best or 0, int(m.group(1)))
    return best


# ---------------------------------------------------------------- store
def connect() -> sqlite3.Connection:
    con = sqlite3.connect(f"file:{DB}?mode=ro", uri=True)
    con.row_factory = sqlite3.Row
    return con


def parse_ts(value: str):
    """Sessions mix 'YYYY-MM-DD HH:MM:SS' and ISO-8601 with T/Z."""
    if not value:
        return None
    try:
        return datetime.fromisoformat(value.replace("Z", "+00:00")).replace(tzinfo=None)
    except ValueError:
        return None


def norm(s: str) -> str:
    return " ".join((s or "").split())


def claimed_sessions(own: str) -> set:
    ids = set()
    for root, _dirs, files in os.walk(ACT):
        if os.path.abspath(root) == own or "session-id" not in files:
            continue
        try:
            ids.add(open(os.path.join(root, "session-id"), encoding="utf-8").read().strip())
        except OSError:
            pass
    return ids


def dyn_rows(con) -> list:
    return [
        dict(r)
        for r in con.execute(
            "select repository, branch, src, name, description, read_count, count"
            " from dynamic_context_items"
        ).fetchall()
    ]


def models_for(con, sid) -> list:
    return [
        dict(r)
        for r in con.execute(
            "select model, count(*) n from assistant_usage_events"
            " where session_id = ? group by model order by n desc",
            (sid,),
        ).fetchall()
    ]


def render(s, turns, models) -> str:
    out = [f"# Transcript — session {s['id']}", ""]
    out.append(f"- Workspace: `{s['cwd']}`")
    out.append(f"- Created: {s['created_at']}")
    out.append(f"- Updated: {s['updated_at']}")
    if models:
        out.append("- Model requests: " + ", ".join(f"{m['model']} ×{m['n']}" for m in models))
    out.append("")
    for t in turns:
        out.append(f"## Turn {t['turn_index']} — user")
        out.append("")
        out.append(t["user_message"] or "")
        out.append("")
        out.append(f"## Turn {t['turn_index']} — assistant")
        out.append("")
        out.append(t["assistant_response"] or "")
        out.append("")
    return "\n".join(out)


def find_answer(con, prompt: str, since: datetime, own_dir: str):
    claimed = claimed_sessions(own_dir)
    want = norm(prompt)
    for s in con.execute(
        "select id, cwd, created_at, updated_at from sessions order by created_at desc"
    ).fetchall():
        if s["id"] in claimed or os.path.realpath(s["cwd"] or "") != os.path.realpath(WORKSPACE):
            continue
        created = parse_ts(s["created_at"])
        if created and created < since:
            continue
        turns = con.execute(
            "select turn_index, user_message, assistant_response from turns"
            " where session_id = ? order by turn_index",
            (s["id"],),
        ).fetchall()
        for t in turns:
            if norm(t["user_message"]) == want and (t["assistant_response"] or "").strip():
                return s, turns
    return None


# ---------------------------------------------------------------- commands
def cmd_stage(args) -> int:
    prompts = parse_prompts()
    key = (args.table, args.n)
    if key not in prompts:
        print(f"no such prompt: {args.table} {args.n}")
        return 2
    p = prompts[key]
    run = args.run or next_run(args.table)
    d = run_dir(args.table, run)
    os.makedirs(d, exist_ok=True)
    open(os.path.join(d, "prompt.md"), "w", encoding="utf-8").write(p["text"] + "\n")
    json.dump(p, open(os.path.join(d, "expected.json"), "w", encoding="utf-8"), indent=2)
    print(f"staged {d} (prompt {p['n']:02d}, attempt run-{run:02d})")
    print(f"expected: {p['expected']}")
    print("--- paste this exactly, in a NEW chat ---")
    print(p["text"])
    print("--- end ---")
    return 0


def cmd_wait(args) -> int:
    run = args.run if args.run is not None else latest_staged(args.table)
    if run is None:
        print(f"nothing staged for {args.table}; run stage first")
        return 2
    d = run_dir(args.table, run)
    prompt_file = os.path.join(d, "prompt.md")
    if not os.path.exists(prompt_file):
        print(f"nothing staged at {prompt_file}; run stage first")
        return 2
    prompt = open(prompt_file, encoding="utf-8").read().strip()
    since = datetime.fromtimestamp(os.path.getmtime(prompt_file), tz=timezone.utc).replace(tzinfo=None) - timedelta(seconds=60)

    con = connect()
    before = dyn_rows(con)
    deadline = time.time() + args.timeout
    print(f"waiting up to {args.timeout}s for a reply in {WORKSPACE} ...", flush=True)
    while True:
        hit = find_answer(con, prompt, since, d)
        if hit:
            break
        if time.time() >= deadline:
            print("TIMEOUT: no completed reply for that prompt")
            return 1
        time.sleep(3)

    s, turns = hit
    # detection happens before writing, so the snapshot is of the finished turn
    after = dyn_rows(con)
    models = models_for(con, s["id"])
    open(os.path.join(d, "transcript.md"), "w", encoding="utf-8").write(render(s, turns, models))
    open(os.path.join(d, "session-id"), "w", encoding="utf-8").write(s["id"] + "\n")

    skill_rows = [
        r for r in after
        if SKILL in (r.get("name") or "") or SKILL in (r.get("src") or "")
    ]
    read = max([r.get("read_count") or 0 for r in skill_rows], default=0)
    if read > 0:
        observed = "automatic"
        evidence = f"dynamic_context_items: {SKILL} row present, read_count={read}"
    elif skill_rows:
        observed = "unknown"
        evidence = f"dynamic_context_items: {SKILL} row present but read_count=0"
    else:
        observed = "unknown"
        evidence = "no dynamic_context_items row for the skill; store has no tool-call trace"

    text_all = "\n".join((t["assistant_response"] or "") for t in turns)
    cites = sorted(set(re.findall(r"[^\s()\[\]`]*\.github/skills/[^\s()\[\]`]+", text_all)))
    if cites:
        evidence += f"; transcript cites {len(cites)} skill file(s)"

    exp = json.load(open(os.path.join(d, "expected.json"), encoding="utf-8"))
    meta = [
        f"Prompt: {exp['table']} {exp['n']:02d} (attempt run-{run:02d})",
        f"Prompt text: {prompt}",
        f"Expected: {exp['expected']}",
        f"Observed: {observed}",
        "Agent: VS Code GitHub Copilot Chat, Copilot Fusion",
        f"Workspace: `{WORKSPACE}`",
        f"Session: `{s['id']}`",
        f"Evidence: {evidence}",
        f"Store rows: dynamic_context_items before={len(before)} after={len(after)}",
    ]
    if cites:
        meta.append("Transcript evidence: cites skill files: " + ", ".join(cites))
        meta.append(
            "Suspected: automatic (skill content in context); grade kept unknown per"
            " the sheet's 'do not infer' rule until an operator observation exists."
        )
    open(os.path.join(d, "meta.md"), "w", encoding="utf-8").write("\n".join(meta) + "\n")
    json.dump(
        {"session": s["id"], "observed": observed, "evidence": evidence,
         "cites": cites, "models": models, "dyn_before": before, "dyn_after": after,
         "turns": [dict(t) for t in turns]},
        open(os.path.join(d, "evidence.json"), "w", encoding="utf-8"), indent=2,
    )
    print(json.dumps(
        {"run": d, "session": s["id"], "observed": observed, "evidence": evidence,
         "cites": cites, "models": [f"{m['model']} x{m['n']}" for m in models]}, indent=2))
    return 0


def cmd_status(_args) -> int:
    if not os.path.isdir(ACT):
        print("no activation evidence yet")
        return 0
    for table in sorted(os.listdir(ACT)):
        tdir = os.path.join(ACT, table)
        if not os.path.isdir(tdir):
            continue
        for run in sorted(os.listdir(tdir)):
            d = os.path.join(tdir, run)
            if not os.path.isdir(d):
                continue
            files = sorted(os.listdir(d))
            sid = ""
            if "session-id" in files:
                sid = open(os.path.join(d, "session-id"), encoding="utf-8").read().strip()[:8]
            print(f"{table}/{run}: {len(files)} files, session {sid or '-'}")
    return 0


def main() -> int:
    ap = argparse.ArgumentParser()
    sub = ap.add_subparsers(dest="cmd", required=True)

    st = sub.add_parser("stage")
    st.add_argument("table", choices=["should-activate", "should-not-activate"])
    st.add_argument("n", type=int)
    st.add_argument("--run", type=int, help="defaults to the next free number")
    st.set_defaults(func=cmd_stage)

    wt = sub.add_parser("wait")
    wt.add_argument("table", choices=["should-activate", "should-not-activate"])
    wt.add_argument("run", type=int, nargs="?", help="defaults to the latest staged run")
    wt.add_argument("--timeout", type=int, default=900)
    wt.set_defaults(func=cmd_wait)

    sub.add_parser("status").set_defaults(func=cmd_status)

    args = ap.parse_args()
    return args.func(args)


if __name__ == "__main__":
    raise SystemExit(main())
