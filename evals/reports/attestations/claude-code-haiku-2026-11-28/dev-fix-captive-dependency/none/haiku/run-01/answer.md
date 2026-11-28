The lifetime bug is fixed in `src/DiReferenceService/Reporting/ReportCache.cs`, but I have not run the reporting tests. The shell was denied, and `dotnet test` needs it.

**Root cause:** `AddReporting()` registers `ReportingDbContext` as scoped and `ReportCache` as a singleton. `ReportCache` took the DbContext in its constructor, so a singleton held a scoped object for the life of the app. Scope validation rejects that at startup.

**Change:** `ReportCache` now takes `IServiceScopeFactory` instead of `ReportingDbContext`. `GetSummary()` returns the cached summary if there is one. Otherwise it opens a scope, resolves `ReportingDbContext`, computes the same four values as before, and caches the result.

**Choices I made:**
- I kept `ReportCache` as a singleton. Making it scoped would have been a one-word change, but the summary would then be recomputed on every request and the cross-request cache would be lost. That changes the report-summary behavior you asked me to preserve.
- The `ReportingServiceCollectionExtensions.cs`, `Program.cs`, the order-processing code, and the tests are untouched. Scope validation is still on.
- I did not add a `Dispose` or any other change to the DbContext.

**Not verified:**
- I have not built or run anything. Please run `dotnet test` on `tests/DiReferenceService.Tests`. `Reporting_registration_passes_scope_validation` should now pass because the validator no longer sees a scoped dependency under a singleton. `Report_cache_returns_a_summary_inside_a_scope` should still get 3 orders, 2 pending, 245.75 total, and the same cached instance. `Scoped_reporting_context_is_disposed_with_its_scope` is unaffected.
- The `ReportCache` constructor signature changed. Any other code that constructs `ReportCache` directly, rather than through DI, would need updating. My search found no such code.
