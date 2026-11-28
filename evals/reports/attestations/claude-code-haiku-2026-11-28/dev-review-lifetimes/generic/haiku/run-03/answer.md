## Findings

Shell access was denied, so I read the source files directly and did not build or run the service. The runtime claims below rest on documented ASP.NET Core DI behavior, not on an observed run.

### 1. Singleton `ReportCache` captures scoped `ReportingDbContext`
- **File:** `src/DiReferenceService/Reporting/ReportingServiceCollectionExtensions.cs:9,11`; `src/DiReferenceService/Reporting/ReportCache.cs:6,8-15`
- **Severity:** Important
- **Evidence:** `AddScoped<ReportingDbContext>()` (line 9) and `AddSingleton<ReportCache>()` (line 11). `ReportCache`'s primary constructor takes `ReportingDbContext db` and keeps it for the life of the singleton. `GetSummary()` memoizes its result in `_cached` with no invalidation.
- **Production impact:** The singleton resolves the scoped context from the root provider, so one `ReportingDbContext` lives until host shutdown. Its `Dispose()` never runs at request end. `/reports/summary` computes once and returns the same `ReportSummary` forever, so it goes stale as soon as the underlying data changes. With a real EF Core `DbContext` this would also mean one context shared across all concurrent requests, which is not thread-safe.
- **Development impact:** `WebApplication` enables `ValidateScopes` and `ValidateOnBuild` in the Development environment. The app should fail at `Build()` with "Cannot consume scoped service 'ReportingDbContext' from singleton 'ReportCache'". So this defect is probably masked in Production and surfaces only when someone runs in Development.
- **Recommended fix:** Make `ReportCache` scoped, so it shares the request's context and its lifetime. If it must stay a singleton, have it take `IServiceScopeFactory` and create and dispose a scope per refresh. Add a time-based or explicit invalidation rule to the cache.
- **Confidence:** High on the captive-dependency mechanics. Medium on the exact Development-startup failure, since I did not run it.

### 2. Singleton hosted worker `OrderOutboxWorker` captures scoped `IOrderStore`
- **File:** `src/DiReferenceService/Orders/OrderProcessingServiceCollectionExtensions.cs:9,12`; `src/DiReferenceService/Orders/OrderOutboxWorker.cs:8-10,16-18`; `src/DiReferenceService/Orders/IOrderStore.cs:3-6`
- **Severity:** Important
- **Evidence:** `AddScoped<IOrderStore, InMemoryOrderStore>()` (line 9) and `AddHostedService<OrderOutboxWorker>()` (line 12). `AddHostedService` registers a singleton. Its constructor takes `IOrderStore store`, and `ExecuteAsync` calls `store.MarkProcessed`. The `IOrderStore` doc comment says the scoped store is meant to represent "one request or one background iteration", but the worker never creates a scope.
- **Production impact:** The worker holds one root-level `InMemoryOrderStore`. Its `MarkProcessed` calls change only that instance. Each request's `OrderService` gets a fresh store from `InMemoryOrderStore`'s seed data (`InMemoryOrderStore.cs:9-14`), so `/orders/pending` keeps reporting all three orders as pending. The worker logs its "Dispatched" messages once on the first pass and then has nothing left to dispatch on its own store. The outbox's processed state is never visible to the API.
- **Development impact:** Same validation path as finding 1. Scope validation should reject the build.
- **Recommended fix:** Inject `IServiceScopeFactory` into `OrderOutboxWorker`. Inside each loop iteration, create a scope with `using var scope = _scopeFactory.CreateScope();`, resolve `IOrderStore` from it, and then dispose it. This matches the intent stated in `IOrderStore`'s doc comment. If processed state must survive across iterations, the store has to be a singleton shared by all scopes, and `InMemoryOrderStore` would need to be redesigned for that.
- **Confidence:** High on the captive mechanics and on the request-visibility consequence, which follows from `InMemoryOrderStore`'s per-instance seed data. Medium on the exact log behaviour, since I did not run it.

### 3. Nit: unsynchronized lazy initialization on a singleton
- **File:** `src/DiReferenceService/Reporting/ReportCache.cs:10-15`
- **Severity:** Nit
- **Evidence:** `_cached ??= new ReportSummary(...)` runs on a singleton that concurrent requests can reach. Nothing synchronizes it.
- **Impact:** Concurrent first calls may compute the summary more than once. The result is one of several equivalent values, so the outcome is benign. This is noted for completeness because the singleton lifetime is what makes it reachable.
- **Recommended fix:** Resolve together with finding 1. If the cache stays a singleton, use `Lazy<T>` or a lock, or accept the benign race explicitly.
- **Confidence:** High that the race exists. Low impact.

## Lifetime relationships checked and found correct
- `OrderService` (scoped, `OrderProcessingServiceCollectionExtensions.cs:10`) → `IOrderStore` (scoped, line 9). Scoped consuming scoped is correct. The endpoint `Program.cs:11` resolves it per request, so each request gets its own store.
- `ReportCache` is resolved by the `/reports/summary` endpoint (`Program.cs:12`) from the request scope. A singleton resolved from a request scope is fine, and it does not capture anything from that scope itself (the captive problem is in finding 1, not here).
- `OrderOutboxWorker` → `ILogger<OrderOutboxWorker>`. Loggers are root-safe singletons, so this dependency is fine. The only problem with this class is the `IOrderStore` dependency in finding 2.
- `ReportingDbContext` (scoped, `IDisposable`) is registered as scoped, so the container's disposal semantics are right for it in isolation. The problem is only where it gets captured (finding 1).
- `InMemoryOrderStore` and `Order` are plain in-memory types with no unmanaged resources, so their lack of disposal is not a defect. `Order` is an immutable record, so the `with` update in `MarkProcessed` is safe.
- `Program.cs` registers both modules before `Build()` and maps endpoints only after `Build()`, so there is no registration-after-build issue.

## Not covered
- `OrderOutboxWorker.ExecuteAsync` has no exception handling. A throw from the store would stop the host under default `BackgroundService` behavior. This is a resilience issue, not a lifetime one, so I did not count it as a finding.
- `ReportingDbContext` and `InMemoryOrderStore` seed different data (for example, Customer B is processed in one and pending in the other). That is a data-consistency issue, not a lifetime one.
- There are no tests in the repository, so none of the above is confirmed by a test run.
