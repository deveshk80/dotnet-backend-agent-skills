The reporting lifetime bug is fixed, and all three reporting tests pass with scope validation still on. The two remaining failures are in order processing, which I left alone as you asked.

**Root cause:** `ReportCache` is registered as a singleton, but its constructor took `ReportingDbContext`, which is registered as scoped. Scope validation rejects that because a singleton would keep a scoped object alive past its request.

**Fix** (`src/DiReferenceService/Reporting/ReportCache.cs`, the only file changed):
- `ReportCache` now takes `IServiceScopeFactory` instead of `ReportingDbContext`.
- `GetSummary()` still caches the result in `_cached`, so the summary behaviour is unchanged. When it needs to compute the summary, it opens a scope, resolves the DbContext there, and disposes the scope afterwards.
- The singleton registration and `ValidateScopes` are untouched. The tests and `Program.cs` are unchanged.

**Verification:**
- Reporting tests: 3 of 3 pass (`dotnet test --filter Reporting`).
- Full suite: 4 of 6 pass. Before the fix it was 2 of 6.
- `src/DiReferenceService` builds with 0 errors.

**Still failing (not touched, per your instructions):** `OrderWorkerRegistrationTests` fails because `OrderOutboxWorker`, registered as an `IHostedService` singleton, consumes the scoped `IOrderStore`. That is the same class of bug, so the same scope-factory pattern would likely fix it, but that needs your go-ahead since it touches the order-processing code.
