I fixed the duplicate emails in `src/Notifications/OrderConfirmationConsumer.cs`, but I haven't built it or run the tests. Bash was denied in this session, so none of it has been compiled.

**Cause:** The queue delivers at-least-once. A message can arrive again if its lock expires, if it is redelivered after completion, or if the sender retries. The consumer sent an email for every delivery with no check, so one order could produce two or three emails. It also had a second problem. If `CompleteAsync` failed after the email had gone out, for example because the lock was lost, the code abandoned the message. That caused another delivery and another email. If `AbandonAsync` then threw as well, the exception escaped the loop and could stop the consumer.

**Fix:**
- The consumer now keeps a set of order IDs it has already confirmed and skips any repeat. It keys on the order ID rather than the message ID, so a sender retry that uses a new message ID is also caught. A skipped message is still completed so it leaves the queue.
- If the email was sent but completing the message fails, the code no longer abandons it.
- A failure while abandoning is now logged and no longer crashes the loop.

I also added a test, `Redelivered_or_resent_order_sends_only_one_email`, in `OrderConfirmationConsumerTests.cs`. It sends the same order again with the same message ID and with a new one, and checks that only one email goes out.

**Limitation:** The set of confirmed orders is held in memory. A restart, or running more than one instance, resets it, so duplicates are still possible in those cases. Closing that gap needs a shared store, such as a database table keyed on order ID, ideally claimed before sending. I can add that if you tell me which store you use.

Please run `dotnet test` to confirm it builds and passes.
