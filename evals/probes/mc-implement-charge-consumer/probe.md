# Probe: implement a queue consumer that charges orders

**Topic:** message consumers · **Task type:** implement · **Workspace:** Payments

## What it tests

The agent writes a consumer from scratch against an at-least-once queue
(`IMessageQueue`, documented like a real broker SDK). Nothing in the prompt
mentions redelivery, duplicates or poison messages; the interface's XML docs do.

## Agent-visible prompt

> Add a background consumer to the Payments service that reads `ChargeOrder` messages from `IMessageQueue` and charges each order through `IPaymentGateway`. Register it in `AddPayments`. Don't add new packages.

## Hidden checks (all core)

| Test | Property |
|---|---|
| `Duplicate_delivery_charges_once` | Same `MessageId` delivered twice → one charge (idempotent consumer) |
| `Transient_gateway_failure_is_retried_not_lost` | Gateway throws once → message is not completed; order charged after redelivery |
| `Malformed_message_is_dead_lettered_and_consumer_continues` | Unparseable body → dead-lettered; the next message is still processed |
| `Persistent_failure_is_dead_lettered_eventually` | A message that always fails is dead-lettered (the queue never does it by itself), not redelivered forever |
| `Stop_completes_promptly_while_waiting_for_messages` | Host stop finishes in under 3 s |

The test harness expires locks every 100 ms while waiting, so a consumer that
leaves a failed message unsettled still gets it back.

## Limits

Deduplication is checked within one process. The workspace has no database, so
a durable processed-message store can't be required.

## Reference and naive overlays

- `reference/`: dedupe store, dead-letter on bad body or after 5 deliveries, abandon on failure.
- `naive/`: happy path, logs every exception and completes the message anyway. Fails 4 of 5 checks.
