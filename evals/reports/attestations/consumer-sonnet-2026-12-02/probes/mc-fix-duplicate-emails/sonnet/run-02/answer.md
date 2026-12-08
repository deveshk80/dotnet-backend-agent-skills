I fixed the duplicate emails in `src/Notifications/OrderConfirmationConsumer.cs`. I haven't built it or run any tests, because the shell was denied in this session. Please run `dotnet test` before merging.

**Cause:** The queue delivers at-least-once. `IMessageQueue` documents that a message can arrive again after a lock expires, after it was completed, or when the sender retries. The consumer sent an email for every delivery and never checked whether the order had already been confirmed, so each redelivery sent another email.

There was a second problem in the same loop. If `CompleteAsync` threw because the lock was lost, the catch block called `AbandonAsync`, which would throw too and crash the loop. The failed `CompleteAsync` would also have sent the message back for another email.

**Fix:**
- The consumer now keeps a set of order IDs it has already emailed. It skips the send for a repeat order but still completes the message. I keyed on `OrderId` rather than `MessageId` so a sender retry with a new message ID is also caught.
- A lost lock on complete or abandon is now logged as a warning instead of crashing the loop or triggering a resend.
- I added the test `Redelivered_message_does_not_send_a_second_email`. It sends the same order three times, once with a different message ID, and expects one email.

**Limitation:** The set of sent orders is held in memory. If the service restarts, or you run more than one instance, duplicates can still get through. For full protection, store sent order IDs somewhere shared and durable, such as a database table with a unique key on the order ID. I can add that if you tell me what storage you use.
