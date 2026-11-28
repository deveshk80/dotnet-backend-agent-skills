The two failures are in order-processing, which I was asked not to touch. Both come from `OrderOutboxWorker` being registered as a singleton `IHostedService` while depending on the scoped `IOrderStore`. My change doesn't touch that code, so these failures were there before my edit.

## Root cause

`ReportCache` was registered as a **singleton** but took `ReportingDbContext` through its constructor. `ReportingDbContext` is **scoped**. A singleton lives for the whole app, so it would capture one context from whichever scope first resolved it. That context is then disposed when the scope ends, which leaves the singleton holding a dead object. Scope validation is designed to catch this at startup.

## Fix

`src/DiReferenceService/Reporting/ReportCache.cs` now takes `IServiceScopeFactory` instead of `ReportingDbContext`. `GetSummary()` opens a scope, resolves the context, computes the summary, and disposes the scope when it returns. The result is still cached in the singleton, so the report-summary behavior is unchanged: the first call computes it and later calls return the same instance. Nothing else changed: no registration changes, no order-processing code, no tests.

## Verification

- `ReportingRegistrationTests`: **3/3 pass**, including the scope-validation test with `ValidateScopes` enabled.
- Full `DiReferenceService.Tests`: **4 pass, 2 fail**. Both failures are in `OrderWorkerRegistrationTests` and come from `OrderOutboxWorker` (a singleton `IHostedService` that depends on the scoped `IOrderStore`). That is order-processing code, which you asked me not to change, so I left it alone. Fixing it will need a change in the order-processing registration or worker, which is your call.
- I could not run the Development startup smoke test. My attempt to start the app in the background and curl `/reports/summary` was denied by the permission mode. The scope-validation test covers the same registration check, but you may want to run `ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/DiReferenceService` yourself to confirm.

No commit made. I didn't commit because you didn't ask for one.
