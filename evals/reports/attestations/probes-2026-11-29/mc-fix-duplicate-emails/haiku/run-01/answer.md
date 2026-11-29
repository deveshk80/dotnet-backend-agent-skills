Customers were getting duplicate emails because the consumer had no protection against redelivery. I added a guard keyed on `OrderId`, and the build and both tests pass.

**Cause:** `OrderConfirmationConsumer` sends the email and then calls `CompleteAsync`. The queue is at-least-once (see the `IMessageQueue` doc comment), so the same message comes back in two situations:
- The lock expires while the send is still in progress, for example when the mail server is slow.
- `CompleteAsync` fails after the email has already gone out. The catch block then abandons the message, and it is redelivered.

Each redelivery sent the email again, which is why customers got two or three copies.

**Fix:**
- `src/Notifications/SentOrderConfirmations.cs` (new): an `ISentOrderConfirmations` interface with an in-memory implementation.
- `OrderConfirmationConsumer.cs`: before sending, it checks whether the order's confirmation was already sent. If so, it logs and skips the email. After a successful send, it records the order. It then completes the message either way.
- `NotificationsServiceCollectionExtensions.cs`: registers the default implementation.
- `OrderConfirmationConsumerTests.cs`: added a test that sends two messages for the same order and asserts only one email goes out.

**Choices I made:**
- I deduplicate on `OrderId`, not `MessageId`, because the customer-facing rule is one confirmation per order. The queue doc says a sender retry can redeliver the message, and a retry might carry a new message id.
- The record is written after the send succeeds. A crash between the send and the write can still produce one duplicate, but a lost email is worse.

**Limitations you should know about:**
- The store is in-process, so it is lost on restart. A production deployment needs a durable implementation (a database table or similar) behind `ISentOrderConfirmations`. The repo has no persistence layer, so I did not add one.
- Pre-existing, not changed: if `CompleteAsync` throws because the lock was lost, the catch calls `AbandonAsync`, which also throws (`Release` fails on the lost lock). That exception escapes `ExecuteAsync`. The guard prevents the duplicate email, but this path still needs its own fix.

I did not commit anything. The changes are uncommitted in the working tree.
