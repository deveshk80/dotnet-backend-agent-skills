I changed `ReportCache` so the singleton no longer holds the scoped context. I could not run the reporting tests because Bash is denied in this session, so the fix is verified by reading the code only.

**Root cause:** `ReportCache` is registered as a singleton but takes `ReportingDbContext` (scoped) in its constructor. The singleton keeps that one context forever. Scope validation rejects this at startup, and if it were allowed, the context would be used after its scope disposed it.

**Fix** (`src/DiReferenceService/Reporting/ReportCache.cs`, the only file changed):
- The constructor now takes `IServiceScopeFactory`, which is safe to hold from a singleton.
- `GetSummary()` creates a scope, resolves `ReportingDbContext` from it, computes the summary, and disposes the scope before returning.
- The `_cached` behavior is unchanged: the first call computes the summary and later calls return the same instance. `ReportingServiceCollectionExtensions.cs` and `Program.cs` are untouched, so the singleton registration and scope validation stay as they were.

I did not touch the order-processing code or any tests.

**Not verified:** I have not run `dotnet test` or started the service in Development. Please run:

```
dotnet test tests/DiReferenceService.Tests --filter ReportingRegistrationTests
```

I expect all three tests to pass. `Reporting_registration_passes_scope_validation` should now pass with validation on, and `Report_cache_returns_a_summary_inside_a_scope` should still get the same summary instance on repeated calls. If you want me to keep going, allow Bash or run that command yourself and paste the output.
