I fixed the lifetime bug in `ReportCache`, but I could not build or run the reporting tests. The shell tool was denied in this session, so the change is verified only by reading the code.

**Root cause:** `ReportCache` is registered as a singleton (`ReportingServiceCollectionExtensions.cs:11`) but took a `ReportingDbContext` in its constructor. That context is scoped, so the singleton captured one scope's context for the life of the app. Scope validation rejects that.

**Fix** (`src/DiReferenceService/Reporting/ReportCache.cs`):
- The constructor now takes `IServiceScopeFactory` instead of `ReportingDbContext`.
- `GetSummary()` still caches in `_cached` exactly as before.
- When it needs to compute the summary, it opens a short-lived scope, resolves `ReportingDbContext`, runs the same three queries, and disposes the scope.

I kept the cache as a singleton rather than making it scoped. Making it scoped would have changed the behavior: the summary would be recomputed on every request instead of once.

Nothing else changed. `Program.cs`, the registration extension, the order-processing code, and the tests are untouched.

**Not verified:** I did not run `dotnet test` or start the service. Please run:

```
dotnet test tests/DiReferenceService.Tests
```

I expect `Reporting_registration_passes_scope_validation` to now pass, and the other two reporting tests to still pass. If the build fails, the likely cause is an implicit-using difference; I added an explicit `using Microsoft.Extensions.DependencyInjection;` to rule that out.
