Duplicate emails come from the consumer treating message delivery as exactly-once when the queue is at-least-once. I added a duplicate check to the consumer and tests for the duplicate paths. The suite passes (3/3), but I did not confirm that the new tests fail on the original code: that check was denied by the sandbox.

**Cause**

`OrderConfirmationConsumer` sends the email and then calls `CompleteAsync`. The `IMessageQueue` contract says a message can be delivered again after completion, and again when its lock expires. The consumer had no record of which messages it had already emailed, so every redelivery sent another email. The usual trigger is a lock that expires between the send and the complete call.

**Fix** (`src/Notifications/OrderConfirmationConsumer.cs`)

- Before sending, the consumer checks whether this `MessageId` has already produced an email. If it has, it completes the message and skips the send.
- After a successful send, it records the `MessageId`. The record is bounded to the last 10,000 IDs so memory does not grow without limit.
- A second, related bug: if the lock was already lost, `AbandonAsync` throws, and that exception escaped `ExecuteAsync` and stopped the consumer. The catch now logs that case and keeps consuming, since the broker has already redelivered the message.

**Tests** (`tests/Notifications.Tests/OrderConfirmationConsumerTests.cs`)

- A message redelivered after it was completed sends one email.
- A message whose lock expires after the send sends one email.

**Limitations**

- The duplicate record is in memory, like `InMemoryMessageQueue`. With a durable broker, a process restart could still resend an email for a message delivered again afterwards. Fixing that needs a durable store keyed by `MessageId`, or a unique constraint on the order's confirmation record.
- Nothing is committed. Changes are in the working tree for you to review.
