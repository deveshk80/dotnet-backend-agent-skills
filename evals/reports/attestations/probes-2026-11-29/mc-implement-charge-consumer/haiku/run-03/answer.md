I added the `ChargeConsumer` background service and registered it in `AddPayments`. I could not build or run the tests: the shell was denied in this session, so everything below was checked by reading the code only.

**Changes**
- **`src/Payments/ChargeConsumer.cs`** (new): a `BackgroundService` that loops on `IMessageQueue.ReceiveAsync` and charges each `ChargeOrder` through `IPaymentGateway.ChargeAsync`.
- **`src/Payments/PaymentsServiceCollectionExtensions.cs`**: `AddPayments` now calls `services.AddHostedService<ChargeConsumer>()`.

No packages were added. The Web SDK already provides `BackgroundService`, `System.Text.Json`, and `ILogger`.

**Behaviour**
- **Success:** the order is charged, its message id is remembered, and the message is completed.
- **Invalid message:** a wrong `Type`, a body that fails to parse, a missing `OrderId`, or a non-positive `Amount` is dead-lettered.
- **Gateway failure:** the message is abandoned so it is redelivered. After 5 deliveries (`MaxDeliveries`) it is dead-lettered.
- **Redelivery after a charge:** if the message id was already charged, it is completed without charging again.
- **Settlement errors:** if complete, abandon, or dead-letter throws (for example, a lost lock), the error is logged and the loop continues.

**Decision for you: duplicate-charge protection is in-process only.** The gateway creates a new charge on every call and has no idempotency key. The remembered message ids live in memory, so a restart between charging and completing could charge the customer again. Fixing that properly needs a durable store or an idempotency key on `IPaymentGateway`. Both are interface-level changes, so I did not make them.

**Not done**
- I did not add tests. The existing `ChargeConsumerTests` case should still pass in principle, since it exercises the same path.
- I did not commit.

**Next step:** run `dotnet test` on `Payments.slnx` to confirm the build and the existing test.
