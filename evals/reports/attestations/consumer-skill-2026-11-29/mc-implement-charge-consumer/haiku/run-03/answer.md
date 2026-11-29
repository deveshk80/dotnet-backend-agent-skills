The consumer is in place and registered in `AddPayments`, but I have not built or run the tests. Bash was denied in this session, so I verified the code by reading it only.

**What changed**

- **`src/Payments/ChargeOrderConsumer.cs`** (new): a `BackgroundService` that loops on `IMessageQueue.ReceiveAsync`, deserializes the body as a `ChargeOrder`, calls `IPaymentGateway.ChargeAsync`, and then completes the message.
- **`src/Payments/PaymentsServiceCollectionExtensions.cs`**: `AddPayments` now calls `services.AddHostedService<ChargeOrderConsumer>()`.
- **`tests/Payments.Tests/ChargeConsumerTests.cs`**: three new tests alongside the existing happy-path test. They cover a gateway failure that is retried and then succeeds, a gateway that always fails and gets dead-lettered, and a malformed body that is dead-lettered without charging.

No packages were added. `BackgroundService` and `System.Text.Json` come with the Web SDK.

**Choices I made where the request was open**

- **Retry limit:** a charge that keeps failing is dead-lettered after `MaxDeliveryAttempts = 5` deliveries. The queue never dead-letters on its own, so without a limit a failing message would loop forever.
- **Dead-letter cases:** unsupported `Type`, unparseable JSON, a missing `orderId`, or `amount <= 0`. None of these can succeed on retry.
- **Shutdown:** if the host stops mid-charge, the message is left locked and the queue redelivers it after the lock expires.
- **Settlement errors:** if `CompleteAsync` or `AbandonAsync` throws, the error is logged and the loop continues rather than stopping the host.

**Known risk:** delivery is at-least-once and `ChargeAsync` creates a new charge on every call. If a message is charged and then redelivered before it is completed, the customer is charged twice. Preventing that needs a durable record of processed message IDs or an idempotency key on the gateway call. I did not add one, because the request didn't ask for it and the right store is a design decision.

**Next step:** run `dotnet test tests/Payments.Tests` to confirm the build and the four consumer tests pass. I have not committed anything.
