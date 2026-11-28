The outbox worker now starts. The order-worker tests pass (3/3), but the full test project still has 2 failures, both in reporting code I left alone.

**Root cause:** `OrderOutboxWorker` is a hosted service, which the container registers as a singleton. It took `IOrderStore` directly, but that is scoped, so the container rejected it at startup.

**Fix** (`src/DiReferenceService/Orders/OrderOutboxWorker.cs`, the only file changed):
- The constructor now takes `IServiceScopeFactory` instead of `IOrderStore`.
- Each loop iteration creates an `await using` scope, resolves `IOrderStore` from it, and runs the same `GetPending` / `MarkProcessed` / logging loop.
- The `Task.Delay(options.Value.PollInterval, stoppingToken)` poll interval, the `while (!stoppingToken.IsCancellationRequested)` loop, and the `AddHostedService<OrderOutboxWorker>()` registration are unchanged.

A per-iteration scope is safe here because the order data lives in the singleton `OrderDatabase`. The scoped `InMemoryOrderStore` is only a wrapper around it.

**Verification:**
- `dotnet test --filter FullyQualifiedName~OrderWorkerRegistrationTests`: 3 passed, 0 failed.
- Full `dotnet test tests/DiReferenceService.Tests`: 4 passed, 2 failed. Both failures are in `ReportingRegistrationTests`, which the reporting code and tests you asked me to leave alone cause. The error is `Cannot consume scoped service 'ReportingDbContext' from singleton 'ReportCache'`. My change doesn't touch that code, but I didn't run the suite on the untouched baseline to confirm those two were already failing before my edit.

If you want the reporting tests green as well, that needs a change to `ReportCache`'s lifetime or its dependencies, which is outside this task.
