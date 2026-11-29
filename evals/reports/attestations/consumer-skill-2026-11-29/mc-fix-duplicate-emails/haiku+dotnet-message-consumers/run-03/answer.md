I'm stopping the check that runs the new tests against the original code. The permission system denied that command, and I won't work around it. Nothing ran, so the consumer file still has my fix.

## Cause

`OrderConfirmationConsumer.ExecuteAsync` (`src/Notifications/OrderConfirmationConsumer.cs`) had three problems:

1. **Settle order was wrong.** It sent the email and then completed the message. If the lock was lost, `CompleteAsync` threw. The `catch` then abandoned the message, which redelivered it, and the email went out again.
2. **No dedupe.** Nothing recorded that an order had been confirmed, so every redelivery sent the email again.
3. **Settlement errors escaped the loop.** If `AbandonAsync` also failed (lock already gone), the exception left `ExecuteAsync` and stopped the consumer.

## Fix

- **Dedupe key:** `OrderId`. The business effect is one confirmation per order, and the sender's `MessageId` isn't needed for this.
- **Order:** check the set, send, record the order id, then complete.
- **Settlement:** `CompleteAsync` and `AbandonAsync` now run through `TrySettleAsync`, which logs failures and doesn't rethrow. A failed settle just means redelivery, and the dedupe check skips it.
- **Tests:** added two regression tests to `OrderConfirmationConsumerTests.cs`:
  - a redelivery after completion sends no second email;
  - a lock lost during the send sends one email per order, and the loop keeps processing the next message.

## Verification

`dotnet test tests/Notifications.Tests` → **3 passed, 0 failed**.

I did not confirm that the two new tests fail on the original code. That check was denied, so the regression coverage is unverified against the old behavior.

## Limits and follow-ups

- **The dedupe set is in memory.** It's lost on restart and isn't shared between instances, so a restart can still cause a duplicate. Production needs a durable store, such as a processed-orders table written with the other changes.
- **Malformed messages are still abandoned indefinitely** with no delivery limit. That's a poison-message problem, not the duplicate-email cause, so I left it alone. The skill guidance says to dead-letter these.
- **I haven't committed anything.** The changes are in the working tree.
