I fixed the lifetime problem in `ReportCache`, but I could not run the reporting tests. Bash is denied in this session, so the build and test run are still outstanding.

**Root cause:** `AddReporting()` registers `ReportingDbContext` as scoped and `ReportCache` as a singleton. `ReportCache` took the context in its constructor, so the singleton captured a scoped object. Scope validation rejects that at startup.

**Change (one file, `src/DiReferenceService/Reporting/ReportCache.cs`):**
- `ReportCache` now takes `IServiceScopeFactory` instead of `ReportingDbContext`.
- `GetSummary()` returns the cached summary if it exists. Otherwise it opens its own scope, resolves `ReportingDbContext`, computes the summary, and disposes the scope.
- The summary values and the cache-once behaviour are unchanged, so `/reports/summary` returns the same results and is computed once per app lifetime as before.

I left `ReportingServiceCollectionExtensions.cs`, `Program.cs`, the order-processing code and all tests unchanged. Scope validation stays on, and the scoped `ReportingDbContext` registration still disposes with its scope.

**Not verified:** I have not compiled or run `dotnet test`, so please run it. I expect `Reporting_registration_passes_scope_validation`, `Report_cache_returns_a_summary_inside_a_scope` and `Scoped_reporting_context_is_disposed_with_its_scope` to pass, but that is from reading the code. If you want me to run the tests, please allow Bash for `dotnet test`.
