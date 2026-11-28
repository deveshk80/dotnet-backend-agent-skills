I read the composition root, the registration extensions, and every constructor and hosted service under `src/DiReferenceService`. I found two captive-dependency defects. I could not run the service to confirm the startup failure, because Bash was denied. The runtime claims below are inferred from the framework's scope-validation behaviour, not observed. I made no code changes.

## Findings

**1. Hosted worker captures a scoped store (captive dependency)**
- **Location:** `src/DiReferenceService/Orders/OrderOutboxWorker.cs:9` (constructor takes `IOrderStore store`). Registered via `src/DiReferenceService/Orders/OrderProcessingServiceCollectionExtensions.cs:9` (`AddScoped<IOrderStore, InMemoryOrderStore>`) and `:12` (`AddHostedService<OrderOutboxWorker>`).
- **Severity:** High.
- **Evidence:** `AddHostedService<T>` registers `T` as a singleton `IHostedService`. The worker depends on `IOrderStore`, which is scoped. This is the pattern the skill's invariant 2 and captive-dependency table mark as incorrect.
- **Production impact:**
  - With scope validation off (non-Development hosts by default), the worker holds one `InMemoryOrderStore` for the process lifetime. Its `MarkProcessed` calls never reach the per-request stores used by `OrderService`, so `GET /orders/pending` (`Program.cs:11`) keeps returning all three orders as pending.
  - With scope validation on (Development by default), the host should throw at startup with "Cannot consume scoped service 'IOrderStore' from singleton …". I did not observe this.
- **Recommended fix:** Inject `IServiceScopeFactory` instead of `IOrderStore`. Create `await using var scope = scopeFactory.CreateAsyncScope();` per loop iteration and resolve `IOrderStore` from it, following the skill's hosted-service pattern (section 7).
- **Alternatives:** Make the store a singleton with thread-safe internal state. That changes the "per-scope copy" semantics the store's doc comment describes, so it is a larger change.
- **Validation:** Add a test that builds the provider with `ValidateScopes = true` and `ValidateOnBuild = true` and asserts no exception. Add a behaviour test that a worker-processed order is no longer returned by `OrderService`. The repo has no test project, so both are new.
- **Confidence:** High that the captive dependency exists in code. Medium-high on the startup throw and the stale-data effect, since neither was run.

**2. Singleton `ReportCache` captures scoped `ReportingDbContext`**
- **Location:** `src/DiReferenceService/Reporting/ReportCache.cs:6` (constructor takes `ReportingDbContext db`). Registered at `src/DiReferenceService/Reporting/ReportingServiceCollectionExtensions.cs:9` (`AddScoped<ReportingDbContext>`) and `:11` (`AddSingleton<ReportCache>`).
- **Severity:** High.
- **Evidence:** The singleton depends on a scoped `IDisposable`. It is resolved on each `/reports/summary` request (`Program.cs:12`), but the singleton is built once.
- **Production impact:**
  - With validation off, the first `ReportCache` construction receives a context from the root provider. That context is never disposed until process shutdown, and it is shared by all later calls to `GetSummary`.
  - With a real EF Core `DbContext`, this would share one non-thread-safe context across concurrent requests and keep it alive for the process lifetime. Concurrent first-time calls could also race on `db.Orders`.
  - Separately, `_cached ??=` never expires, so the summary is computed once and never refreshed. This is a behaviour defect rather than a lifetime defect, but it compounds the stale-data risk.
  - With validation on, startup should throw as in finding 1.
- **Recommended fix:** If per-request computation is intended, register `ReportCache` as scoped. If a process-wide cache is intended, inject `IServiceScopeFactory`, create a scope for each refresh, and store only the immutable `ReportSummary` in the singleton, with an explicit refresh policy.
- **Confidence:** High on the captive dependency. Medium on the runtime effects, since they depend on the real database type and were not run.

**3. Validation is not enforced in code (nit)**
- **Location:** `src/DiReferenceService/Program.cs:4–7`.
- **Evidence:** Neither `ValidateScopes` nor `ValidateOnBuild` is set explicitly. The repo has no test project that builds a provider with them enabled, so nothing in the repo catches findings 1 and 2 outside Development.
- **Recommended fix:** Add a registration test with both options enabled, as in the skill's section 10. Do not disable validation to make it pass.
- **Confidence:** High that no such test exists in the repo.

## Lifetime relationships checked and found correct

- `OrderService` (scoped) → `IOrderStore` (scoped). Same lifetime, and `/orders/pending` resolves it from the request scope (`Program.cs:11`).
- `ReportingDbContext` (scoped, `IDisposable`). The container creates it and disposes it at scope end. Nothing disposes it manually.
- `ReportCache` (singleton) resolved from an endpoint. A singleton may be consumed from a request scope.
- `AddHostedService<OrderOutboxWorker>` is a singleton registration, which is expected for hosted services.
- `OrderOutboxWorker` does not dispose anything it receives, so container ownership is respected.
- `InMemoryOrderStore` holds no unmanaged or disposable resources, so the scoped registration is safe apart from the captive use in finding 1.
- `ILogger<T>` injected into the hosted worker is safe for a singleton.
- No `BuildServiceProvider`, `CreateScope`, `GetService`, `IServiceProvider` injection, instance registrations, or `new`-created disposables appear in the files read.

## Unverified

- Runtime behaviour in Development and Production was not observed. I tried `dotnet run` with `ASPNETCORE_ENVIRONMENT=Development`, but Bash was denied. Running that command would confirm the startup exception from finding 1 and the captive behaviour from finding 2.
- I assumed the framework enables `ValidateScopes` for Development in `WebApplicationBuilder`. The skill's version notes say this was checked on 2026-11-12, but I did not re-verify it against the installed SDK.
