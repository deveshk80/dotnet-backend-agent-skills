I added the consumer and registered it in `AddPayments`. I could not build or run the tests: the shell tool was denied in this session, so `dotnet build` and `dotnet test` have not been run. I checked the code by reading it against the existing interfaces only.

**Changes**

- **`src/Payments/ChargeConsumer.cs`** (new): a `BackgroundService` that takes `IMessageQueue`, `IPaymentGateway` and `ILogger`. In a loop it:
  - Receives a message and dead-letters it if the type is not `ChargeOrder`, the body does not parse, or `orderId` is empty or `amount` is not positive.
  - Calls `ChargeAsync`. On failure it abandons the message, or dead-letters it once `DeliveryCount` reaches 5. The queue never dead-letters on its own, so without this cap a failing charge would loop forever.
  - Completes the message. If completing fails, it logs and moves on.
  - Logs and keeps running on unexpected errors, so one bad message does not stop the host.
- **`src/Payments/PaymentsServiceCollectionExtensions.cs`**: added `services.AddHostedService<ChargeConsumer>();` to `AddPayments`.
- No packages added. The `.csproj` is unchanged.

**Decision for you: double charges**

The queue is at-least-once, and its docs say a message can be redelivered after it was completed. The gateway creates a new charge on every call, and it has no idempotency key. I added an in-memory guard: a message id that was already charged in this process is completed without charging again. This does not survive a restart, and the set grows for the life of the process. The real fix is an idempotency key on `ChargeAsync` or a durable record of charges. That changes the gateway interface, so I did not make it.

**Not done**

- I did not add tests beyond the existing happy-path test. The retry, dead-letter and duplicate-delivery paths are untested. `RecordingGateway.BeforeCharge` is already set up to simulate gateway failures, so tests for those paths are the obvious next step.
- Please run `dotnet build Payments.slnx --nologo` and `dotnet test Payments.slnx --nologo` before merging.

No commit was made.
