# .NET version and source notes

Read this when you need to know which framework versions the skill covers or
where a claim comes from.

## 1. Supported target

- **.NET 10 LTS** is the only target for examples and the benchmark (D6).
- Local verification used **.NET SDK 10.0.404** on 2026-11-12.
- The skill is `experimental`: the benchmark tests and examples were run, but no
  agent evaluation has been completed.

Microsoft support policy, checked 2026-11-11 (page last updated 2026-11-10):

| Version | Type | Release | End of support | Used here |
|---|---|---|---|---|
| .NET 11 | STS | 2026-11-10 | 2028-11-14 | No (not LTS) |
| .NET 10 | LTS | 2025-11-11 | 2028-11-14 | **Yes** |
| .NET 9 | STS | 2024-11-12 | 2026-11-10 | No (out of support) |
| .NET 8 | LTS | 2023-11-14 | 2026-11-10 | No (out of support) |

Re-check the support table before a release; it is authoritative.

## 2. Behavior verified for this skill

| Claim | Source | Checked |
|---|---|---|
| Scoped services resolved from the root become effectively singleton; scope validation catches scoped resolution from root and scoped dependencies of singletons | Dependency injection overview, "Scope validation" | 2026-11-12 |
| Development hosts built with `CreateApplicationBuilder` validate scopes and build; Production does not by default | Dependency injection overview, "Scope validation" | 2026-11-12 |
| Hosted services registered with `AddHostedService` are singletons; inject `IServiceScopeFactory` and create a scope for scoped work | "Use scoped services within a BackgroundService" | 2026-11-12 |
| The container disposes `IDisposable`/`IAsyncDisposable` it creates; instances passed to `AddSingleton(instance)` are not disposed by the container | Dependency injection guidelines, "Disposal of services" and "Services not created by the service container" | 2026-11-12 |
| Transient disposables resolved from root are tracked until root disposal | Dependency injection guidelines, "Disposable transient services captured by container" | 2026-11-12 |
| `IOptions<T>` and `IOptionsMonitor<T>` are singletons; `IOptionsSnapshot<T>` is scoped and cannot be injected into a singleton | Options pattern, "Options interfaces" | 2026-11-12 |
| `AddDbContext<T>` registers a scoped context; a `DbContext` is not thread-safe and should be disposed after a unit of work; factory-created contexts are caller-owned | EF Core "DbContext Lifetime, Configuration, and Initialization" | 2026-11-12 |
| `BackgroundService` is an `IHostedService` whose `ExecuteAsync` receives a stopping token; unhandled exceptions stop the host by default | Worker Services in .NET | 2026-11-12 |

## 3. Version-specific notes

- `CreateAsyncScope()` and `AsyncServiceScope` are used for async scope disposal.
  If a codebase targets an older framework that lacks them, use the supported
  scope API for that version and say so.
- Keyed services, `IOptionsMonitor` change notifications and other APIs have
  their own version history. Verify the API exists in the target framework before
  recommending it.
- Third-party containers may behave differently for child containers, scope
  validation and disposal. This skill covers the built-in container.

## 4. Sources

All retrieved 2026-11-12:

- Dependency injection overview:
  <https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview>
- Dependency injection guidelines:
  <https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines>
- Service lifetimes:
  <https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes>
- Use scoped services within a `BackgroundService`:
  <https://learn.microsoft.com/en-us/dotnet/core/extensions/scoped-service>
- Worker Services in .NET:
  <https://learn.microsoft.com/en-us/dotnet/core/extensions/workers>
- Options pattern:
  <https://learn.microsoft.com/en-us/dotnet/core/extensions/options>
- EF Core `DbContext` lifetime:
  <https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/>
- .NET support policy:
  <https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core>
- `IServiceScopeFactory` API:
  <https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.iservicescopefactory>
- `AsyncServiceScope` API:
  <https://learn.microsoft.com/en-us/dotnet/api/microsoft.extensions.dependencyinjection.asyncservicescope>

## 5. Review history

| Date | Change |
|---|---|
| 2026-11-12 | Initial version; .NET 10.0.404 verification; sources retrieved |
