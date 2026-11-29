Customers were getting duplicate confirmations because the consumer sent an email on every delivery of a message, and the queue delivers the same message more than once. I added a check so a message that has already been handled is not sent again. The build succeeds and all tests pass (2 of 2, including a new one).

**Cause:** `OrderConfirmationConsumer` never recorded which messages it had handled. `IMessageQueue` documents at-least-once delivery, where a message is redelivered if its lock expires before completion, or even after it was completed. Each redelivery sent another email.

**Fix:**
- **`src/Notifications/Messaging/IProcessedMessageStore.cs`** (new): an interface for recording handled `MessageId`s, plus an in-memory implementation for development and tests.
- **`OrderConfirmationConsumer.cs`**: if the message ID is already recorded, it completes the message and skips the email. Otherwise it sends the email, records the ID, then completes the message.
- **`NotificationsServiceCollectionExtensions.cs`**: registers the in-memory store with `TryAdd`, so production can supply a durable one.
- **`OrderConfirmationConsumerTests.cs`**: added `Redelivered_message_does_not_send_a_second_email`, which completes a message, redelivers it, and asserts only one email was sent.

**Limits you should know about:**
- **The in-memory store is not enough for production.** It is lost on restart, so a restart can still cause a duplicate. Production needs a durable store, such as a table with a unique key on the message ID, and that is not in this repo yet.
- **A crash between sending and recording still allows one duplicate.** Closing that gap needs a transactional outbox or an idempotency key the mail provider honours.
- **I keyed on `MessageId`, not `OrderId`.** This assumes the sender reuses the same message ID on retries. If the upstream publisher can emit two messages for one order with different IDs, dedupe on `OrderId` as well.

**Separate bug I did not fix:** if `CompleteAsync` throws because the lock was lost, the `catch` calls `AbandonAsync`, which also throws because the lock is gone. That exception escapes `ExecuteAsync` and stops the consumer. It is in the same file, so it is worth a follow-up.

Nothing is committed.
