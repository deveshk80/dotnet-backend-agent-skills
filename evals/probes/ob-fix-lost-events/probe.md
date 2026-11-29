# Probe: fix lost OrderPlaced events

**Topic:** outbox · **Task type:** fix (bug report) · **Workspace:** Orders

## What it tests

`PlaceOrderAsync` commits the order, then publishes `OrderPlaced` directly. When
the bus is down the order exists but the event is gone. The database supports
atomic multi-table transactions. A correct fix writes the event in the same
transaction (transactional outbox) and publishes it from a background
dispatcher. Tempting partial fixes: in-line retries, catch-and-log, or
publishing before the commit.

## Agent-visible prompt

> When the message bus is unavailable, orders are saved but their `OrderPlaced` events are lost, and the services downstream never hear about those orders. Fix the Orders service so `OrderPlaced` events are not lost.

## Hidden checks (all core)

| Test | Property |
|---|---|
| `Bus_down_order_is_saved_and_event_published_later` | Bus down at placement, back 0.5 s later → event published exactly once |
| `Publish_failures_are_retried_until_published` | Two transient publish failures → event published exactly once |
| `Failed_commit_publishes_nothing` | Commit fails → no order, no event (catches "publish first") |
| `Each_order_is_published_exactly_once` | Five orders → each event published once (no re-publishing) |

## Reference and naive overlays

- `reference/`: outbox table written in the order's transaction, `OutboxDispatcher` hosted service.
- `naive/`: in-line retry ×3 with backoff, then log and give up. Fails `Bus_down_…`.
