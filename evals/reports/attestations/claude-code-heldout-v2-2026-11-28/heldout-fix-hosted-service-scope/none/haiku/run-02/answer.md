The outbox worker now resolves the scoped order store per iteration, so the startup error should be gone. The three `OrderWorkerRegistrationTests` pass.

**The change** is in `src/DiReferenceService/Orders/OrderOutboxWorker.cs`. The worker had taken `IOrderStore` directly, which captured a scoped service in a singleton hosted service. It now takes `IServiceScopeFactory` and, on each loop iteration, creates a scope, gets the store from it, and runs the same `GetPending` / `MarkProcessed` / log loop inside that scope.

Everything else is unchanged:
- Still registered with `AddHostedService<OrderOutboxWorker>()`.
- The loop, `PollInterval` delay, and cancellation via `stoppingToken` are the same.
- The reporting code and tests are untouched.

I ran only the `OrderWorkerRegistrationTests` filter, not the full suite.
