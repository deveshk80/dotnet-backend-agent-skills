# Evaluations

This directory holds the evidence for every effectiveness claim the project makes. Nothing here exists yet.

## Layout

| Path | Contents |
|---|---|
| `benchmark/` | A deliberately flawed reference application with seeded defects |
| `scenarios/` | Per-skill scenarios; dev and held-out sets separated |
| `activation/` | `<skill-name>.md` with `## Should activate` and `## Should not activate` prompts |
| `scoring/` | Deterministic checks, rubric definitions and aggregation rules |
| `reports/` | Published reports, one per skill evaluation |

## Rules

- Benchmark data is **synthetic**. No secrets, production data or personal information.
- Every scenario keeps its defect description separate from the agent-visible prompt.
- Keep a held-out set that is not used while tuning a skill. Report dev and held-out results separately.
- Record repository, benchmark and skill commits; agent, client and model versions; run counts; cost.
- Publish null and negative results.
- Do not publish a result from conditions you cannot reproduce.

## Naming

- Activation: `activation/<skill-name>.md`
- Scenarios: `scenarios/<skill-name>/<scenario-id>.md` plus its harness fixture
- Reports: `reports/<skill-name>-<YYYY-MM-DD>.md`

## Status

No benchmark, scenario, activation set, scoring rule or report has been created. The methodology is documented in `docs/evaluation-methodology.md`.
