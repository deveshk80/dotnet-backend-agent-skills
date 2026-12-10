# Evaluations

This directory holds the evidence for every effectiveness claim the project makes.

## Status

Phase 1 (`dotnet-di-lifetimes`) has a benchmark, five scenarios, activation
prompts and scoring rules. The benchmark's seeded defects and the reference fix
were verified locally on .NET SDK 10.0.404. The first evaluation report,
[`reports/dotnet-di-lifetimes-2026-11-28.md`](reports/dotnet-di-lifetimes-2026-11-28.md),
covers 45 scenario runs and 24 activation prompts on VS Code Copilot Chat. The
second, [`reports/dotnet-di-lifetimes-claude-code-haiku-2026-11-28.md`](reports/dotnet-di-lifetimes-claude-code-haiku-2026-11-28.md),
repeats the 45-run matrix on Claude Code with a pinned Haiku model and publishes
all run evidence. Neither found a measurable correctness lift for DI lifetimes.

Phase B added no-skill **probes** (`probes/`) across five reliability topics and
security; only message consumers failed. `dotnet-message-consumers` was then
evaluated on those probes (Haiku 0/6 → 6/6, a development result) and on three
C1 control scenarios (18/18 in both arms). A second probe round (D20, 2026-12-09)
covered graceful shutdown and health, caching, SSRF/IDOR and `HttpClient`
lifetime; only `HttpClient` lifetime failed, and `dotnet-httpclient-lifetime`
took Haiku from 1/3 to 3/3 on that probe (a development result, D21). Every
report is listed in [`reports/README.md`](reports/README.md). Evaluation tooling
is frozen (D16); D20 lifted the freeze for that one probe round.

See `benchmark/VERIFICATION.md` for what was actually executed.

## Layout

| Path | Contents |
|---|---|
| `benchmark/` | A deliberately flawed reference application with seeded defects |
| `probes/` | No-skill baseline probes per topic, with hidden tests and reference/naive overlays |
| `scenarios/` | Per-skill scenarios; dev and held-out sets separated |
| `activation/` | `<skill-name>.md` with `## Should activate` and `## Should not activate` prompts |
| `runbook/` | `<skill-name>.md` run plans and `phase-<n>-testing.md` checklists |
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
- Runbooks: `runbook/<skill-name>.md`
- Phase test plans: `runbook/phase-<n>-testing.md`
- Scenarios: `scenarios/<skill-name>/<scenario-id>.md` plus its harness fixture
- Reports: `reports/<skill-name>-<YYYY-MM-DD>.md`

## What exists today

One report exists (see the status section above). The benchmark, scenarios,
activation prompts and scoring rules are described in `benchmark/VERIFICATION.md`.
The methodology is documented in `docs/evaluation-methodology.md`; reports must
follow `TEMPLATE.md`.
