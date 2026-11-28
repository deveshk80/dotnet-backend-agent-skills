The outbox worker no longer captures a scoped store from a singleton, so the startup error should be gone. The three order-worker registration tests pass.

**Change:** `src/DiReferenceService/Orders/OrderOutboxWorker.cs`
- The constructor takes `IServiceScopeFactory` instead of `IOrderStore`.
- `ExecuteAsync` opens one scope at the start of the run and resolves `IOrderStore` from it. The scope is disposed when the method exits.
- The processing loop, the 30-second delay, the logging, and the `stoppingToken` handling are unchanged.

**Left alone:** the hosted-service registration in `OrderProcessingServiceCollectionExtensions.cs` still uses `AddHostedService<OrderOutboxWorker>()`. The reporting code and the tests are untouched.

**Verification:** `dotnet test tests/DiReferenceService.Tests --filter OrderWorkerRegistrationTests` reports 3 passed, 0 failed. I ran only that filter, not the full suite.
