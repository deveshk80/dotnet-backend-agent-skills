The order worker's startup error is fixed, and the three order-worker tests pass. The full solution still has two failing reporting tests, which I didn't change.

**The fix** is in `src/DiReferenceService/Orders/OrderOutboxWorker.cs`:
- The worker now takes `IServiceScopeFactory` instead of `IOrderStore`. It is still registered with `AddHostedService` and is still a singleton.
- Each loop iteration creates an async scope, resolves `IOrderStore` from it, and disposes the scope before waiting. The processing body, the 30-second delay, and the `stoppingToken` handling are unchanged, so shutdown behaves as before.

I read "scoped stores for the whole run" as "scoped stores usable in every iteration of the run." I did not use one scope for the entire process lifetime. A long-lived scope would keep one store, and for a real `DbContext` one change tracker, alive for the whole process. That is the pattern the repo's `dotnet-di-lifetimes` skill warns against.

**Verification**
- `dotnet test --filter OrderWorkerRegistrationTests`: 3 passed, 0 failed.
- Full solution: 4 passed, 2 failed. Both failures are in `ReportingRegistrationTests`. The error is `Cannot consume scoped service 'ReportingDbContext' from singleton 'ReportCache'`. That is in the reporting code, which I didn't touch.
- I tried to stash my change and re-run the suite to confirm the two reporting failures also happen on the original code. The permission system denied that command, so I haven't confirmed this. The failing stack trace points at `ReportCache` and `ReportingDbContext`, not the order worker, so I expect they predate my change.
