I fixed the duplicate emails in the consumer. The solution's tests now pass (6 of 6), including the new ones.

## Cause
The queue delivers **at least once**, as documented in `IMessageQueue.cs`: a message can come back after its lock expires, or even after it was completed. `OrderConfirmationConsumer` sent an email on every delivery without checking whether one had already gone out.

Two related problems in the same loop made this worse:
- **Lost lock:** if the lock expired during a send, `CompleteAsync` threw. The `catch` then called `AbandonAsync` on the same lost lock, which threw again and escaped `ExecuteAsync`. By .NET's default, that stops the host.
- **Send timeouts:** these surface as `OperationCanceledException`, which the `catch` filter excluded, so a timeout would also stop the consumer.

## Fix
- **Skip repeats:** a new `ISentConfirmationStore` records each order after its email is sent. Later deliveries for that order are completed without sending.
- **Keyed on order ID:** this also covers an order published twice under different message IDs. If one order should ever get a second `OrderConfirmed` email, such as after an amendment, this would suppress it.
- **Keep consuming:** a failed complete or abandon is now logged, and send timeouts are retried like other failures.

I added tests for a lock lost during a send, a repeat delivery after completion (same and new message ID), and a retry after a failure or timeout.

## Before you ship
**The new store is in memory only, so this isn't a complete production fix.** Its records disappear on restart and aren't shared between instances. You need a durable, shared `ISentConfirmationStore`, registered before `AddNotifications()`. The repo has no database, so I didn't pick one.

Some duplicates can still happen even with a durable store:
- **Crash or store failure:** if it happens after the send but before the order is recorded, the email goes out again.
- **Concurrent instances:** two could both pass the check before either records the order. Preventing that needs an atomic claim with an expiry.
- **Ambiguous timeouts:** the mail provider may accept an email but time out before replying, and the retry sends it again. If your provider supports idempotency keys, passing the order ID would close this and the two cases above, within the provider's deduplication window.

## Separate issue, not changed
Failed messages are retried immediately and without limit, and the queue never dead-letters them itself. A malformed message will loop forever, and repeated ambiguous timeouts could send many copies. I suggest dead-lettering invalid messages and capping `DeliveryCount`. The cap is your call, so tell me the limit if you want it added.
