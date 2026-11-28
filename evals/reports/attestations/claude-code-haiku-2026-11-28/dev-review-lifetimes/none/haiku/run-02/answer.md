## Findings

Scope: the 15 tracked files in `src/DiReferenceService`. I read every file that registers or constructs a service. I did not build or run the app, so the runtime behavior below comes from reading the code and the standard Microsoft.Extensions.DependencyInjection rules.

### 1. Singleton `ReportCache` captures scoped `ReportingDbContext`
- **File/line:** `src/DiReferenceService/Reporting/ReportingServiceCollectionExtensions.cs:11` (singleton registration). Consumer: `src/DiReferenceService/Reporting/ReportCache.cs:6`.
- **Severity:** High
- **Evidence:** Line 9 registers `ReportingDbContext` as scoped. Line 11 registers `ReportCache` as a singleton. `ReportCache`'s primary constructor takes `ReportingDbContext db` and keeps it in use for the life of the process. `Program.cs:12` resolves `ReportCache` from the request scope, but a singleton is always constructed from the root provider, so the scoped context is resolved from the root too.
- **Production impact:** The first `ReportingDbContext` is pinned for the life of the process and never belongs to a request scope. It is only disposed at host shutdown. With the synthetic context this is silent. With a real EF Core `DbContext`, the pinned instance would be used across requests, which is unsafe for concurrency, and would throw `ObjectDisposedException` once a scope that owns it is disposed.
- **Development impact:** `WebApplication.CreateBuilder` enables `ValidateScopes` and `ValidateOnBuild` in the Development environment. Under those settings the container should throw "Cannot consume scoped service 'ReportingDbContext' from singleton 'ReportCache'" at startup. Not executed, so confidence in that specific failure mode is high but not verified.
- **Recommended fix:** Make `ReportCache` scoped, or have it depend on `IServiceScopeFactory` and create a scope per refresh. If the cache must stay a singleton, it should depend on a singleton data source, not a scoped context.
- **Confidence:** High (the captive dependency is clear from the code). Runtime symptom: high, not executed.

### 2. Hosted singleton `OrderOutboxWorker` captures scoped `IOrderStore`
- **File/line:** `src/DiReferenceService/Orders/OrderProcessingServiceCollectionExtensions.cs:12` (`AddHostedService` registers a singleton). Consumer: `src/DiReferenceService/Orders/OrderOutboxWorker.cs:9`.
- **Severity:** High
- **Evidence:** Line 9 registers `IOrderStore` as scoped. Line 12 registers `OrderOutboxWorker` as `IHostedService`, which is a singleton. The worker's constructor takes `IOrderStore store` (`OrderOutboxWorker.cs:9`), and the worker calls `store.GetPending()` and `store.MarkProcessed(...)` on every loop iteration (lines 16 and 18). The file already imports `Microsoft.Extensions.DependencyInjection`, and the `IOrderStore` doc comment says the store should be scoped "for one request or one background iteration", but the worker never creates a scope.
- **Production impact:** The worker holds one `InMemoryOrderStore` instance for the whole process. `/orders/pending` (`Program.cs:11`) gets a different per-request instance. The worker marks its own copy processed, and the request path never sees that change. After the first worker pass, the worker's copy has no pending orders, while every request still returns all three seed orders. The outbox is effectively disconnected from the data it is meant to process.
- **Development impact:** Same validation behavior as finding 1. Startup should fail with a scoped-from-singleton error. Not executed.
- **Recommended fix:** Inject `IServiceScopeFactory` into `OrderOutboxWorker`. In each loop iteration, create a scope with `using var scope = scopeFactory.CreateScope();`, resolve `IOrderStore` from it, and process the orders inside that scope.
- **Confidence:** High for the captive dependency and the split-state consequence. Confidence that the startup exception fires: high, not executed.

## Lifetime relationships checked and found correct

- **`OrderService` (scoped) → `IOrderStore` (scoped)**, `OrderProcessingServiceCollectionExtensions.cs:9-10`. Same lifetime, no captive dependency.
- **`/orders/pending` endpoint → `OrderService`**, `Program.cs:11`. A scoped service resolved from the request scope, which is correct.
- **`/reports/summary` endpoint → `ReportCache` (singleton)**, `Program.cs:12`. Resolving a singleton from a request scope is valid. The defect is in what the singleton depends on (finding 1), not in this consumption.
- **`OrderOutboxWorker` as a hosted service**, `OrderProcessingServiceCollectionExtensions.cs:12`. `AddHostedService` correctly registers the worker as a singleton `IHostedService`. The problem is its scoped dependency (finding 2), not its own registration.
- **`ReportingDbContext` disposal**. It implements `IDisposable` and is registered scoped (`ReportingServiceCollectionExtensions.cs:9`). The container correctly disposes instances created inside a scope. Only the captured instance in finding 1 escapes that rule.
- **Seed data per store instance**, `InMemoryOrderStore.cs:9-14`. Each `InMemoryOrderStore` instance owns its own list, so state is not shared between scopes. That matches the documented intent, but it is also why finding 2 splits the state.
- **`Program.cs` registration order**, lines 6-7. `AddReporting` and `AddOrderProcessing` do not depend on each other's registration order.

## Other observations (not lifetime defects, not counted above)

- `ReportCache.cs:10-15` caches the summary in a singleton with no expiry or invalidation. Once computed, the summary never refreshes, even as the store changes. This is a staleness issue that comes from the singleton lifetime, so it is related to finding 1. I did not count it as a separate lifetime finding.
- `ReportCache.GetSummary` uses `_cached ??=` without synchronization. Concurrent first calls can compute the summary more than once. This is a thread-safety issue rather than a lifetime one.

## Limits

- Nothing was built or run. There was no `dotnet` execution, so the Development validation failures in findings 1 and 2 are inferred from framework behavior and not observed.
- No code was modified.
