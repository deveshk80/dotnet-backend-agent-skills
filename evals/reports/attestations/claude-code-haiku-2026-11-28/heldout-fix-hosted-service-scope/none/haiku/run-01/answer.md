The outbox worker no longer captures a scoped store, and the three `OrderWorkerRegistrationTests` pass.

**The change** is in `src/DiReferenceService/Orders/OrderOutboxWorker.cs`. The worker now takes `IServiceScopeFactory` instead of `IOrderStore`. `ExecuteAsync` opens one scope for the whole run and resolves `IOrderStore` from it. The processing loop, the 30-second delay, the logging and the cancellation handling are unchanged. It is still registered with `AddHostedService` in `OrderProcessingServiceCollectionExtensions.cs`, which I did not modify.

I read "scoped stores for the whole run" as one scope for the worker's entire lifetime, as you wrote it. The `IOrderStore` XML doc says a scope covers one background iteration. If you want a fresh store per iteration, the scope can move inside the `while` loop.

**Test results:**
- `OrderWorkerRegistrationTests`: 3 of 3 pass.
- Full project: 4 passed, 2 failed. Both failures are in `ReportingRegistrationTests`, which I did not touch. They fail with `Cannot consume scoped service 'ReportingDbContext' from singleton 'ReportCache'`, which is a reporting-code problem, not an order-worker one.
- I could not confirm the reporting failures predate my change. I tried to stash my edit and run them on the untouched baseline, but that command was denied. Only the diff to `OrderOutboxWorker.cs` changed, so the reporting code is unaffected by my work, but the baseline is unverified.

Nothing is committed.
