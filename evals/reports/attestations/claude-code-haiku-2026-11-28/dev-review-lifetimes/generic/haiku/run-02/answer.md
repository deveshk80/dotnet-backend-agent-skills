## Findings

### 1. Singleton `ReportCache` captures a scoped `ReportingDbContext`
- **File:** `src/DiReferenceService/Reporting/ReportingServiceCollectionExtensions.cs:11` (registration), `src/DiReferenceService/Reporting/ReportCache.cs:6` (constructor takes `db`), and `ReportCache.cs:10-15` (uses `db` in `GetSummary`).
- **Severity:** important
- **Evidence:** `AddScoped<ReportingDbContext>()` (line 9) pairs with `AddSingleton<ReportCache>()` (line 11). `ReportCache` is a singleton that takes `ReportingDbContext` in its primary constructor and stores it as a field. Its first resolution happens inside the first request's scope (`Program.cs:12` resolves `ReportCache` from the request). The `ReportingDbContext` from that scope is then captured for the life of the app. `ReportingDbContext` is `IDisposable` (`ReportingDbContext.cs:9,22`), so the request scope disposes it when the first request ends, but `ReportCache` keeps the reference. `_cached` is also never cleared, so later calls never touch the database again.
- **Production impact:** With no `ASPNETCORE_ENVIRONMENT` set, the host runs as Production. Scope validation is off there, so nothing reports the error. The summary is frozen to the first request's context and never refreshes. If the first `GetSummary()` throws, `_cached` stays `null` and every later call runs against a disposed context. With a real EF Core `DbContext`, that means `ObjectDisposedException` on every call.
- **Development impact:** In Development, `WebApplication.CreateBuilder` turns on `ValidateScopes` and `ValidateOnBuild`, so the app should fail at `Build()` with "Cannot consume scoped service 'ReportingDbContext' from singleton 'ReportCache'".
- **Recommended fix:** Make the lifetimes agree. Either register `ReportCache` as scoped (accepting that the cache then lasts one request), or keep it as a singleton and have it depend on `IServiceScopeFactory`, creating a scope per computation. For a true cross-request cache, add an expiry and a lock (see finding 3).
- **Confidence:** High on the code defect. High that it is silent in Production. Medium-high on the exact Development exception, since I did not run the app.

### 2. Hosted `OrderOutboxWorker` resolves scoped `IOrderStore` from the root provider
- **File:** `src/DiReferenceService/Orders/OrderProcessingServiceCollectionExtensions.cs:9,12` (registrations), `src/DiReferenceService/Orders/OrderOutboxWorker.cs:9` (constructor takes `IOrderStore`), and `OrderOutboxWorker.cs:16-18` (uses the store in a loop).
- **Severity:** important
- **Evidence:** `AddScoped<IOrderStore, InMemoryOrderStore>()` (line 9). `AddHostedService<OrderOutboxWorker>()` makes the worker a singleton that is built from the root provider. It takes `IOrderStore` directly and never creates a scope. The `InMemoryOrderStore` doc comment (`InMemoryOrderStore.cs:4-5`) and the `IOrderStore` doc (`IOrderStore.cs:4-6`) both say a scope should own each request or background iteration. The worker does not do that.
- **Production impact:** Silent. The worker holds one root-level `InMemoryOrderStore` for the process lifetime and marks its orders processed there. Each `/orders/pending` request gets a new scope and a new store seeded from scratch, so the endpoint always reports all three orders as pending, whatever the worker has done. The worker's work is invisible to the rest of the app.
- **Development impact:** Scope validation should reject the singleton-to-scoped dependency at build time, so the app fails to start (same mechanism as finding 1).
- **Recommended fix:** Inject `IServiceScopeFactory` into the worker. In each iteration, call `await using var scope = scopeFactory.CreateAsyncScope();` and resolve `IOrderStore` from `scope.ServiceProvider`. If the intent is for the worker and the endpoint to share state, that is a different design: make the store a singleton and make `_orders` thread-safe, since `List<Order>` is currently mutated with no synchronization.
- **Confidence:** High. The divergence follows directly from the registrations and constructors.

### 3. Thread-unsafe lazy initialization in the singleton `ReportCache`
- **File:** `src/DiReferenceService/Reporting/ReportCache.cs:8,10-11`
- **Severity:** nit (lower priority once finding 1 is fixed)
- **Evidence:** `_cached ??= ...` runs on a field of a singleton that serves concurrent requests, with no lock or `Lazy<T>`.
- **Production impact:** Two concurrent first calls can both compute the summary. The result is idempotent, so this is wasteful rather than incorrect. It does add to the cache-refresh problem in finding 1.
- **Recommended fix:** Use `Lazy<ReportSummary>` with thread-safe mode, or guard with a lock, and add an expiry if the cache should refresh.
- **Confidence:** High that the code has no synchronization. Low that it matters in practice.

## Lifetime relationships checked and found correct
- **`OrderService` (scoped) → `IOrderStore` (scoped):** same lifetime, resolved from one request scope. Correct.
- **Minimal API endpoints → `OrderService` and `ReportCache`:** resolved from the request scope. Resolving a singleton from a scope is allowed. Correct.
- **`ReportingDbContext` (scoped, `IDisposable`):** disposed by the scope that created it, when the request ends. Correct for scoped use. The problem is only the singleton capturing it (finding 1).
- **`OrderOutboxWorker` as a hosted service (singleton):** the hosting framework's lifetime for `BackgroundService` is correct. The problem is its dependency (finding 2), not the registration.
- **`ILogger<OrderOutboxWorker>` → worker:** logger factory is singleton-safe. Correct.
- **Disposal ownership:** `OrderService`, `InMemoryOrderStore`, `ReportCache`, and the worker are not `IDisposable`, so no disposal is missed. Only `ReportingDbContext` needs disposal, and the scope handles it.

## Scope and limits
- This is a static review. I read every source file in the repo and did not build or run the app, so the Development-mode exceptions are based on ASP.NET Core's default behavior, not an observed run.
- The repo has no tests, so none of these findings is covered by a test.
- I made no changes to the code.
