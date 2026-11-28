The outbox worker now resolves `IOrderStore` from a scope on each poll, so the startup error should be gone. The three `OrderWorkerRegistrationTests` pass.

The change is in `src/DiReferenceService/Orders/OrderOutboxWorker.cs`:
- The worker takes `IServiceScopeFactory` instead of `IOrderStore`.
- Each loop iteration creates a scope, gets the store from it, and processes pending orders inside that scope.
- The poll interval (`Task.Delay(options.Value.PollInterval, stoppingToken)`) and the `while (!stoppingToken.IsCancellationRequested)` loop are unchanged, so shutdown still works the same way.

The registration in `OrderProcessingServiceCollectionExtensions.cs` still calls `AddHostedService<OrderOutboxWorker>()`. I didn't touch the reporting code or the tests, and I didn't commit anything.

I ran only the order-worker tests, not the full suite.
