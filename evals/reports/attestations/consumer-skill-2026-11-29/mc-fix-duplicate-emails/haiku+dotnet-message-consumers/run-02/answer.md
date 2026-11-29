The duplicate emails come from the consumer's redelivery handling, and I've fixed it in the Notifications service. I could not compile or run the tests: Bash was denied in this session, so I checked the code by reading it.

**Cause**

`OrderConfirmationConsumer` sent the email and then completed the message, but it never recorded that the send had happened. The queue is at-least-once, so the same message can come back after a send has already succeeded. That happens when:
- the lock expires during a slow send (`ExpireLocks` in `InMemoryMessageQueue` shows this),
- `CompleteAsync` throws after the email went out, which causes a redelivery, or
- the sender retries.

Each redelivery sent the email again.

**Fix**

- **`src/Notifications/SentConfirmations.cs`** (new): an `ISentConfirmations` store with an in-memory implementation, keyed on the order ID.
- **`src/Notifications/OrderConfirmationConsumer.cs`**:
  - Before sending, the consumer checks whether this order's confirmation was already sent. If it was, it skips the send and completes the message.
  - The order is: send, then record, then complete.
  - A failed send is abandoned so the message is redelivered.
  - Settlement errors (lock lost, broker failure) are logged instead of thrown, so they can't stop the receive loop.
- **`NotificationsServiceCollectionExtensions.cs`**: registers the store with `TryAddSingleton`.
- **`tests/Notifications.Tests/OrderConfirmationConsumerTests.cs`**: three new tests:
  - a redelivery after completion sends no second email,
  - a lock lost during the send sends no second email and the loop keeps processing,
  - a failed send is retried and sends exactly one email.

I did not commit anything.

**Choices to review**

- **Dedupe key is `OrderId`**, not the message ID, because the business effect is one confirmation per order. The body comes from the sender, so this only holds if the sender is trusted.
- **The record is written after the send.** Writing it before would risk losing the email if the send failed.

**Limits**

- The in-memory store is lost on restart and not shared between instances. A crash between the send and the record can still send a duplicate. Production needs a durable store, ideally written in the same transaction as the order data.
- I did not change two existing behaviours. A malformed message is abandoned and redelivered forever, because the queue never dead-letters on its own. An error from `ReceiveAsync` still ends the loop.

Next step: run `dotnet test Notifications.slnx --nologo` in an environment where Bash is allowed.
