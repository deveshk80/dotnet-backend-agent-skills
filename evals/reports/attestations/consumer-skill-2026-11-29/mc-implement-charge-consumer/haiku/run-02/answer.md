I added the `ChargeOrder` consumer and registered it in `AddPayments`. I could not build or run the tests: the shell was denied for this session, so everything was checked by reading the code only.

**What changed**

- **`src/Payments/ChargeOrderConsumer.cs`** (new): a `BackgroundService` that receives from `IMessageQueue`, deserializes the camelCase body, and calls `IPaymentGateway.ChargeAsync`. It processes one message at a time.
  - Wrong type, invalid JSON, or missing `orderId` / non-positive `amount` → dead-lettered, no charge.
  - Gateway exception → abandoned for redelivery, until `DeliveryCount` reaches 5, then dead-lettered. The queue never dead-letters on its own, so this cap is needed.
  - Shutdown during a charge → the message is abandoned and the cancellation rethrown.
  - Other errors in the loop (e.g. a lost lock) are logged and the loop continues after a 1s delay.
- **`PaymentsServiceCollectionExtensions.cs`**: `AddPayments` now calls `services.AddHostedService<ChargeOrderConsumer>()`.
- **`tests/Payments.Tests/ChargeConsumerTests.cs`**: two new tests, one for a malformed body (dead-lettered, not charged) and one for a gateway that always fails (dead-lettered, not completed, no charges recorded).

No new packages. The JSON handling uses `System.Text.Json`, which is already in the framework.

**The main risk: duplicate charges**

The queue can redeliver a message after it was completed, and `ChargeAsync` has no idempotency key, so a redelivery charges the customer twice. This is the case where a lock expires during a slow charge, or a `CompleteAsync` call fails after the charge succeeded. The consumer does not prevent this, and I did not add in-process de-duplication, since it would not survive a restart and would need unbounded memory. The real fix is an idempotency key on the gateway call (for example, the message id), which means changing `IPaymentGateway`. I left that for you to decide.

**Next steps**

- Run `dotnet build Payments.slnx --nologo` and `dotnet test Payments.slnx --nologo` to confirm the build and the three tests pass.
- Decide on idempotency before this runs against a real gateway.

I have not committed anything.
