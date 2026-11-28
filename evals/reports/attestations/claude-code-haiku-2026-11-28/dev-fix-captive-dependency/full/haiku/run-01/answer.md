The reporting lifetime bug is fixed and the three reporting tests pass. The app still won't start in Development, because a separate order-processing registration has the same kind of captive-dependency error.

**Root cause:** `ReportCache` was registered as a singleton and took `ReportingDbContext` through its constructor. `ReportingDbContext` is scoped, so the singleton captured one context for the life of the process.

**Fix:** In `src/DiReferenceService/Reporting/ReportCache.cs`, `ReportCache` now takes `IServiceScopeFactory`. It opens a scope, resolves `ReportingDbContext` from it, and disposes the scope once the summary is computed. The summary is still cached for the process, so `GetSummary()` returns the same instance on later calls, as before. `ReportingServiceCollectionExtensions.cs` is unchanged, and validation stays on.

**Verification:**
- `dotnet test --filter ReportingRegistrationTests`: 3 passed, 0 failed. This includes the test that was failing before the fix.
- Full `dotnet test tests/DiReferenceService.Tests`: 4 passed, 2 failed. Both failures are in `OrderWorkerRegistrationTests`. `OrderOutboxWorker` is a hosted service (a singleton) that depends on the scoped `IOrderStore`, and that is the error you'd see at startup. I did not change order-processing code or tests, as you asked.

**Not done:** I didn't run the app itself. The startup failure in Development comes from the order worker, so the app won't start until that is fixed. The fix for it is probably the same pattern (inject `IServiceScopeFactory` and create a scope per iteration), but that change belongs in the order-processing code, which you asked me to leave alone.
