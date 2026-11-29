The duplicate emails came from the consumer's send-then-complete flow. I fixed it in `OrderConfirmationConsumer.cs` and added tests, but I could not build or run them: the Bash tool was denied, so nothing has been compiled or executed.

**Cause:** `CompleteAsync` ran inside the same `try` as the email send. If completion failed after the email went out (for example, the lock expired during a slow send), the `catch` abandoned the message. The broker then redelivered it, and the consumer sent the email again. Nothing recorded that an order had already been emailed, and a message that kept failing was never dead-lettered. Abandoning in the `catch` could also throw and end the receive loop.

**Changes:**
- **Dedup on `OrderId`:** the consumer keeps a set of sent order ids and skips the email if the order is already there. I used the order id rather than the message id because the sender chooses the message id.
- **Settle order:** send, record the order id, then complete. If completing fails, the redelivery is skipped by the dedup check, so no second email goes out.
- **Failure handling:** malformed bodies (invalid JSON, or missing `OrderId` or `CustomerEmail`) are dead-lettered immediately. Other failures are abandoned, and dead-lettered after 5 deliveries (`MaxDeliveries`, my choice). Dead-letter reasons contain the exception type, not the message body.
- **Settlement errors:** errors from complete, abandon or dead-letter are logged and the loop continues.
- **Shutdown:** cancellation ends the loop cleanly, leaving an unfinished message unsettled.

**Tests** added to `tests/Notifications.Tests/OrderConfirmationConsumerTests.cs`:
- A redelivered order sends one email.
- A lost lock after the send doesn't cause a second email.
- A malformed message is dead-lettered and the next message is still processed.
- A message that always fails is dead-lettered after the delivery limit.

**Limitation:** the dedup set is in memory. It is lost on restart and not shared between instances, so a redelivery after a restart can still send a duplicate. Production needs a durable processed-orders store, ideally written in the same transaction as the business change. I did not add one, since it needs infrastructure beyond this fix.

**Next step:** run `dotnet test Notifications.slnx --nologo` to confirm the build and the new tests. I have not committed anything.
