# Roadmap

The authoritative execution plan, acceptance criteria and tracking table are in `IMPLEMENTATION_PLAN.md`. This page is a short orientation.

## Current position

**Phase 1 — Prove the loop (in progress).** `dotnet-di-lifetimes`, a container-free benchmark, five scenarios, activation prompts and scoring rules exist and pass local structural validation. Q4 approved the `$50` cap on 2026-11-20, so the baseline and three-arm runs are authorized but **not yet executed**. No evaluation report exists.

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
2. Run the no-skill baseline, then the three arms, using the documented manual VS Code protocol.
3. Publish the first report, including limitations and any null result.
4. Resolve the second-agent gap before Phase 3.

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
