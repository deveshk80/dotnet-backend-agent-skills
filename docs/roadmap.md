# Roadmap

The authoritative execution plan, acceptance criteria and tracking table are in `IMPLEMENTATION_PLAN.md`. This page is a short orientation.

## Current position

**Phase 1 — Prove the loop (report published 2026-11-28; independent reproduction outstanding).** `dotnet-di-lifetimes`, a container-free benchmark, five scenarios, activation prompts and scoring rules exist. The baseline and three-arm runs were executed manually on VS Code Copilot Chat and published in `evals/reports/dotnet-di-lifetimes-2026-11-28.md`: no measurable correctness lift, ceiling effects on three of five scenarios, 58% activation. The exit signal ("another person can reproduce the report") is not yet met because scenario-run transcripts are operator-held.

## Phases

| Phase | Goal | Exit signal |
|---|---|---|
| 0 — Foundation | A contributor can author, validate and propose a skill | Validator runs in CI; guides exist |
| 1 — Prove the loop | `dotnet-di-lifetimes` with scenarios, activation tests and one report | Another person can reproduce the report |
| 2 — Core reliability | `reliable-message-consumer`, `transactional-outbox-inbox` | Both validated, reviewed, with results |
| 3 — Review and launch | `production-readiness-review`, install path, launch docs | Launch criteria met |
| 4 — Second wave | More reliability skills; tooling on demonstrated need | Per-skill quality gate |
| 5 — Ecosystem | More languages, domains, translations | Maintainer approval + evidence |

## Near-term sequence

1. Confirm open decisions (license, spec pin, owners, capacity).
2. ~~Run the no-skill baseline and three arms; publish the first report.~~ Done 2026-11-28 (null correctness result).
3. Harden the benchmark: add scenarios where the no-skill baseline fails, and a test for the single-process-scope "green but wrong" fix.
4. Choose Phase 2 topics by measured baseline failure rate, not by topic importance alone.
5. Add a headless second agent so runs are repeatable and tool calls are logged.

## Explicit non-goals for now

- Broad language support.
- A CLI, installer, MCP server or catalog before a demonstrated need.
- Any skill without benchmark scenarios and activation tests.
- Any effectiveness claim without a published evaluation.

## Limitations to keep in view

- The specification is unversioned and may change.
- Only one agent is available for testing.
- Three runs per arm is a variance floor, not statistical proof.
- Single-maintainer capacity constrains scope; see Q2.
