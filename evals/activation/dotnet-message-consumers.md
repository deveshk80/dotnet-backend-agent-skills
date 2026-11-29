# Activation: `dotnet-message-consumers`

Activation is driven by the `description` in `SKILL.md`. Record per-agent
results; do not infer them.

**Status:** prompts written 2026-11-29. Not run yet.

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
