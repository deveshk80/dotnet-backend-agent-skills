The duplicate emails came from the consumer, not the queue. I changed the consumer so each order gets one confirmation email, and the test suite passes (2 of 2).

**Cause:** `OrderConfirmationConsumer` sent the email, then called `CompleteAsync`. `IMessageQueue` is documented as at-least-once: a message is redelivered if its lock expires before completion (for example, a slow mail server), and it can also be redelivered after it was completed. The consumer kept no record of what it had already sent, so every redelivery sent the email again.

**Fix:**
- **`src/Notifications/ProcessedOrderStore.cs`** (new): an `IProcessedOrderStore` with an in-memory implementation, registered in `AddNotifications` with `TryAddSingleton`.
- **`src/Notifications/OrderConfirmationConsumer.cs`**: before sending, the consumer checks whether a confirmation for that `OrderId` was already sent. If so, it logs and skips the send. Otherwise it sends, then records the order. It completes the message in both cases.
- **`tests/Notifications.Tests/OrderConfirmationConsumerTests.cs`**: a new test delivers the same message again after completion and sends a second message for the same order. It expects exactly one email. I did not run this test against the unfixed code to confirm it fails there.

**Choices I made:**
- I deduplicate by order ID, not message ID. Message IDs are stable only across redeliveries of one message, while the customer-facing duplicate can come from a different message for the same order.

**Gaps you should know about:**
- The store is in memory, so it does not survive a restart. A restart after a send but before the record can still resend, and in production a restart would resend every confirmation. Production needs a durable `IProcessedOrderStore`, such as a database table with a unique key on `OrderId`. Without one, this fix only covers redeliveries within one process lifetime.
- A crash between the send and the record still allows one duplicate. Closing that gap fully needs an outbox or a send-and-record step in one transaction.
- Separate issue I noticed but did not change: if `CompleteAsync` throws because the lock was lost, the `catch` calls `AbandonAsync`, which also throws on the lost lock. That exception escapes the loop and stops the consumer. It is worth a look.
