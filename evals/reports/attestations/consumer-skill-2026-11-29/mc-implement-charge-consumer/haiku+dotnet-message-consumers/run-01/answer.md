The consumer is in place and registered in `AddPayments`. All 6 tests pass, including the existing one and three new ones.

**What changed**
- `src/Payments/ChargeConsumer.cs` (new): a `BackgroundService` that reads `ChargeOrder` messages from `IMessageQueue` and charges each order through `IPaymentGateway`.
- `src/Payments/PaymentsServiceCollectionExtensions.cs`: `AddPayments` now calls `AddHostedService<ChargeConsumer>()`.
- `tests/Payments.Tests/ChargeConsumerTests.cs`: three new tests for redelivery, malformed bodies, and gateway failure.
- No packages added; the `.csproj` files are untouched.

**Choices I made**
- **Dedup key is the order id.** The gateway has no idempotency key, so the consumer skips any order it has already charged and completes the duplicate message. The set is in memory, so it is lost on restart and not shared between instances. Production needs a durable store written alongside the charge record.
- **Settlement order is charge → record → complete.** If completing fails, the redelivery hits the dedup check and is completed without charging again.
- **Failed charges are dead-lettered, not retried.** A thrown exception doesn't tell us whether the charge happened, and a retry could charge the customer twice. Someone has to review these. If you'd rather retry transient failures, that needs an idempotency key on the gateway first.
- **Malformed messages and unknown types are dead-lettered** with a reason.
- **Unexpected errors** are abandoned until the delivery count reaches 5, then dead-lettered.
- **Settlement errors are logged, not thrown,** so one lost lock doesn't stop the loop.

**Known gap**
If the process is cancelled while a charge is in flight, the message is left unsettled and redelivered. With no idempotency key, that charge could run twice. This is the same root cause as above, and it needs the gateway change to fully close.

I haven't committed anything.
