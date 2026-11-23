# Captive dependencies and lifetime selection

Read this when a longer-lived service depends on a shorter-lived one, when a
cache or singleton needs scoped data, or when choosing between scoped, singleton
and transient.

## 1. Definition

A captive dependency is a lifetime misconfiguration in which a longer-lived
service holds a shorter-lived service, preventing the shorter-lived service from
being released at its intended boundary. The term is associated with Mark
Seemann; Microsoft uses it in the DI guidelines.

Example:

```csharp
services.AddScoped<ReportingDbContext>();
services.AddSingleton<ReportCache>(); // ReportCache(ReportingDbContext db)

public sealed class ReportCache(ReportingDbContext db) { /* ... */ }
```

`ReportCache` is created once. Its `ReportingDbContext` is created with it and
lives for the process. If the cache also caches query results, later requests see
stale data. If the context tracks entities, memory grows.

## 2. Lifetime direction

| Consumer lifetime | May depend on | Must not depend on |
|---|---|---|
| Singleton | Singleton | Scoped; transient with a shorter intended life or disposal requirement |
| Scoped | Singleton, scoped | Transient that must be disposed before the scope ends |
| Transient | Singleton, scoped, transient | — |

Transient dependencies of a singleton are not rejected by scope validation
because transient has no scope. That does not make the capture intentional: a
disposable transient captured by a singleton is held until the singleton/root is
disposed.

Scoped services may depend on singletons, because the singleton lives longer.
The reverse is the defect.

## 3. Detection

### Startup / test validation

```csharp
using var provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true,
});
```

Typical messages:

```text
Cannot consume scoped service 'ReportingDbContext' from singleton 'ReportCache'.
Cannot consume scoped service 'IOrderStore' from singleton 'Microsoft.Extensions.Hosting.IHostedService'.
```

`ValidateScopes` also rejects resolving a scoped service from the root provider.
`ValidateOnBuild` validates registrations at build time. Enable both in tests.

Development hosts created by `Host.CreateDefaultBuilder` /
`WebApplicationBuilder` enable these checks in the Development environment.
Production hosts do not by default. Do not rely on environment defaults for
tests.

### Code inspection

Follow constructor dependencies from long-lived registrations:

- `AddSingleton<T>` and `AddHostedService<T>` are the usual suspects.
- `AddSingleton(instance)` with an object graph built elsewhere can hide the
  same capture.
- Factory delegates (`AddSingleton(sp => ...)`) can still resolve a scoped
  service from the root. The factory defers construction; it does not fix
  ownership.
- A singleton that injects `IServiceProvider` can resolve scoped services later
  from the root. Treat it as a service-locator risk, not a fix.

## 4. Fix options

Choose the smallest change that preserves intent.

| Intent | Fix | Consequence |
|---|---|---|
| State is per request/iteration | Make the consumer scoped | Cache lifetime shrinks; verify hit rate and behavior |
| State must be process-wide but data is per operation | Keep consumer singleton, inject `IServiceScopeFactory`, create and dispose a scope per refresh | Explicit ownership; more code |
| Consumer needs a new unit of work per call | Inject a factory (`IDbContextFactory<T>`, custom factory) and create/dispose the unit per call | Caller owns disposal |
| Data is immutable or configuration-only | Keep singleton, depend on immutable data/options | No scoped capture |
| The dependency genuinely is process-wide | Make the dependency singleton **only if it is thread-safe and has no scoped state** | Changing `DbContext` to singleton is almost always wrong |

Anti-patterns:

```csharp
// Still captive: the factory resolves from the root provider.
services.AddSingleton<ReportCache>(sp =>
    new ReportCache(sp.GetRequiredService<ReportingDbContext>()));
```

```csharp
// Service locator: captures the root provider and hides the dependency.
public sealed class ReportCache(IServiceProvider provider)
{
    public ReportSummary Get() =>
        new(provider.GetRequiredService<ReportingDbContext>().Orders.Count, 0, 0, default);
}
```

```csharp
// Hides the defect instead of fixing it.
options.ValidateScopes = false;
```

## 5. EF Core `DbContext`

- `AddDbContext<TContext>()` registers the context as **scoped** by default.
- A `DbContext` is a short unit of work. Dispose it after use.
- It is **not thread-safe**. Do not share one instance across concurrent work.
- Do not make it singleton to satisfy a singleton consumer.
- For consumers that create multiple units of work or live longer than a request,
  use `AddDbContextFactory<TContext>()` / `IDbContextFactory<TContext>` and
  dispose each created context. Contexts created by the factory are **not**
  managed by the service provider.
- For parallel work, create a scope per parallel unit or use a separate context
  per unit.

`AddDbContextFactory` is registered so the factory can be injected into a
singleton; the contexts it creates must be disposed by the caller.

## 6. Options lifetimes

| Type | Lifetime | Safe in singleton? |
|---|---|---|
| `IOptions<T>` | Singleton | Yes, but values do not reload |
| `IOptionsSnapshot<T>` | Scoped | **No** |
| `IOptionsMonitor<T>` | Singleton | Yes; supports change notifications |
| `IOptionsFactory<T>` | Transient | Yes, but usually not injected directly |

A singleton that injects `IOptionsSnapshot<T>` is a captive dependency and fails
scope validation. Use `IOptionsMonitor<T>` in a singleton, or make the consumer
scoped.

## 7. Caches

A cache is often a legitimate singleton. The problem is what it stores:

- Safe: immutable computed values, configuration snapshots, keys, counters.
- Unsafe: a scoped `DbContext`, a request's entities, a connection, a
  per-request identity.
- If the cache needs fresh database data, keep the cache singleton and open a
  scope per refresh. Store only detached/immutable results in the cache.
- If the cache is naturally per request, make it scoped and accept the lower hit
  rate. Explain the trade-off; do not silently change caching semantics.

## 8. Review questions

1. Which registered services are singleton or hosted services?
2. Does any singleton constructor take a scoped type, directly or transitively?
3. Does any singleton inject `IServiceProvider` or a factory that resolves from
   the root?
4. Are there scoped services resolved from `IHost.Services` or another root
   provider?
5. Does a cache store scoped state?
6. Is `ValidateScopes`/`ValidateOnBuild` disabled anywhere? Why?
7. Does the test build the same registrations as the app, or a reduced subset?
8. If the fix changes a lifetime, what behavior (caching, concurrency,
   disposal, latency) changes with it?
