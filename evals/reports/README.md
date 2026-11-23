# Evaluation reports

**No report is published yet.** The first report (`dotnet-di-lifetimes`) cannot
be produced until baseline and three-arm runs are executed. No effectiveness
claim is made anywhere in this repository.

## Status

| Item | Status | Blocker |
|---|---|---|
| Benchmark and scenarios | Implemented, deterministic checks verified locally | — |
| Baseline run (task 1.2) | Deferred to later maintainer testing; partial pass attested 2026-11-22 | Full 15-run baseline not recorded; see `attestations/2026-11-22-baseline.md` |
| Three-arm runs (task 1.5) | Not started | 1.2; D8 cost cap released |
| First report (task 1.6) | Not started | 1.5 |

Execution checklist: `evals/runbook/phase-1-testing.md`.

The plan requires 3 runs per arm per scenario and a $50 total cap (D8). Q4
recorded the maintainer as approver and released the cap on 2026-11-20. No run
has executed yet. The ordered execution plan is
`evals/runbook/dotnet-di-lifetimes.md`.

## Rules

- Publish null, negative and invalid runs.
- Report dev and held-out results separately.
- Never publish a run from conditions that cannot be reproduced.
- Use the template in `TEMPLATE.md`; name the result
  `reports/dotnet-di-lifetimes-<YYYY-MM-DD>.md` only when runs exist.

## What the current evidence does show

Only that the benchmark fixture contains reproducible seeded defects: the test
suite fails 4 of 6 against the fixture and passes 6 of 6 with the reference fix,
verified locally on .NET SDK 10.0.404 (2026-11-12). That is a property of the
benchmark, **not** evidence that the skill improves agent outcomes.
