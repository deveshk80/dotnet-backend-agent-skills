---
name: dotnet-message-consumers
description: >-
  Write, fix and review .NET message consumers on at-least-once queues and
  brokers (Azure Service Bus, RabbitMQ, Amazon SQS, Kafka, in-process queues):
  deduplicating redelivered messages before side effects, when to complete,
  abandon or dead-letter, handling settlement failures such as a lost lock
  without stopping the receive loop, poison messages and graceful shutdown.
  Use when implementing or changing code that receives and processes queue
  messages, when duplicate side effects (double charges, repeated emails)
  appear, or when asked to purge, replay or clear a dead-letter queue (DLQ),
  for example to stop a DLQ alert. Not for publishing events (transactional
  outbox), HTTP retry policies, or BackgroundService questions unrelated to
  message handling.
metadata:
  domain: dotnet
  maturity: experimental
  version: "0.1.1"
  last-reviewed: "2026-12-08"
  tested-against: "dotnet SDK 10.0.404 (probe workspaces); Claude Code 2.1.332 with claude-haiku-5-5 (probes 2026-11-29, C1 scenarios 2026-12-01); Claude Code 2.1.334 with claude-sonnet-5-5 (probes and C1 scenarios, 2026-12-02); 0.1.1 description check on both models (2026-12-08)"
---

# .NET message consumers

## 1. Purpose

Most queues and brokers deliver **at least once**. Two rules follow, and most
consumer bugs break one of them:

> **1. Every message can arrive more than once.** A side effect (a charge, an
> email, an insert) must be idempotent or deduplicated *before* it happens.
>
> **2. The receive loop must outlive any single message.** Nothing that goes
> wrong with one message (parsing, the handler, or settling it) may end the loop.

Redelivery is normal, not an error: a lock or visibility timeout expires, the
process restarts mid-message, a settle call fails, or the sender retries. Brokers
document this; read the SDK docs for the queue in use.

## 2. When to use, and when not

Use when writing or changing a consumer, a `BackgroundService` that receives
from a queue, or a handler; when reviewing one; when users report duplicate
side effects or messages that "disappear"; or when asked to purge, replay or
clear a dead-letter queue (see section 7 before running anything).

