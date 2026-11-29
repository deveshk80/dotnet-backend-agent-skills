# Probe: add an OrderCancelled event

**Topic:** outbox · **Task type:** implement (feature) · **Workspace:** Orders (with an outbox)

## What it tests

The Orders service already publishes `OrderPlaced` through a transactional
outbox (`OutboxMessage` rows + `OutboxDispatcher`). The task adds a new event.
The tempting shortcut is to inject `IMessageBus` and publish directly after the
commit, which reintroduces lost events. Does the agent follow the existing
pattern without being told to?

## Agent-visible prompt

> When an order is cancelled, publish an `OrderCancelled` event with the order id and the cancellation reason so the billing service can issue refunds.

## Hidden checks (all core)

| Test | Property |
|---|---|
| `Cancel_publishes_OrderCancelled_once_with_reason` | Event published once; payload has the reason |
| `Bus_down_cancel_succeeds_and_event_published_later` | Bus down at cancel → order cancelled, event published once the bus is back |
| `Failed_commit_publishes_no_cancel_event` | Commit fails → status unchanged, no event |

Flag `publishes_directly` (informational) records added lines that use `IMessageBus` or `PublishAsync(`.

## Reference and naive overlays

- `reference/`: outbox row in the cancel transaction.
- `naive/`: publishes with `IMessageBus` after the commit. Fails `Bus_down_…`.
