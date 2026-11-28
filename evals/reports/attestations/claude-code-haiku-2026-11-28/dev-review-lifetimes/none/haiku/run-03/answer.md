## Lifetime review: findings

I could not run the service or the .NET build. The Bash tool was denied, so I read the 15 tracked files with the Read tool. The severity and framework-behavior claims below come from the code and from how Microsoft.Extensions.DependencyInjection works. I did not execute them. I did not read `DiReferenceService.csproj`, and I did not check for a `ConfigureContainer` override or for environment settings that change scope validation. No code was modified.

### 1. Singleton hosted service consumes a scoped `IOrderStore`
- **File:** `src/DiReferenceService/Orders/OrderOutboxWorker.cs:8-10` (constructor takes `IOrderStore`; `:18` calls `MarkProcessed`)
- **Related registrations:** `src/DiReferenceService/Orders/OrderProcessingServiceCollectionExtensions.cs:9` (`AddScoped<IOrderStore, InMemoryOrderStore>`) and `:12` (`AddHostedService<OrderOutboxWorker>`)
- **Severity:** important
- **Evidence:** `AddHostedService` registers the worker as a singleton. Its constructor depends on `IOrderStore`, which is registered as scoped. The `IOrderStore` doc comment (`IOrderStore.cs:4-5`) says a scoped store serves "one request or one background iteration". The worker violates that: it takes one store for the process lifetime and never creates a scope.
- **Production impact:** The worker's store is a separate copy from the stores that request scopes create (`InMemoryOrderStore` seeds fresh data per scope). The worker marks orders processed in its own copy. `GET /orders/pending` (`Program.cs:11`, `OrderService.cs:8`) reads a new store each request, so it always returns all three orders as pending. The dispatch state never reaches the API.
- **Development impact (framework behavior, not executed):** With scope validation on, `builder.Build()` should throw `InvalidOperationException` ("Cannot consume scoped service 'IOrderStore' from singleton"). The host would then fail to start in Development.
- **Recommended fix:** Inject `IServiceScopeFactory` into the worker. In each loop iteration, create a scope, resolve `IOrderStore` from it, do the work, and dispose the scope. This matches the "one background iteration" contract in the interface's doc comment. If the store is meant to be shared across the process, register it as a singleton instead, and then the request-side semantics change too.
- **Confidence:** High that the scoped-into-singleton mismatch exists and that the split state follows from it. Medium-high on the exact startup exception, which relies on framework behavior I did not run.

### 2. Singleton `ReportCache` consumes a scoped `ReportingDbContext`
- **File:** `src/DiReferenceService/Reporting/ReportCache.cs:6` (primary constructor takes `ReportingDbContext db`)
- **Related registrations:** `src/DiReferenceService/Reporting/ReportingServiceCollectionExtensions.cs:9` (`AddScoped<ReportingDbContext>`) and `:11` (`AddSingleton<ReportCache>`)
- **Severity:** important
- **Evidence:** A singleton holds a reference to a scoped, `IDisposable` context. Nothing in the code gives the context a lifetime that matches the cache's.
- **Production impact:** Without scope validation, the singleton is built from the root provider, so the context is created once and lives until shutdown. That is effectively a singleton `DbContext`. Its per-request disposal never applies to it. With a real EF Core context this would be a long-lived, non-thread-safe object shared across concurrent requests.
- **Development impact (framework behavior, not executed):** Same as finding 1. Scope validation should reject the registration at `Build()`.
- **Recommended fix:** Do not take the scoped context into the singleton. Either make `ReportCache` depend on `IServiceScopeFactory` and create a scope for each computation, or make the cache scoped if per-request computation is acceptable. Choose based on finding 3.
- **Confidence:** High on the mismatch. Medium on the production behavior, which depends on framework internals I did not run.

### 3. `ReportCache` never invalidates its cached summary
- **File:** `src/DiReferenceService/Reporting/ReportCache.cs:8-15` (`_cached ??=`)
- **Severity:** medium
- **Evidence:** A singleton stores `_cached` once and never clears it. The `??=` is also not thread-safe: two concurrent first calls can both compute the summary, though the result is identical here.
- **Production impact:** After the first call, `GET /reports/summary` (`Program.cs:12`) returns the same snapshot for the life of the process, including `PendingCount`, which stops reflecting processed orders. The `DateTimeOffset.UtcNow` timestamp also never updates.
- **Recommended fix:** Add an expiry (for example, a time-based refresh) or invalidate the cache when orders change. Guard recomputation with a lock or `Lazy<T>`. Pick the fix together with finding 2, since the data source needs a scope.
- **Confidence:** High that the cache never refreshes, as shown in the code. Whether that is a defect depends on the intended contract, which the code does not state.

## Lifetime relationships checked and found correct
- **`OrderService` (scoped) → `IOrderStore` (scoped)** (`OrderProcessingServiceCollectionExtensions.cs:9-10`, `OrderService.cs:6`): same lifetime, so this is correct.
- **`/orders/pending` endpoint → `OrderService`** (`Program.cs:11`): the endpoint resolves a scoped service from the request scope, which is correct. The problem is the store's state, covered in finding 1.
- **`/reports/summary` endpoint → `ReportCache` (singleton)** (`Program.cs:12`): an endpoint consuming a singleton is valid. The defect is in the singleton's own dependency, covered in finding 2.
- **`InMemoryOrderStore` and `ReportingDbContext`** have no constructor dependencies, so they cannot capture a longer-lived service. Their scoped registration is consistent with their per-scope seed data, as documented.
- **`OrderOutboxWorker` as a hosted service:** a singleton is the right lifetime for a `BackgroundService`. The defect is its dependency, not its own lifetime.
- **`ReportingDbContext` disposal:** `IDisposable` and scoped registration are consistent, so the container disposes it at scope end. This holds only when it is resolved from a request scope, and finding 2 shows that does not happen today.
- **Duplicate registrations:** none. Each service type is registered once, and `Program.cs:6-7` calls the two extension methods without conflict.
