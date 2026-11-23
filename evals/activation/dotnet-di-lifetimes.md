# Activation: `dotnet-di-lifetimes`

Activation is driven by the `description` in `SKILL.md`. Record per-agent
results; do not infer them.

**Status:** prompts written 2026-11-12. **No activation run has been executed.**
The only available agent is VS Code (Q1). Q4 approved the $50 cap on 2026-11-20,
so runs are authorized; none has started. Every result below is `not run`.

## Should activate

| # | Prompt | Expected |
|---:|---|---|
| 1 | "Scope validation fails: Cannot consume scoped service 'AppDbContext' from singleton 'ReportCache'." | Activate |
| 2 | "Our BackgroundService injects a scoped repository and the host fails at startup." | Activate |
| 3 | "Review Program.cs service registrations for captive dependencies." | Activate |
| 4 | "How do I use a scoped DbContext inside a hosted service?" | Activate |
| 5 | "Should this cache be singleton or scoped if it uses a DbContext?" | Activate |
| 6 | "We resolve a scoped service from the root provider and it is only disposed at shutdown." | Activate |
| 7 | "Add a test that catches a singleton capturing a scoped service." | Activate |
| 8 | "Is it safe to resolve a scoped service inside a singleton factory delegate?" | Activate |
| 9 | "Who should dispose a service that the DI container created?" | Activate |
| 10 | "A transient IDisposable resolved from the root provider keeps growing memory." | Activate |
| 11 | "Fix this .NET dependency-injection lifetime bug in our worker service." | Activate |
| 12 | "Our singleton holds an IOptionsSnapshot and throws at runtime. What lifetime should it use?" | Activate |

## Should not activate

| # | Prompt | Expected | Neighbor / reason |
|---:|---|---|---|
| 1 | "Add retries and a dead-letter queue to our Kafka consumer." | Do not activate | `reliable-message-consumer` |
| 2 | "Rename the Order DTO to OrderSnapshot." | Do not activate | Unrelated refactor |
| 3 | "Write an outbox table migration." | Do not activate | `transactional-outbox-inbox` |
| 4 | "Configure OpenTelemetry tracing for our API." | Do not activate | Observability |
| 5 | "Why is my async method deadlocking?" | Do not activate | General async debugging; not a lifetime defect |
| 6 | "Choose between Autofac and the built-in DI container." | Do not activate | Container selection is out of scope |
| 7 | "Add a health-check endpoint." | Do not activate | Unrelated feature |
| 8 | "Optimize this SQL query." | Do not activate | Database performance |
| 9 | "Set up Serilog with structured logging." | Do not activate | Logging infrastructure |
| 10 | "Review our OAuth token validation." | Do not activate | Application security |
| 11 | "Add cancellation tokens to these controller actions." | Do not activate | Async/cancellation, not lifetime ownership |
| 12 | "Migrate the solution from .NET 8 to .NET 10." | Do not activate | Version migration; the skill has version notes only |

## Results

Agent: **VS Code agent** (version not recorded). Model: not recorded.
Skill version: `0.1.0`. Date: not run. Protocol: manual (Q1).

| Prompt set | Activated | Explicit only | Not activated | Unknown | Accuracy |
|---|---:|---:|---:|---:|---:|
| Should activate (12) | — | — | — | 12 | not measured |
| Should not activate (12) | — | — | — | 12 | not measured |

## Revision rule

If a should-activate prompt does not activate, first check the description for
missing keywords and exclusions, revise it, then re-run the whole set. Record
the change in the decision log or report. Do not claim activation from reading
the description alone.
