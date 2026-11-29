The Payments service now has a background consumer that reads `ChargeOrder` messages from `IMessageQueue` and charges each order through `IPaymentGateway`. It is registered in `AddPayments`. All 6 tests pass, and I added no packages. I haven't committed anything.

**Changes**
- `src/Payments/ChargeOrderConsumer.cs` (new): a `BackgroundService` that receives, charges, and settles each message.
- `src/Payments/PaymentsServiceCollectionExtensions.cs`: adds `services.AddHostedService<ChargeOrderConsumer>()`.
- `tests/Payments.Tests/ChargeConsumerTests.cs`: three new tests alongside the existing one, covering redelivery, gateway failure, and malformed input.

**How it behaves**
- **Dedup:** the order id is recorded after a successful charge. A redelivered order is completed without charging again. Settlement order is charge, then record, then complete.
- **Malformed messages** (bad JSON, wrong type, missing order id, non-positive amount) are dead-lettered. The reason omits the body, since it can contain personal data.
- **Gateway exceptions** are dead-lettered, not retried. A failed gateway call may still have charged the customer, and `IPaymentGateway` has no idempotency key.
- **Settlement errors** are logged and the loop keeps running. The broker redelivers the message.
- **Shutdown:** cancellation leaves the in-flight message unsettled so it is redelivered.

**Limits to decide on**
- The dedup set is in memory. A restart followed by a redelivery can charge the same order twice. Production needs a durable processed-orders store written with the charge, or a gateway idempotency key.
- Dedup is keyed on the order id, so a second legitimate charge for the same order is suppressed. Only a new order id gets a new charge.
- The consumer dead-letters any message whose type isn't `ChargeOrder`, which assumes this queue carries only payment messages.

I ran `dotnet test` on the Payments test project. I didn't run the host itself or check for compiler warnings beyond the test build output.
