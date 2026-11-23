# Evaluation report template

Copy this file to `reports/<skill-name>-<YYYY-MM-DD>.md` only when at least the
baseline and three-arm runs exist. Delete sections that do not apply rather than
inventing values.

## Header

| Field | Value |
|---|---|
| Skill | `dotnet-di-lifetimes` |
| Skill version / commit | |
| Benchmark commit | |
| Report date | |
| Evaluator | |
| Protocol | Manual (VS Code) / automated (agent, CLI) |
| Spend | $ against the $50 cap (D8) |

## Environment

| Item | Value |
|---|---|
| OS | |
| .NET SDK | |
| Agent / client version | |
| Model identifier | |
| Discovery path | |
| Permissions / tools | |
| Time budget per run | |

## Scenarios and arms

| Scenario | Split | Arm | Runs | Deterministic pass | Rubric median | Cost |
|---|---|---|---:|---:|---:|---:|
| `dev-fix-captive-dependency` | Dev | No skill | | | | |
| | | Generic | | | | |
| | | Full skill | | | | |
| `heldout-fix-hosted-service-scope` | Held-out | No skill | | | | |
| | | Generic | | | | |
| | | Full skill | | | | |
| `dev-review-lifetimes` | Dev | No skill | | | | |
| | | Generic | | | | |
| | | Full skill | | | | |
| `dev-simplicity-pending-count` | Dev | No skill | | | | |
| | | Generic | | | | |
| | | Full skill | | | | |
| `dev-negative-activation-rename` | Dev | No skill | | | | |
| | | Generic | | | | |
| | | Full skill | | | | |

## Per-run results

| Run | Scenario | Arm | Outcome | Checks | Notes / invalid reason |
|---|---|---|---:|---|---|
| | | | | | |

## Activation

| Agent | Should-activate accuracy | Should-not accuracy | Notes |
|---|---:|---:|---|
| | | | |

## Spread

Report min / median / max per arm per scenario. Three runs per arm is a variance
check, not statistical significance.

## Limitations

- Manual runs have lower repeatability than headless runs.
- Only one agent was available (C1); results do not generalize to other agents.
- The benchmark uses synthetic in-memory services, not a real database or broker.
- The fixture is public and may appear in training data.

## What this result does not prove

- That the skill improves outcomes outside these scenarios.
- That the skill is correct for every .NET application or container.
- That an agent followed the skill's instructions in unobserved steps.

## Failed and null runs

List every failed, invalid or null run and what it means. Do not delete runs.

## Deviations

Record any change to prompts, fixtures, run counts or scoring after a run, and
re-run the affected baseline.
