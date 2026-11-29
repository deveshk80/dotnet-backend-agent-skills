Duplicate order emails come from the consumer, not the queue. The queue is at-least-once by design (its interface doc says so), but `OrderConfirmationConsumer` sends an email on every delivery and never checks whether it already handled that message. Redelivery happens when a lock expires before `CompleteAsync`, when a lock is lost, or when the sender retries. Each redelivery sends the email again.

**Fix**

- **`src/Notifications/ProcessedMessageStore.cs`** (new): an `IProcessedMessageStore` with `TryClaim(messageId)` and `Release(messageId)`, plus an in-memory implementation.
- **`src/Notifications/OrderConfirmationConsumer.cs`**: before sending, the consumer claims the `MessageId`. If the claim fails, it logs the duplicate and completes the message without sending. If the send throws, it releases the claim so the redelivery can retry. A claim is kept after a successful send, even if `CompleteAsync` later fails, so the email isn't sent twice.
- **`src/Notifications/NotificationsServiceCollectionExtensions.cs`**: registers the store as a singleton.
- **`tests/Notifications.Tests/OrderConfirmationConsumerTests.cs`**: two new tests. One checks that a message redelivered after completion sends one email. The other checks that a failed send is retried on redelivery.

`dotnet test Notifications.slnx` passes: 3 of 3 tests. I didn't run the new tests against the unfixed code to confirm they fail there, so that is unverified. I did not commit anything.

**Limits and things I did not change**

- The in-memory store is lost on restart and isn't shared between instances. For production, back `IProcessedMessageStore` with a durable store, such as a table with a unique key on `MessageId`, so the check survives restarts and works across replicas. Without that, a restart can still resend an email.
- Pre-existing bug, not fixed: if `CompleteAsync` throws (for example, the lock was lost), the `catch` calls `AbandonAsync`, which also throws. That exception leaves the `while` loop and stops the consumer. The new dedupe makes the redelivery harmless, but the consumer can still die. I'd fix this in a separate change.
