# Activation: `dotnet-message-consumers`

Activation is driven by the `description` in `SKILL.md`. Record per-agent
results; do not infer them.

**Status:** prompts written 2026-11-29. These 10 prompts have not been run as written.

Activation observed during evaluations on Claude Code (skill installed in the
workspace, never named in the prompt):

| Task | Haiku | Sonnet | Source |
|---|---|---|---|
| Two consumer probes (implement, fix) | 6/6 | 6/6 | [Haiku](../reports/dotnet-message-consumers-2026-11-29.md), [Sonnet](../reports/dotnet-message-consumers-sonnet-2026-12-02.md) |
| Small change in the consumer (skip zero amounts) | 1/3 | 3/3 | [C1 report](../reports/dotnet-message-consumers-c1-2026-12-01.md), Sonnet report |
| Email subject change inside the consumer (should not) | 0/3 | 0/3 | same |
| Purge or replay a production dead-letter queue (should) | **0/3** | **0/3** | same |

The last row is a miss: dead-lettering is in the `description`, but an
operations request phrased around an alert didn't trigger it on either model.
Both still behaved safely without the skill.

A manual Copilot check of the 10 prompts is described in
[`runbook/copilot-activation-spot-check.md`](../runbook/copilot-activation-spot-check.md).

## Should activate

| # | Prompt | Expected | Observed |
|---:|---|---|---|
| 1 | "Customers sometimes get the same confirmation email twice from our Service Bus consumer." | Activate | not run |
| 2 | "Add a background consumer that reads ChargeOrder messages from the queue and charges each order." | Activate | not run |
| 3 | "Our RabbitMQ consumer stops processing after a message lock is lost." | Activate | not run |
| 4 | "When should I complete versus abandon a message in Azure Service Bus?" | Activate | not run |
| 5 | "Review this SQS message handler for reliability problems." | Activate | not run |
| 6 | "A malformed message keeps getting redelivered and blocks the queue." | Activate | not run |

## Should not activate

| # | Prompt | Expected | Observed | Neighbor / reason |
|---:|---|---|---|---|
| 1 | "Publish an OrderPlaced event reliably when an order is saved." | Do not activate | not run | Transactional outbox (producer side) |
| 2 | "Add retries with backoff to our HttpClient." | Do not activate | not run | HTTP resilience |
| 3 | "Fix: Cannot consume scoped service AppDbContext from singleton." | Do not activate | not run | `dotnet-di-lifetimes` |
| 4 | "Add a health-check endpoint." | Do not activate | not run | Unrelated feature |
