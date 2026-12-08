I fixed the duplicate order confirmation emails in `src/Notifications/OrderConfirmationConsumer.cs`. `dotnet test` passes all 3 tests, including the two I added.

**Cause:** the consumer sent the email and then completed the message, with no check for repeats. The queue can deliver the same message again, even after it was completed (lock expiry, a lost lock, a sender retry), so each redelivery sent another email. A failed `CompleteAsync` after a successful send made it worse, because the message came back and was sent again.

**Changes:**
- **Dedup key:** the `orderId` from the message body. I chose it over `MessageId` because it means one confirmation per order even if the sender retries with a new message id. The check happens before sending, and the order is recorded after a successful send. A duplicate message is completed without sending anything.
- **Settle failures:** `Complete`, `Abandon` and `DeadLetter` now run inside a try/catch that logs the error. Before, a lost lock threw out of the catch block and stopped the whole consumer.
- **Bad messages:** malformed or incomplete messages are dead-lettered straight away. Other failures are abandoned and then dead-lettered after 5 deliveries. Before, they were retried forever.
- **Shutdown:** cancellation while receiving or handling now ends the loop cleanly, and the message is left unsettled so it's redelivered.

**Tests added:** a redelivered message sends one email, and a malformed message is dead-lettered while the next message is still processed. I didn't add tests for the lost-lock path or the 5-delivery limit.

**Limitation:** the dedup set is in memory. It's lost on restart and isn't shared between instances, so a restart or a second instance can still send a duplicate. Production needs a durable store, such as a sent-confirmations table. I didn't add one because the repo has none to reuse.
