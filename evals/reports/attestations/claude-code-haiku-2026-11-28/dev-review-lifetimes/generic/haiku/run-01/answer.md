# DI lifetime review: `DiReferenceService`

I read all 12 source files, the csproj, and the README. I did not modify any code. Shell access was denied, so I could not run `dotnet build`, the app, or a scope-validation check. Every finding below comes from reading the code and from standard Microsoft.Extensions.DependencyInjection behavior, not from execution.

## Findings

### 1. Singleton hosted worker captures a scoped `IOrderStore`
- **File:** `src/DiReferenceService/Orders/OrderOutboxWorker.cs:8-10` (constructor takes `IOrderStore`), registered via `src/DiReferenceService/Orders/OrderProcessingServiceCollectionExtensions.cs:9` (scoped store) and `:12` (`AddHostedService`, which makes the worker a singleton).
- **Severity:** important (high)
- **Evidence:** `AddHostedService<T>` registers `IHostedService` as a singleton. The worker's constructor requires `IOrderStore`, which is registered as `AddScoped` at line 9. The `IOrderStore` interface doc (`IOrderStore.cs:4-5`) says the scoped store is meant to be used "for one request or one background iteration", but `ExecuteAsync` never creates a scope.
- **Production impact:** With `ValidateScopes` off (the non-Development default), the host resolves one `IOrderStore` from the root provider and the worker keeps it for the process lifetime. The worker's `MarkProcessed` calls mutate that private instance, and request scopes (`/orders/pending`) never see those changes, so the dispatch has no visible effect on the endpoint. If the store ever wraps a DB context or connection, it would be long-lived, not thread-scoped, and never recycled. With `ValidateScopes`/`ValidateOnBuild` on (the Development default for the generic host), startup should fail with a captive-dependency error.
- **Recommended fix:** Inject `IServiceScopeFactory` instead of `IOrderStore`. In each loop iteration, create `await using var scope = factory.CreateAsyncScope();` and resolve `IOrderStore` from `scope.ServiceProvider`. Scope ownership then sits with the worker, one scope per iteration, disposed at the end of that iteration.
- **Confidence:** high that the captive dependency exists (it is visible in the code). High that Development startup throws (framework default). Medium on the exact production symptom, since it depends on whether the store is replaced.

### 2. Singleton `ReportCache` captures a scoped, disposable `ReportingDbContext`
- **File:** `src/DiReferenceService/Reporting/ReportCache.cs:6` (constructor takes `ReportingDbContext`), registered at `src/DiReferenceService/Reporting/ReportingServiceCollectionExtensions.cs:9` (scoped) and `:11` (singleton).
- **Severity:** important (high)
- **Evidence:** `ReportingDbContext` is `IDisposable` (`ReportingDbContext.cs:9`) and registered scoped. `ReportCache` is a singleton (`:11`) that stores the `db` reference and reads `db.Orders` on every call until the cache fills (`ReportCache.cs:10-15`). The `/reports/summary` endpoint resolves `ReportCache` from the root-level singleton graph, not from a request scope.
- **Production impact:** The one `ReportingDbContext` created for `ReportCache` is never disposed until host shutdown, so it is effectively a process-lifetime DB context. Any real EF Core context would be used from many concurrent requests, and EF `DbContext` is not thread-safe. Because the scoped instance is never recycled, it can also keep stale state. In Development, `ValidateOnBuild`/`ValidateScopes` should reject this at startup.
- **Recommended fix:** Either make `ReportCache` scoped (its cache then lives per request, which may defeat the cache), or keep it singleton and have it take `IServiceScopeFactory`, creating and disposing a `ReportingDbContext` scope inside the fill step. Alternatively, move the cache's data source behind a singleton-safe abstraction that does not expose a scoped context.
- **Confidence:** high (captive dependency and disposal ownership are visible in the code). The exact threading failure depends on a real EF context, which this synthetic version does not use, so the thread-safety part is conditional.

### 3. `ReportCache` never refreshes its summary
- **File:** `src/DiReferenceService/Reporting/ReportCache.cs:8-15`
- **Severity:** nit to medium (depends on intent)
- **Evidence:** `_cached ??= new ReportSummary(...)` is set once and never cleared, has no expiry, and nothing invalidates it. `GeneratedAt` is therefore fixed to the first call's time.
- **Production impact:** A singleton with an unbounded, non-expiring cache keeps returning the first-computed counts for the life of the process, even after orders change. The lazy initialization is also not synchronized, so concurrent first calls can each compute a summary; this is benign only because the computation is idempotent.
- **Recommended fix:** Add a time-based expiry (for example `TimeSpan`-based refresh) or explicit invalidation, and use `Lazy<T>` or a lock if concurrent first-fill matters.
- **Confidence:** high that the cache never refreshes (in the code). Whether that is a defect depends on the intended semantics, which the code does not state.

## Lifetime relationships checked and found correct

- **`OrderService` (scoped) → `IOrderStore` (scoped):** same lifetime, one store per scope. Correct.
- **`/orders/pending` → `OrderService`:** minimal API resolves scoped services from the request scope. Correct.
- **`IOrderStore` → `InMemoryOrderStore` (scoped):** each scope gets its own seed copy, which matches the type's documented intent. Correct, though it means the worker's changes are not visible to requests (see finding 1).
- **`/reports/summary` → `ReportCache` (singleton):** resolving a singleton from the root graph is fine on its own. The problem is only its captured dependency (finding 2).
- **`OrderOutboxWorker` → `ILogger<T>`:** logger is singleton-safe. Correct.
- **`OrderOutboxWorker` enumeration vs. `MarkProcessed`:** `GetPending()` returns a materialized `ToArray()` snapshot, so modifying the list during the loop does not throw. Correct.
- **Disposal of `ReportingDbContext`:** no request scope creates or disposes it; it is only disposed at root shutdown. No per-request leak exists, though the lifetime is wrong (finding 2).
- **`InMemoryOrderStore` disposal:** it implements no `IDisposable`, so no disposal is needed. Correct.
- **Registration order in `Program.cs`:** `AddReporting` and `AddOrderProcessing` are registered before `Build()`, and no resolution happens before `Build()`. Correct.

## Notes
- The README lists `dotnet test`, but the tracked files contain no test project, so there is no existing test that would catch these lifetime issues. A useful follow-up would be a test that builds the host with `ValidateScopes = true` and `ValidateOnBuild = true` and asserts no captive dependencies.
- Outside lifetimes: the worker's `ExecuteAsync` has no try/catch around the loop body, so one exception would stop the host under the default `BackgroundServiceExceptionBehavior`. I did not classify this as a lifetime defect.
