## Findings

Bash was denied in this session, so I could not run `dotnet build` or start the app. Everything below comes from reading the 13 source and project files. Behavior that depends on the host environment is labeled as such.

### 1. Hosted worker captures a scoped `IOrderStore` (captive dependency)
- **File:** `src/DiReferenceService/Orders/OrderOutboxWorker.cs:8-10, 16-18`; registration at `src/DiReferenceService/Orders/OrderProcessingServiceCollectionExtensions.cs:9, 12`
- **Severity:** High
- **Evidence:** `AddHostedService<OrderOutboxWorker>()` registers the worker as a singleton. Its constructor takes `IOrderStore`, which is registered with `AddScoped` on line 9. The worker never creates a scope, so the one store it receives lives for the whole process. The `ExecuteAsync` loop calls `store.GetPending()` and `store.MarkProcessed()` on that single instance every 30 seconds.
- **Production impact:**
  - The worker marks orders processed only in its own private copy of the seed data. Request scopes build their own copies, so `GET /orders/pending` (`Program.cs:11`) keeps returning all three orders no matter what the worker does.
  - With a real scoped resource such as an EF `DbContext`, the worker would hold one connection or context forever, with no per-iteration isolation or disposal. The `IOrderStore` doc comment (`IOrderStore.cs:4-5`) says the scope should be per request or per background iteration, but the worker does not do that.
  - In Production, ASP.NET Core does not validate scopes, so this fails silently.
- **Recommended fix:** Inject `IServiceScopeFactory` instead of `IOrderStore`. Inside the loop, open `using var scope = scopeFactory.CreateScope();` and resolve `IOrderStore` from that scope on each iteration.
- **Confidence:** High on the captive-dependency mechanics. The "fails at startup in Development" claim is high confidence from framework behavior. I did not run it.

### 2. Singleton `ReportCache` captures scoped `ReportingDbContext`
- **File:** `src/DiReferenceService/Reporting/ReportCache.cs:6, 11-15`; registration at `src/DiReferenceService/Reporting/ReportingServiceCollectionExtensions.cs:9, 11`
- **Severity:** High
- **Evidence:** `ReportCache` is registered with `AddSingleton` (line 11), but its primary constructor takes `ReportingDbContext`, which is registered with `AddScoped` (line 9). `ReportingDbContext` implements `IDisposable`.
- **Production impact:**
  - The first `/reports/summary` request builds `ReportCache` with a root-level `ReportingDbContext`. That context is shared by all later requests and is only disposed at shutdown, not per request.
  - The summary is computed once and cached forever (`_cached ??=`), so the endpoint never reflects later changes to the underlying data.
  - With a real EF `DbContext`, concurrent requests would share a non-thread-safe object through the singleton.
  - In Development, `ValidateOnBuild` and `ValidateScopes` would reject this at startup. In Production it is silent.
- **Recommended fix:** Either make `ReportCache` scoped, or have it take `IServiceScopeFactory` and create a scope for each computation. If the summary should be cached process-wide, cache plain data (the `ReportSummary` values) and read them from a fresh scope on a cache miss, not the context itself.
- **Confidence:** High.

### 3. `_cached ??=` is not thread-safe (minor)
- **File:** `src/DiReferenceService/Reporting/ReportCache.cs:8-11`
- **Severity:** Nit
- **Evidence:** A singleton with an unsynchronized lazy field. Two concurrent first calls can each compute a summary.
- **Production impact:** The result is harmless here because both values are equal, but with a real data source this would be a race. It is a lifetime-adjacent issue because the singleton is shared across all threads.
- **Recommended fix:** Use `Lazy<T>` or a lock, or cache inside the scope-based fix from finding 2.
- **Confidence:** High that the race exists. Impact is low.

## Lifetime relationships checked and found correct

- `OrderService` (scoped) → `IOrderStore` (scoped): same lifetime, and the endpoint `Program.cs:11` resolves it per request. Correct.
- `ILogger<OrderOutboxWorker>` (framework singleton) inside a singleton hosted service: correct.
- `AddHostedService<OrderOutboxWorker>()`: correct registration. Hosted services are singletons by design; the problem is only its dependency (finding 1).
- `/reports/summary` endpoint → `ReportCache` (singleton): the endpoint resolves a singleton, which is fine. The problem is what that singleton depends on (finding 2).
- `InMemoryOrderStore` (scoped) holding a mutable `List<Order>`: intentional per-scope isolation, documented in its XML comment. Not a defect in itself.
- `ReportingDbContext` (scoped) for request-scoped use: correct on its own. It is only wrong when captured by the singleton.
- `Program.cs` uses `WebApplication.CreateBuilder` and `Build()`, which is where scope validation is enabled in Development. Nothing here disables it.

**Not verified:** I did not build or run the service, so the Development-startup failures in findings 1 and 2 are predicted from framework behavior, not observed.
