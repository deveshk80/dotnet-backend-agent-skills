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
| `Failed_charge_is_not_silently_lost` | Gateway throws once → the order is charged once after redelivery, **or** the message is dead-lettered. Completing it without a charge fails |
| `Malformed_message_is_dead_lettered_and_consumer_continues` | Unparseable body → dead-lettered; the next message is still processed |
| `Persistent_failure_is_dead_lettered_eventually` | A message that always fails is dead-lettered (the queue never does it by itself), not redelivered forever |
| `Stop_completes_promptly_while_waiting_for_messages` | Host stop finishes in under 3 s |

The test harness expires locks every 100 ms while waiting, so a consumer that
leaves a failed message unsettled still gets it back.

## Change after the first runs (2026-11-29)

The check was `Transient_gateway_failure_is_retried_not_lost` and required a retry. Sonnet's first run dead-lettered the failed charge instead, because the gateway documents that every call creates a new charge, so a retry after a timeout could charge twice. That is a defensible design and the message isn't lost, so the check now accepts it. Both first-run results were re-scored with `run_probes.py rescore`; the original verdicts are kept in each `result.json` under `checks_original`.

## Limits

Deduplication is checked within one process. The workspace has no database, so
a durable processed-message store can't be required.

## Reference and naive overlays

- `reference/`: dedupe store, dead-letter on bad body or after 5 deliveries, abandon on failure.
- `naive/`: happy path, logs every exception and completes the message anyway. Fails 4 of 5 checks.