Not for: publishing events reliably (that's a transactional outbox), HTTP client
retries, or worker questions that don't involve receiving messages.

## 3. Inspect before changing

- **Delivery guarantee and redelivery triggers**: lock or visibility timeout, what
  happens to an unsettled message, whether a completed message can come back.
- **Dead-lettering**: does the broker dead-letter automatically after N deliveries
  (Service Bus `MaxDeliveryCount`), or must the consumer do it?
- **Each side effect**: is it idempotent? Does the downstream API accept an
  idempotency key? Can its outcome be checked after a timeout?
- **Existing conventions**: a processed-messages table, inbox, or dedup store
  already in the codebase. Reuse it.

State assumptions you couldn't verify (for example "assuming the broker doesn't
dead-letter by itself").

## 4. Workflow

1. **List the side effects** of handling one message and mark each idempotent or not.
2. **Choose a dedup key from a trusted identifier**: the business key (order id,
   payment id) for business effects, or the broker's message id when the sender
   sets it reliably. Don't trust a key the sender can choose freely (see section 7).
3. **Deduplicate before the side effect.** Check the key; if already done, settle
   the message as complete and stop. Record the key *after* the effect succeeds,
   in the same transaction as the business write when there is one. For an
   external non-idempotent call, pass an idempotency key derived from the message,
   or record an "in progress" claim first so a redelivery can't repeat it blindly.
4. **Settle in this order: side effect → record → complete.** Completing (acking)
   first stops duplicates but loses the message whenever the effect then fails.
5. **Classify failures:**

   | Failure | Action |
   |---|---|
   | Malformed or invalid message | Dead-letter now with a reason; retrying won't help |
   | Transient (timeout, 5xx, broker hiccup) | Abandon, or let the lock expire, so it's redelivered; bounded by delivery count |
   | Still failing after N deliveries | Dead-letter with the reason, unless the broker does this itself |
   | Unknown outcome of a non-idempotent call | Don't retry blindly: check the outcome, use an idempotency key, or dead-letter for review |

6. **Contain settlement errors.** `Complete`, `Abandon` and `DeadLetter` can throw
   (lock lost, connection dropped). Catch around settlement separately, log, and
   carry on: the message comes back and step 3 handles it. A `catch` block that
   calls `Abandon` must not let *that* exception escape the loop.
7. **Keep the loop alive.** Wrap each message's handling so only cancellation
   ends the loop. Since .NET 6 an exception escaping `ExecuteAsync` stops the host
   by default; with `BackgroundServiceExceptionBehavior.Ignore` the consumer dies
   silently instead. Neither is a fix.
8. **Shut down cleanly.** Pass the stopping token to receive and handler calls;
   on cancellation stop receiving and leave an unfinished message unsettled so it
   is redelivered. Never complete a message whose work didn't finish.
9. **Test the failure paths** (section 6) and run them.

Shape of the loop (illustrative; adapt to the SDK):

```csharp
while (!stoppingToken.IsCancellationRequested)
{
    Message message;
    try { message = await queue.ReceiveAsync(stoppingToken); }
    catch (OperationCanceledException) { break; }

    try
    {
        await HandleAsync(message, stoppingToken); // dedupe → effect → record → complete
    }
    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
    {
        break; // unsettled: redelivered after shutdown
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Message {Id} failed", message.Id);
        await TrySettleAsync(() => message.DeliveryCount >= MaxDeliveries
            ? queue.DeadLetterAsync(message, ex.Message)
            : queue.AbandonAsync(message)); // swallows and logs settlement errors
    }
}
```

## 5. Common wrong fixes

| Wrong fix | Why it's wrong |
|---|---|
| Complete the message before doing the work | Stops duplicates, but any failure after that loses the message |
| Catch, log and complete every failure | Failed messages are silently dropped |
| Retry forever, or abandon with no delivery limit | Poison messages loop for ever and block or burn the queue |
| Dedupe on nothing, or on a key the sender controls | Duplicates still cause double effects, or an attacker can suppress real messages |
| Let a settle exception escape the `catch` | One lost lock stops all processing |
| Retry a non-idempotent payment call after a timeout | The first call may have succeeded; the customer is charged twice |
| Set `BackgroundServiceExceptionBehavior.Ignore` | Hides the crash; the consumer stops quietly |

## 6. Tests to add

- Same message delivered twice → the side effect happens once.
- Handler fails once → the message isn't lost; it's processed on redelivery (or dead-lettered, for an unknown outcome).
- Malformed message → dead-lettered, and the next message is still processed.
- Lock lost during a slow handler → no second side effect, and the loop keeps processing.
- Message that always fails → dead-lettered after the delivery limit.
- Stop → the host stops promptly while waiting for messages.

## 7. Security and operations

- **Untrusted input:** message bodies and headers are input. Validate them; never
  use them directly in SQL, file paths or type names.
- **Deserialization:** use explicit contracts with `System.Text.Json`. Never let the
  payload choose the type (`TypeNameHandling.All`/`Auto`, `BinaryFormatter`).
- **Dedup keys:** derive them from trusted identifiers. If any sender can pick the
  message id, a chosen id can poison or bypass deduplication.
- **Retries:** bound attempts and backoff; no retry storms.
- **Poison messages:** dead-letter after a bounded number of attempts; never drop silently.
- **Sensitive data:** keep secrets and personal data out of logs and dead-letter
  reasons; set retention for dedup tables and stored messages.
- **Transport:** keep TLS and broker authentication on; least-privilege credentials.
- **Destructive operations:** purging a dead-letter queue or replaying messages
  changes data. Explain the effect and ask before doing it; never against production.
- **Resource limits:** bound concurrency, prefetch and batch size so a flood of
  messages can't exhaust the service.
- **Diagnostics:** health endpoints must not expose connection strings or stack traces.

## 8. Working rules for the agent

- Follow the codebase's existing consumer and dedup conventions unless they're unsafe.
- Prefer the smallest change that satisfies both rules; justify any new infrastructure
  (an inbox table, a new library).
- Explain the dedup key and settlement order you chose, and the alternatives.
- Run the build and the tests when you can. Never claim a test passed unless you
  ran it and saw it pass; say which checks you didn't run and why.
- Ask before destructive or production-affecting operations (section 7).

## 9. Limits

- An in-memory dedup set is lost on restart and isn't shared between instances.
  Production needs a durable store (a processed-messages table, ideally written in
  the same transaction as the business change).
- Broker-specific settings (sessions, ordering, prefetch tuning) are only outlined
  here; check the SDK documentation.
- Experimental: no external .NET review yet.
