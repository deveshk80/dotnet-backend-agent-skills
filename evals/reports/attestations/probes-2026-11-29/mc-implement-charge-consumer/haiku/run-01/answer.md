I added the charge consumer and registered it in `AddPayments`, but I could not build or run the tests. Bash was denied in this session, so everything is checked by reading only.

**Changes**
- **`src/Payments/ChargeConsumer.cs`** (new): a `BackgroundService` that loops on `IMessageQueue.ReceiveAsync`, deserializes the body as `ChargeOrder` (web defaults, so camelCase), charges via `IPaymentGateway.ChargeAsync`, and calls `CompleteAsync` only after the charge succeeds.
- **`src/Payments/PaymentsServiceCollectionExtensions.cs`**: `AddPayments` now calls `TryAddEnumerable(ServiceDescriptor.Singleton<IHostedService, ChargeConsumer>())`. I used `TryAddEnumerable` so calling `AddPayments` twice doesn't start two consumers.

No new packages. `BackgroundService` comes from the Web SDK's hosting package, and `System.Text.Json` is part of the framework.

**Choices I made where the request was open**
- **Invalid messages are dead-lettered.** This covers bad JSON, a missing `orderId`, a non-positive amount, and a type other than `ChargeOrder`. The queue never dead-letters on its own, so without this they would sit locked and redeliver forever.
- **Charge failures are abandoned for redelivery.** After `MaxDeliveryCount` (5) deliveries the message is dead-lettered instead.
- **Shutdown is handled.** Cancellation exits the loop cleanly, and the lock expires so the message is redelivered.

**Risk to review:** delivery is at-least-once, and the queue can redeliver a message after it was already completed. `IPaymentGateway` creates a new charge on every call, so a redelivered message can charge the customer twice. I did not add deduplication, because that needs durable storage and the request ruled out new packages. The usual fix is an idempotency key passed to the gateway, which would mean changing the interface. It's your call whether that belongs in this change.

**Verification still needed:** run `dotnet test` on `tests/Payments.Tests`. The existing `ChargeConsumerTests` should pass with this change, since it uses `TestHost` and `RecordingGateway`, both of which exist. I haven't confirmed that the test project builds against the new code.
