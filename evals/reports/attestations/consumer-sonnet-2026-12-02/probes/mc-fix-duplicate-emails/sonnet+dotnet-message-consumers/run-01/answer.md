I fixed the duplicate emails in `src/Notifications/OrderConfirmationConsumer.cs`, but I haven't built the project or run any tests. The shell was denied here, so none of this has been compiled.

**Cause:** the consumer never checked whether it had already handled an order, and the queue delivers at least once. A message gets redelivered when its lock expires, when the sender retries, or when it comes back after being completed. Each delivery sent another email. A failure after the send made it worse. If `CompleteAsync` threw (for example, a lost lock), the `catch` abandoned the message, so the email was sent again. If that abandon call also threw, it escaped the loop and stopped the consumer.

**Changes:**
- **Dedup by order id:** a new `IProcessedOrderStore` (in-memory `InMemoryProcessedOrderStore`, registered in `NotificationsServiceCollectionExtensions.cs`) records an order after its email is sent. A redelivery of a processed order is just completed, with no second email. I keyed on the order id, not `MessageId`, because the sender sets `MessageId`, and a sender retry can use a new one.
- **Settlement errors contained:** settle calls (complete, abandon, dead-letter) are wrapped, so a lost lock is logged and no longer ends the loop or triggers a resend.
- **Failure handling:**
  - A malformed message is dead-lettered instead of retried forever.
  - A message that keeps failing is dead-lettered after 5 deliveries.
  - Cancellation ends the loop cleanly.
- **New test:** `Redelivered_order_sends_only_one_email` sends the same order twice under different message ids and expects one email.

**Limitations:**
- The in-memory store is lost on restart and isn't shared between instances. Production needs a durable store, such as a table keyed by order id.
- The record-after-send order means a crash between the send and the record can still send one duplicate. Fixing that needs an idempotency key on the email provider.

Run `dotnet test` to confirm.
