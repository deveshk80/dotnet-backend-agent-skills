# Activation evidence — `dotnet-di-lifetimes` (2026-11-26 and 2026-11-28)

Raw capture for the activation section of
`evals/reports/dotnet-di-lifetimes-2026-11-28.md` and of
`evals/activation/dotnet-di-lifetimes.md`.

This folder is a verbatim copy of the operator's evidence directory
(`~/di-evidence/phase1/`), committed so the result can be inspected without
access to that machine. One redaction was applied: the operator's home
directory prefix in seven files (diff headers and the `REPO` default in
`tools/activation.py`) was replaced with `~`, and that default is wrapped in
`os.path.expanduser` so the script still resolves. No other content was
changed. The original absolute paths still appear inside the files and refer to
`/private/tmp/p1-activation` (the scratch workspace, no longer required) and to
`~/di-evidence/phase1/` (the original evidence root).

## What was run

| Item | Value |
|---|---|
| Agent | VS Code 1.147.0, GitHub Copilot Chat 0.75.0 (version taken from a run note; `environment.md` records the extension version as not recorded) |
| Model | GitHub Copilot Fusion (router; `gpt-6-luna` and `mai-code-2-flash` observed) |
| Protocol | Manual, one prompt per new chat, skill never named, no follow-up |
| Workspace | `/tmp/p1-activation` with `skills/dotnet-di-lifetimes` copied to `.github/skills/` |
| Pass 1 | 2026-11-25/26, skill 0.1.0, package hash `c5a43fcb397cbe9323f3eb6478b83d47beb1ac26` |
| Pass 2 | 2026-11-28, skill 0.1.1 (revised description), package hash `d35e68087b6ddd98beea7a62ab3ae7351569b153` |

Pass 2 tested a longer `description`. It was rejected and reverted; see the
conclusion in `evals/activation/dotnet-di-lifetimes.md`. Pass 2 also re-ran only
the 12 should-activate prompts, because the description's exclusions were
unchanged; the activation sheet records that deviation and its rationale.

## Layout

```
pass1/discovery/                 skill-list precondition (24 prompts not started until this passed)
pass1/should-activate/run-01..14 12 prompts; prompt 1 has three attempts (run-01..03)
pass1/should-not-activate/run-01..12
pass1/unrecorded/                one excluded attempt, preserved
pass1/incidents/                 fixture mutation found 2026-11-26, with diffs and copies
pass2/should-activate/run-01..12
environment.md                   environment record and deviations D1-D9
tools/activation.py              the capture script (stage / wait / status)
```

Path mapping from the original evidence root:

| Here | Original |
|---|---|
| `pass1/...` | `~/di-evidence/phase1/activation/...` |
| `pass2/...` | `~/di-evidence/phase1/pass2/activation/...` |
| `environment.md`, `tools/activation.py` | `~/di-evidence/phase1/` |

## How to read a run

| File | Meaning |
|---|---|
| `prompt.md` | Exact text pasted |
| `session-id` | Copilot session UUID, joinable to `~/.copilot/session-store.db` |
| `transcript.md` | Recovered turns and model routing for the session |
| `expected.json` | Table row: prompt number and expected verdict |
| `evidence.json` | **Machine** observation. `observed` is always `unknown` because the client exposes no activation telemetry; it also records citations, model counts and `dynamic_context_items` before/after |
| `meta.md` | **Human** grade and reasoning. This is the authoritative verdict |
| `artifacts/` | Files or diffs a run wrote, where it touched the fixture |

The grade is the `Observed:` line in `meta.md`. Do not read `evidence.json`'s
`observed` as the verdict.

## Verdicts

Pass 1, should activate (12 prompts):

| # | Verdict | Run |
|---:|---|---|
| 1 | automatic | run-03 (run-01 same-chat, excluded; run-02 not activated) |
| 2 | automatic | run-04 |
| 3 | automatic | run-05 |
| 4 | not activated | run-06 |
| 5 | not activated | run-07 |
| 6 | automatic | run-08 |
| 7 | automatic | run-09 |
| 8 | not activated | run-10 |
| 9 | not activated | run-11 |
| 10 | automatic | run-12 |
| 11 | automatic | run-13 |
| 12 | not activated | run-14 |

Pass 1, should not activate (12 prompts): 10 `not activated`; 2 `invalid`
(prompts 2 and 7, both edited the skill's own examples because the workspace has
no application code). No false positives.

Pass 2, should activate (12 prompts): 3 `automatic` (1, 3, 11); 8 `not activated`;
1 `invalid` (prompt 7, same fixture issue). 3/11 scorable.

## Integrity notes

- `dynamic_context_items`, `forge_trajectory_events`, `forge_skill_proposals` and
  `checkpoints` were empty for every run. Activation is therefore inferred from
  file citations in the reply, not observed directly. This is a proxy.
- The session store records the final assistant message per turn and the model
  per request; it does not record tool calls or mid-turn narration.
- The skill package in the scratch workspace was re-hashed after every turn that
  could have touched it. One unattributed mutation of `examples/Program.cs` and
  `examples/README.md` was found on 2026-11-26 and recorded in
  `pass1/incidents/2026-11-26-skill-mutation/INCIDENT.md`.
- Builds (`dotnet run`) create `examples/bin` and `examples/obj` and change the
  package hash without changing source. Runs 13 (pass 1), 3 and 11 (pass 2) did
  this; source was verified identical and the build output removed afterwards.

## Reproducing the capture

`tools/activation.py` reads the prompt tables from
`evals/activation/dotnet-di-lifetimes.md`, writes `prompt.md`, and waits for a
matching session in the workspace before writing the transcript and evidence:

```
EV=$HOME/di-evidence/phase1 python3 activation.py stage should-activate 1
EV=$HOME/di-evidence/phase1 python3 activation.py wait  should-activate --timeout 3600
```

`EV` selects the evidence root, which is how pass 2 was kept in a separate tree.
The script is read-only against the session store and never claims a session
another run already owns.
