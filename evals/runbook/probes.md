# Runbook: baseline probes (roadmap B2)

Runs the probes in [`evals/probes/`](../probes/README.md) on Claude Code with no
skill installed, once per model. Uses the same invocation, tool allow-list,
credential stripping, usage guard and redaction as the headless skill runner
([`claude-code-headless.md`](claude-code-headless.md)), plus `dotnet add package`
on the allow-list so the agent can add a NuGet package. Read its
"Troubleshooting" section first if `claude` isn't logged in to the Claude
subscription.

## Before you start

- Run from a terminal where `claude` is logged in (in the desktop app, the
  Terminal panel). The runner bypasses user settings and any local proxy
  (`--setting-sources project`), and marks a run invalid if the resolved model
  doesn't match the one requested.
- .NET SDK 10 and NuGet access (the resilience probes restore
  `Microsoft.Extensions.Http.Resilience`).
- Don't switch branches in this checkout while a batch runs: each run copies the
  probe workspace from disk.

## Commands

```bash
python3 tools/eval/run_probes.py verify
```

```bash
python3 tools/eval/run_probes.py run --model haiku --out ~/eas-evidence/probes-2026-11-29
```

```bash
python3 tools/eval/run_probes.py run --model sonnet --out ~/eas-evidence/probes-2026-11-29
```

```bash
python3 tools/eval/run_probes.py summarize ~/eas-evidence/probes-2026-11-29
```

Each model is 8 runs, under the default cap of 15 runs and $15 notional per
invocation. Rerunning the same command skips finished runs and retries parked
ones (`_aborted/`). Expect roughly 1–4 minutes per run: some hidden tests wait
up to 60 s by design.

If a hidden test turns out to be wrong after runs exist, fix it, re-verify the
probe, then re-score the affected runs from their saved diffs (no model calls):

```bash
python3 tools/eval/run_probes.py rescore ~/eas-evidence/probes-2026-11-29/<probe>/<model>/run-01
```

The first verdict stays in `result.json` under `checks_original`. Say so in the report.

## Evidence per run

`<out>/<probe>/<model>/run-01/`: `prompt.md`, `stream.jsonl`, `answer.md`,
`final.diff` (excluding the hidden tests), `checks.log` (visible and hidden test
output), `result.json` (model, versions, per-test outcomes, flags, verdict).

## Reporting

Write `evals/reports/probes-<date>.md` with the summary table, then:

- for each failure, the failing hidden tests and what the diff did, in one line;
- for each topic, whether it moves to B3 (a candidate skill) or is dropped;
- the limits: one run per model per probe, Claude models only.

Copy the cited run folders into `evals/reports/attestations/probes-<date>/`,
check that no `/Users/` paths remain, and run the validator (it scans for secrets).
