I found two lifetime defects, both in the registrations for the two singletons. I did not run the service: the Bash tool was denied, so the findings below are from reading the code. Nothing was modified.

## Findings

### 1. Singleton hosted worker captures a scoped `IOrderStore`
- **Location:** `src/DiReferenceService/Orders/OrderOutboxWorker.cs:8-10` (constructor takes `IOrderStore store`), `src/DiReferenceService/Orders/OrderProcessingServiceCollectionExtensions.cs:9` (`AddScoped<IOrderStore, InMemoryOrderStore>`) and `:12` (`AddHostedService<OrderOutboxWorker>`).
- **Severity:** important
- **Evidence:** `AddHostedService<T>` registers `T` as a singleton `IHostedService`. The worker's constructor requests `IOrderStore`, which is registered scoped. This is a captive dependency.
- **Production impact:** With validation off, the host resolves one `InMemoryOrderStore` from the root provider and keeps it for the life of the process. The worker's `MarkProcessed` calls mutate that instance, while `/orders/pending` uses a fresh per-request store seeded with all three orders (`InMemoryOrderStore.cs:9-14`). The worker's work therefore never reaches requests, and after the first pass its loop finds nothing pending. The store is also never disposed per unit of work.
- **Recommended fix:** Inject `IServiceScopeFactory` into `OrderOutboxWorker`. In each loop iteration, open an `await using` scope, resolve `IOrderStore` from it, and do the work inside that scope. This is the hosted-service pattern in the skill's section 7.
- **Alternatives:** Making the worker's store a singleton would break the per-scope isolation that `InMemoryOrderStore` documents, so I would not do that.
- **Confidence:** high on the lifetime violation; medium-high on the runtime effect, since I could not execute it.

### 2. Singleton `ReportCache` captures a scoped `ReportingDbContext`
- **Location:** `src/DiReferenceService/Reporting/ReportingServiceCollectionExtensions.cs:9` (`AddScoped<ReportingDbContext>`) and `:11` (`AddSingleton<ReportCache>`); `src/DiReferenceService/Reporting/ReportCache.cs:6` (constructor takes `ReportingDbContext db`) and `:10-15` (`_cached ??=` with the first result never replaced).
- **Severity:** important
- **Evidence:** A singleton's constructor requests a scoped service. The cache is also computed once and never refreshed.
- **Production impact:** The context is created from the root provider and lives for the whole process, so it is never disposed per request. `/reports/summary` computes its summary from that one context on first call and returns the same `ReportSummary` (including `PendingCount` and `GeneratedAt`) indefinitely, even as orders change.
- **Recommended fix:** Keep `ReportCache` a singleton, but take `IServiceScopeFactory` and open a scope for each refresh. Store the result as an immutable record with a timestamp or expiry, and recompute when it is stale. If per-request freshness is the real intent, register `ReportCache` as scoped instead and state that the cache is gone.
- **Alternatives:** Registering `ReportCache` as scoped is the smallest change, but it removes the caching the class name implies.
- **Confidence:** high on the captive dependency; high on the stale-forever behaviour from the code shown. Two non-lifetime notes: the `??=` is not thread-safe (concurrent first calls may compute twice), and there is no invalidation.

## Lifetime relationships checked and found correct
- `OrderService` (scoped) → `IOrderStore` (scoped): same lifetime, and `/orders/pending` resolves it from the request scope (`Program.cs:11`).
- `ReportingDbContext` is scoped and implements `IDisposable`; the container owns and disposes it. Nothing disposes an injected dependency manually.
- Minimal API parameters (`ReportCache`, `OrderService`) are resolved from the request scope, and the singleton `ReportCache` is a valid consumer of a singleton.
- `ILogger<T>` injected into the singleton hosted worker is a valid singleton dependency.
- `Program.cs` does not call `BuildServiceProvider`, `CreateScope`, or inject `IServiceProvider`, and there is no `IOptionsSnapshot<T>` inside a singleton.
- `AddHostedService<T>` is the correct registration API; the defect is in the worker's constructor, not the registration call.

## Unverified and gaps
- **Not run:** `dotnet build` and a Development or Production run were not executed because Bash was denied. In Development, `ValidateScopes` is expected to be on by default for `WebApplication.CreateBuilder`; this is from my knowledge of the framework, not from a run here, so the captive-dependency exceptions for both findings are predicted, not observed.
- **No validation configured:** Nothing in the code sets `ValidateScopes` or `ValidateOnBuild` explicitly, so detection depends on the environment.
- **No lifetime tests:** The files I matched include no test project, so nothing guards these registrations. The skill's registration test (`ValidateScopes = true`, `ValidateOnBuild = true`) would catch both findings and is the regression test I would add with the fixes.
