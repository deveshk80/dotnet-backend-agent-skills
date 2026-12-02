I fixed the duplicate emails in the code, but I haven't built it or run any tests. The shell was denied in this session, so `dotnet test` never ran. Please run it before merging.

**Cause:** the queue delivers at least once, and `OrderConfirmationConsumer` never checked whether an order had already been emailed. Several things could trigger a resend:
- Redelivery of a completed message.
- A lock expiring mid-send.
- The sender retrying the same order under a new message id.

There were also two other problems:
- If `AbandonAsync` threw (for example, a lost lock), the exception escaped the loop and stopped the consumer.
- A malformed message was abandoned and retried forever.

**Fix:**
- **Dedupe key:** `OrderConfirmationConsumer.cs` now dedupes on the order id. I chose that over the message id because a retrying sender can use a new message id for the same order.
- **Order of steps:** it sends the email, records the order as processed, then completes the message. A failed send is retried. If completion fails after the send, the redelivered message sees the recorded order and skips the email.
- **Dead-lettering:** malformed or invalid messages are dead-lettered straight away. A message that keeps failing is dead-lettered after 5 deliveries, since this queue never does that itself.
- **Loop safety:** settlement errors are logged and swallowed, and the loop only exits on cancellation. On shutdown the in-flight message is left unsettled so it is redelivered.
- **New files and wiring:** `ProcessedOrderStore.cs` adds an `IProcessedOrderStore` interface and an in-memory implementation, which `AddNotifications()` now registers.
- **Tests:** I added two tests. One checks that the same order sent under two message ids produces one email. The other checks that a malformed message is dead-lettered and the next message is still processed.

**Limitation:** the in-memory store is lost on restart and isn't shared between instances, so duplicates can still happen across restarts or multiple instances. Production needs a durable store, such as a table with a unique key on order id. The `IProcessedOrderStore` interface is where that would plug in.

I haven't committed anything.
