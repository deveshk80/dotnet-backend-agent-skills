The worker now resolves `IOrderStore` from a scope it creates for each dispatch pass, so the singleton no longer captures a scoped service. The three order-worker tests pass.

The change is in `src/DiReferenceService/Orders/OrderOutboxWorker.cs`:

- **Constructor:** takes `IServiceScopeFactory` instead of `IOrderStore`. It is still a `BackgroundService` registered with `AddHostedService`, so it stays a singleton hosted service.
- **Dispatch pass:** moved into a private `DispatchPendingOrders()` method. It opens a scope with `using var`, resolves `IOrderStore`, and disposes the scope when the pass ends. Each pass therefore gets its own store and nothing scoped outlives the pass.
- **Loop, poll interval, and shutdown:** unchanged. The loop still checks `stoppingToken`, the delay still comes from `options.Value.PollInterval`, and `Task.Delay` still takes the token, so cancellation behaves as before.

I did not touch the registration extension, the reporting code, or the tests.

Verification: `dotnet test tests/DiReferenceService.Tests --filter OrderWorkerRegistrationTests` reports 3 passed, 0 failed. I did not run the full test suite.
