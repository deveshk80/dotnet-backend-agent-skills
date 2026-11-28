The outbox worker no longer captures a scoped service, and the order-worker tests pass (3/3). Two reporting tests in the full suite still fail, and I didn't confirm they were failing before my change.

**Root cause:** `OrderOutboxWorker` took `IOrderStore` (registered as scoped) in its constructor. `AddHostedService<T>()` makes the worker a singleton, so the container rejected the scoped dependency at startup.

**Fix** (`src/DiReferenceService/Orders/OrderOutboxWorker.cs`, the only file changed):
- The constructor now takes `IServiceScopeFactory` instead of `IOrderStore`.
- Each loop iteration opens a scope with `using (var scope = scopeFactory.CreateScope())`, resolves `IOrderStore` from it, and runs the same `GetPending`/`MarkProcessed` logic.
- The scope is disposed before `Task.Delay(30s, stoppingToken)`, so no scope is held across the wait.
- The `while (!stoppingToken.IsCancellationRequested)` loop, the 30-second delay, and the cancellation token are unchanged, so shutdown behaves as before.
- The worker is still registered with `AddHostedService<OrderOutboxWorker>()`.

I used `CreateScope` rather than `CreateAsyncScope` because the store methods are synchronous.

**Verification:**
- `dotnet test tests/DiReferenceService.Tests --filter "FullyQualifiedName~OrderWorkerRegistrationTests"`: Passed 3, Failed 0. This includes the scope-validation test, which would have hit the startup error.
- `dotnet test tests/DiReferenceService.Tests` (full project): Passed 4, Failed 2. Both failures are in `ReportingRegistrationTests`, with the error `Cannot consume scoped service 'ReportingDbContext' from singleton 'ReportCache'`. That is a reporting-code captive dependency, which I was told not to touch. The stack trace points at `ReportCache`, not the outbox worker.

**Not verified:** I tried to stash my change to confirm those two reporting tests also fail on the original code, but the permission to run that command was denied. I did not try a workaround. Restoring the stash would run the same test suite, so the baseline is still unconfirmed. The evidence points to a pre-existing reporting issue, but that is an inference.

The reporting failure is a real captive dependency that needs its own fix in the reporting code, which is outside this change. If you want, I can look at `ReportCache` next, or you can approve running the baseline check.
