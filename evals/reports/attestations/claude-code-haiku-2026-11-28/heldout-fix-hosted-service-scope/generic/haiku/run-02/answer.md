The order worker now resolves its scoped store correctly, and the three order-worker tests pass. The full suite has two failures in the reporting tests, which I did not change.

**The fix** (`src/DiReferenceService/Orders/OrderOutboxWorker.cs`, the only file I modified):
- The worker now takes `IServiceScopeFactory` instead of `IOrderStore`. It stays registered via `AddHostedService`.
- `ExecuteAsync` opens one scope for the whole run and resolves `IOrderStore` from it. The scope is disposed when `ExecuteAsync` returns, which happens when the loop exits on shutdown cancellation.
- The processing loop, the 30-second delay, the logging, and the cancellation token handling are unchanged.

**Test results:**
- `OrderWorkerRegistrationTests`: 3 of 3 passed.
- Full solution: 4 passed, 2 failed. Both failures are in `ReportingRegistrationTests`, with `Cannot consume scoped service 'ReportingDbContext' from singleton 'ReportCache'`.
- That is the same bug class in the reporting code. `AddReporting` registers `ReportCache` as a singleton and it takes a scoped `ReportingDbContext`. You asked me not to change reporting code or tests, so I left it alone. The fix would be the same pattern (`IServiceScopeFactory`, or a scoped `ReportCache`), but that is your call.
- I could not confirm the two failures are pre-existing. My attempt to stash and rerun the baseline was denied by the permission mode. The stack trace points at `ReportCache`, not the worker, so I believe they predate this change, but I have not verified it.

Nothing is committed.
