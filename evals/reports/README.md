# Evaluation reports

**One report is published:** `dotnet-di-lifetimes-2026-11-28.md`. It records the
45-run three-arm matrix and the 24-prompt activation set on VS Code Copilot Chat,
under the manual protocol. No effectiveness claim is made: three runs per arm is a
variance check, the model router is uncontrolled (D5), and skill activation during
the scenario runs was not verified.

## Status

| Item | Status | Blocker |
|---|---|---|
| Benchmark and scenarios | Implemented, deterministic checks verified locally | — |
| Baseline run (task 1.2) | **Recorded 2026-11-22/23**: 15 valid runs, 1 invalid preserved | — |
| Generic arm (task 1.5) | **Recorded 2026-11-24**: 15 valid runs | — |
| Full-skill arm (task 1.5) | **Recorded 2026-11-24**: 15 valid runs | — |
| Activation (task 1.4) | **Recorded 2026-11-26/28**: 24/24 prompts, 2 passes | — |
| First report (task 1.6) | **Published 2026-11-28** | — |
| Second agent (C1) | Not started | Only VS Code was available |

Execution checklist: `evals/runbook/phase-1-testing.md`.

Activation evidence is committed under
`evals/reports/attestations/activation-2026-11-28/`; scenario-run transcripts
remain operator-held under `~/di-evidence/phase1/`.

The plan requires 3 runs per arm per scenario and a $50 total cap (D8). Q4
recorded the maintainer as approver and released the cap on 2026-11-20. Spend was
$0 (free Copilot plan). The ordered execution plan is
`evals/runbook/dotnet-di-lifetimes.md`.

## Rules

- Publish null, negative and invalid runs.
- Report dev and held-out results separately.
- Never publish a run from conditions that cannot be reproduced.
- Use the template in `TEMPLATE.md`; the published report is
  `dotnet-di-lifetimes-2026-11-28.md`.

## What the current evidence does show

Only that the benchmark fixture contains reproducible seeded defects: the test
suite fails 4 of 6 against the fixture and passes 6 of 6 with the reference fix,
verified locally on .NET SDK 10.0.404 (2026-11-12). That is a property of the
benchmark, **not** evidence that the skill improves agent outcomes.
