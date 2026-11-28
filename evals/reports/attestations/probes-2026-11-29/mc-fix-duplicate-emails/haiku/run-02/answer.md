I fixed the duplicate sends in the Notifications consumer and added tests for them. I could not build or run the tests: the shell was denied for this session, so everything is checked by reading only.

**Cause:** `OrderConfirmationConsumer` sent the email and then completed the message, and it had no record of which messages were already sent. The queue contract (`IMessageQueue`) says delivery is at-least-once, and a message can come back after it was completed. Any redelivery therefore sent the email again. Redeliveries happen in three ways:
- A lock expires while the email is being sent, so the message is delivered to the consumer again.
- The send succeeds, but `CompleteAsync` throws. The `catch` then abandons the message, and it is redelivered and sent again.
- A send fails, the message is abandoned, and it is retried. This is the intended retry, but nothing stopped it from also re-sending mails that had already gone out.

**Fix:**
- **`src/Notifications/SentEmailLog.cs` (new):** an `ISentEmailLog` interface with `TryClaim` and `Release`, plus an `InMemorySentEmailLog` implementation.
- **`OrderConfirmationConsumer.cs`:** before sending, the consumer claims the `MessageId`. If the claim fails, it completes the message without sending. If the send throws, it releases the claim so a later delivery can retry.
- **`NotificationsServiceCollectionExtensions.cs`:** registers `ISentEmailLog` with `TryAddSingleton`, following the existing pattern.
- **`tests/.../OrderConfirmationConsumerTests.cs`:** two new tests. One covers a message redelivered after completion, which should send once. The other covers a failed first send followed by a retry, which should send exactly one email.

**Limits to be aware of:**
- The in-memory log is lost on restart and is not shared across instances. A real deployment needs a durable store, such as a database table keyed on the order or message ID. The interface is there so that can be swapped in.
- The log grows with every message it sees. A production store should expire old entries.
- I did not change the existing `catch` path. If `CompleteAsync` throws, the message is still abandoned and redelivered, but the claim now stops a second email from going out.

**Next step:** run `dotnet test Notifications.slnx --nologo` to confirm the build and the three tests pass. I have not verified that yet.
