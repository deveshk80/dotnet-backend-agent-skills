## Findings

Two captive-dependency defects. Both are confirmed by reading the code. I could not build or run the app, because shell access was denied, so the framework-behaviour claims below are from knowledge of the .NET host and are not observed.

### 1. `OrderOutboxWorker` (singleton) captures scoped `IOrderStore`

- **Location:** `src/DiReferenceService/Orders/OrderOutboxWorker.cs:9` (constructor parameter `IOrderStore store`), with the registrations at `src/DiReferenceService/Orders/OrderProcessingServiceCollectionExtensions.cs:9` (`AddScoped<IOrderStore, InMemoryOrderStore>`) and `:12` (`AddHostedService<OrderOutboxWorker>`).
- **Severity:** High.
- **Evidence:** `AddHostedService<T>` registers `T` as a singleton `IHostedService`. The worker takes `IOrderStore`, which is registered scoped. The worker never creates a scope, so the store is resolved from the root provider and held for the life of the process. `ExecuteAsync` (lines 12–24) then calls `GetPending`/`MarkProcessed` on that one root-held instance every 30 seconds.
- **Production impact:**
  - With `ValidateScopes` on (the default in the Development environment for `WebApplicationBuilder`, from framework knowledge and not verified here), the host fails at startup with "Cannot consume scoped service 'IOrderStore' from singleton 'IHostedService'".
  - With validation off (for example Production), there is no error. The worker keeps one store for the whole process. With a real `DbContext`-backed store, that context would be used forever on the worker thread, never disposed until shutdown, and never reset between iterations.
  - In the current code, the worker's `MarkProcessed` mutates a root-held copy of the seed data. The HTTP path (`OrderService` in a request scope) gets its own fresh copy, so the worker's work is never visible to requests.
- **Recommended fix:** Inject `IServiceScopeFactory` instead of `IOrderStore`. Inside the loop, create a scope per iteration (`await using var scope = scopeFactory.CreateAsyncScope();`) and resolve `IOrderStore` from `scope.ServiceProvider`. Keep the loop body and cancellation as they are.
- **Alternative / caution:** The per-scope seed design of `InMemoryOrderStore` (documented at `InMemoryOrderStore.cs:3-5`) means per-iteration scopes will still not make the worker's processing visible to requests. A real fix needs a store with shared state (a database, or a singleton store with synchronisation). That is a design change, not just a lifetime change.
- **Confidence:** High on the code defect. Medium-high on the startup-failure behaviour (framework default, not run).

### 2. `ReportCache` (singleton) captures scoped `ReportingDbContext`

- **Location:** `src/DiReferenceService/Reporting/ReportCache.cs:6` (`ReportCache(ReportingDbContext db)`), with the registrations at `src/DiReferenceService/Reporting/ReportingServiceCollectionExtensions.cs:9` (`AddScoped<ReportingDbContext>`) and `:11` (`AddSingleton<ReportCache>`).
- **Severity:** High.
- **Evidence:** `ReportCache` is a singleton that stores a `ReportingDbContext` (scoped, `IDisposable`) from its constructor. `GetSummary` (lines 10–15) reads from `db` on first call and caches the result in `_cached` forever. `Program.cs:12` resolves `ReportCache` directly from request handling.
- **Production impact:**
  - With `ValidateScopes` on, the first `/reports/summary` request fails with a captive-dependency error.
  - With validation off, the single `ReportingDbContext` captured from the root provider is shared by every concurrent request that reaches `ReportCache`. It is never disposed until shutdown. A real EF Core `DbContext` is not thread-safe, so this would be a data-corruption and exception risk under concurrency.
  - `_cached ??=` is also not synchronised, so concurrent first calls can each run the queries. The summary is then cached indefinitely, which is a behaviour concern but not a lifetime one.
- **Recommended fix:** Keep `ReportCache` as a singleton only if cross-request caching is intended. Then inject `IServiceScopeFactory`, and in the refresh path create a scope, resolve `ReportingDbContext` from it, compute the summary, and dispose the scope. Store only the immutable `ReportSummary`. Use a lock or `Lazy<T>` so refreshes are not raced.
- **Alternative:** Make `ReportCache` scoped. That is the simplest change and removes the captive dependency, but it drops the cross-request cache. Only choose it if per-request caching is what is wanted.
- **Confidence:** High on the code defect. Medium-high on the runtime behaviour (framework default, not run).

## Lifetime relationships checked and found correct

- `OrderService` (scoped) → `IOrderStore` (scoped): same lifetime, so OK (`OrderService.cs:6`, `OrderProcessingServiceCollectionExtensions.cs:9-10`).
- `/orders/pending` resolves `OrderService` per request from the request scope (`Program.cs:11`): OK.
- `ReportingDbContext` is registered scoped and is `IDisposable`, so the container disposes it at scope end. OK as a registration, though its only consumer is the defective singleton above.
- `InMemoryOrderStore` is scoped and holds no disposable resources: OK.
- No code in `src/` calls `BuildServiceProvider`, `CreateScope`, `GetRequiredService`, `GetService`, or injects `IServiceProvider`. I read every `.cs` file under `src/DiReferenceService`.
- No instance is registered with `AddSingleton(instance)`, and no `new` or `ActivatorUtilities` creates a disposable. No code disposes an injected dependency.
- `OrderOutboxWorker` iterates `GetPending()`, which returns a materialised array (`InMemoryOrderStore.cs:17`), so mutating the store inside the loop does not break enumeration. (This is a correctness check, not a lifetime one.)

## Gaps and assumptions

- **No test project.** The repository has no tests, so nothing guards against these defects. Adding a registration test that builds a provider with `ValidateScopes = true` and `ValidateOnBuild = true` would fail on both findings without needing to resolve the endpoints. The skill's `testing-lifetimes.md` covers this pattern.
- **Not run.** `dotnet build` and the app were not executed. The startup-failure and silent-capture behaviours depend on the framework's Development-environment defaults and should be confirmed by running the app in Development and in Production-like configuration.
- **Not inspected:** `obj/` and `bin/` (generated), and the skill's own `examples/` folder.
