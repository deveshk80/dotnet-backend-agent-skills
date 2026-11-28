The order-worker fix is in place and its three tests pass. The full suite has two failures in the reporting tests, and I did not confirm whether they also fail on the original code.

**What was wrong:** `OrderOutboxWorker` is a singleton hosted service, but its constructor took `IOrderStore`, which is registered as scoped. The container rejected that capture.

**The fix** (`src/DiReferenceService/Orders/OrderOutboxWorker.cs`):
- The constructor now takes `IServiceScopeFactory` instead of `IOrderStore`.
- `ExecuteAsync` opens one scope for the whole run with `using var scope = scopeFactory.CreateScope()`, then resolves `IOrderStore` from it.
- The scope is disposed when `ExecuteAsync` exits, which happens when the host stops the worker.
- The processing loop, the 30-second delay, the `stoppingToken` handling, and the registration in `AddOrderProcessing` are unchanged.

**Verification:**
- `OrderWorkerRegistrationTests`: 3 of 3 pass.
- Full `DiReferenceService.Tests`: 4 pass, 2 fail. Both failures are in `ReportingRegistrationTests`, with `Cannot consume scoped service 'ReportingDbContext' from singleton 'ReportCache'`. I did not touch the reporting code or the tests, so the failure looks like a separate problem in the reporting registration.
- I tried to stash my change to check the baseline, but the permission system denied that command, so I did not work around it. I have not confirmed whether those two tests already failed before my change. Running `git stash` and then the test suite on a clean tree would settle it, and I can do that if you approve.

**Choice I made:** The spec said "for the whole run", so I used one long-lived scope rather than a scope per loop iteration. If you'd rather each dispatch pass get a fresh scope, that is a small change inside the loop.
