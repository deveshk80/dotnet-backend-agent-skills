---
name: dotnet-di-lifetimes
description: >-
  Diagnose, fix and review Microsoft.Extensions.DependencyInjection service
  lifetimes in .NET applications: captive dependencies, scoped services held by
  singletons or BackgroundService-hosted workers, missing or leaked scopes,
  disposal ownership, and lifetime-related startup errors such as "Cannot
  consume scoped service ... from singleton ...". Use when registering,
  reviewing, debugging or testing DI lifetimes in ASP.NET Core, worker services
  or console hosts. Not for choosing or migrating to a third-party container,
  message-consumer reliability, general async/concurrency debugging, or
  framework-version migration.
metadata:
  domain: dotnet
  maturity: experimental
  version: "0.1.1"
  last-reviewed: "2026-11-28"
  tested-against: "dotnet SDK 10.0.404 (benchmark tests and examples); VS Code Copilot Chat 0.75.0 with Copilot Fusion (activation, 2026-11-26 and 2026-11-28); Claude Code 2.1.332 with claude-haiku-5-5 (45-run matrix, 2026-11-28)"
---

# .NET dependency-injection lifetimes

## 1. Purpose and scope

Improve decisions about **service lifetime, scope ownership and disposal** in
applications that use `Microsoft.Extensions.DependencyInjection`. The core
invariant is simple:

> A service must not depend on another service that is expected to live for a
> shorter time than it does.

Most lifetime bugs are violations of that invariant, or a missing scope where a
scoped unit of work is required.

## 2. When to use this skill

Use it when:

- The app fails at startup with `Cannot consume scoped service 'X' from
  singleton 'Y'` or a related scope-validation error.
- A singleton, hosted service or long-lived object injects a scoped service,
  `DbContext`, unit of work, connection or request-scoped state.
- A scoped service is resolved from the root `IServiceProvider` and effectively
  becomes a singleton.
- Disposal is unclear: a disposable is resolved from the container, created by
  `new`, registered as an instance, or captured by a longer-lived object.
- You are reviewing registrations, `Program.cs`, `Startup.cs`, hosted services or
  DI-related tests.
- You need a regression test that catches a lifetime defect.

Do **not** use it for:

- Choosing between the built-in container and Autofac, DryIoc, Lamar or another
  container, or migrating containers.
- Message-consumer reliability, retries, idempotency, outbox/inbox or broker
  semantics. Link to the relevant skill instead of stretching this one.
- General async, deadlock or thread-safety debugging not caused by lifetime or
  scope ownership.
- Upgrading a solution between .NET versions.
- Guessing at behavior of a framework version you have not checked.

## 3. Inspect before changing

Read enough of the application to avoid a speculative fix:

1. Target framework and SDK (`*.csproj`, `global.json`).
2. Composition root: `Program.cs`, `Startup.cs`, extension methods that call
   `AddSingleton`, `AddScoped`, `AddTransient`, `AddHostedService`,
   `AddDbContext`, `AddHttpClient`, `Configure<TOptions>`.
3. Constructors of the types involved. Follow the dependency chain, not just the
   failing descriptor.
4. Hosted services, `IHostedService` implementations, timers, queues and
   long-running loops.
5. Places that call `BuildServiceProvider`, `CreateScope`,
   `GetRequiredService`, `GetService` or inject `IServiceProvider`.
6. Disposal: `IDisposable`, `IAsyncDisposable`, `using`, `await using`, and any
   instance registered with `AddSingleton(instance)`.
7. Tests and host configuration: is scope validation enabled? Are tests building
   a reduced container that hides the defect?
8. Framework-specific registrations (EF Core, options, typed `HttpClient`) whose
   default lifetime is easy to misread.

If the repository conventions differ from this guidance, follow the conventions
unless they are demonstrably unsafe, and say why.

## 4. Invariants

1. **Lifetime direction:** singleton may depend on singleton; scoped may depend
   on scoped or singleton; transient may depend on any lifetime, subject to
   disposal. The reverse — a longer-lived service depending on a shorter-lived
   one — is a captive dependency.
2. **Hosted services are singletons.** `AddHostedService<T>()` registers `T` as
   a singleton `IHostedService`. Do not constructor-inject scoped services into
   it; create a scope per unit of work.
3. **The root provider is not a request scope.** Resolving a scoped service from
   the root provider promotes it to root lifetime. Scope validation exists to
   catch this.
4. **The container owns what it creates.** Do not dispose services injected into
   you. Instances you create with `new` or `ActivatorUtilities` are yours to
   dispose.
5. **Validation stays on.** Never “fix” a lifetime error by disabling
   `ValidateScopes` or `ValidateOnBuild`, and never remove the test that catches
   it.
6. **Scope lifetime equals unit-of-work lifetime.** A scope should live for one
   request, message, iteration or explicit operation — not for the process and
   not across unrelated work.
7. **Thread safety is separate.** A correct lifetime does not make a service
   thread-safe. Scoped services such as `DbContext` are not safe for concurrent
   use within one scope.

## 5. Workflow

1. **Reproduce with evidence.** Prefer a failing test or a startup error over
   reading alone. Enable scope validation in the test or Development host.
2. **Map the graph.** Write down registrations and constructor dependencies for
   the failing path. Identify the longest-lived consumer and the shortest-lived
   dependency.
3. **Choose the ownership boundary.** Decide whether the fix belongs in the
   consumer's lifetime, a scope/factory, or the dependency's lifetime. Prefer the
   smallest change that preserves intent.
4. **Implement.** Keep behavior. Do not silently change caching, ordering or
   concurrency semantics.
5. **Add or keep a regression test.** The test must fail before the fix and pass
   after it. Build the provider with `ValidateScopes = true` and, where
   practical, `ValidateOnBuild = true`.
6. **Verify.** Run build and the narrowest relevant tests; then run the broader
   suite if time and permissions allow.
7. **Report.** State root cause, the fix, alternatives considered, commands run,
   observed results, and checks not run.

## 6. Decision table

| Symptom | Likely cause | Preferred fix | Alternatives / cautions |
|---|---|---|---|
| `Cannot consume scoped service 'X' from singleton 'Y'` | Singleton captures scoped service | Make `Y` scoped if its state is per-request; otherwise create a scope per operation or use a factory | A factory that resolves `X` from the root provider is still captive |
| Scoped service resolved from root provider | Missing scope | Create a scope at the operation boundary and resolve from it | Do not inject the root `IServiceProvider` into a singleton and call it later |
| Hosted service needs `DbContext`/repository | Hosted service is a singleton | Inject `IServiceScopeFactory`, create a scope per iteration | Do not make a `DbContext` singleton; it is not thread-safe |
| Cache or singleton uses request data | Wrong lifetime or wrong state ownership | Keep cache singleton but store immutable data; resolve scoped data in a scope per refresh | Making the cache scoped changes hit rate; explain the trade-off |
| Disposable never disposed | Created with `new`, registered as instance, or captured by root | Let the container create it in the right scope; dispose scopes; use a factory for caller-owned instances | Do not dispose an injected dependency |
| Transient disposable memory growth | Transient disposables resolved from root are tracked until shutdown | Resolve in a scope; use a factory and dispose per use | Do not register a disposable as transient from the root |
| `IOptionsSnapshot<T>` in a singleton | Snapshot is scoped; singleton captures it | Use `IOptionsMonitor<T>` in a singleton, or make the consumer scoped | `IOptions<T>` is singleton; `IOptionsSnapshot<T>` is scoped |
| Works in Development, fails in Production (or vice versa) | Scope validation differs by environment | Make validation explicit in tests; do not rely on the host default | Fix the lifetime, not the environment check |

## 7. Hosted-service pattern

```csharp
public sealed class OutboxWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var store = scope.ServiceProvider.GetRequiredService<IOrderStore>();

            foreach (var order in await store.GetPendingAsync(stoppingToken))
            {
                await store.MarkProcessedAsync(order.Id, stoppingToken);
                logger.LogInformation("Processed {OrderId}", order.Id);
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
```

Rules:

- One scope per iteration or message group. Do not keep a scope for the process.
- Resolve all scoped dependencies from that scope, including nested ones.
- Dispose the scope (`await using` for async, `using` otherwise).
- Pass `CancellationToken` through and let cancellation end the loop.
- Do not run concurrent work on one scoped `DbContext`; create one scope per
  parallel unit of work.

## 8. Captive-dependency patterns

| Pattern | Correct? | Why |
|---|---|---|
| `AddSingleton<Cache>()` where `Cache` takes `DbContext` | No | Captures one scoped context for the process |
| `AddScoped<Cache>()` where `Cache` takes `DbContext` | Yes, if per-request caching is intended | Cache lifetime matches context |
| `AddSingleton<Cache>(sp => new Cache(sp.GetRequiredService<DbContext>()))` | No | Factory changes construction timing, not ownership |
| `AddSingleton<Cache>()` where `Cache` takes `IServiceScopeFactory` and creates a scope per refresh | Yes | Ownership is explicit; scope is disposed |
| `AddSingleton<Cache>()` where `Cache` takes immutable data or `IOptionsMonitor<T>` | Yes | No scoped capture |
| `AddHostedService<Worker>()` where `Worker` takes `IOrderStore` (scoped) | No | Hosted service is singleton |
| `AddHostedService<Worker>()` where `Worker` takes `IServiceScopeFactory` | Yes | Creates scopes explicitly |
| `AddScoped<Service>()` where `Service` takes a singleton | Yes | Shorter-lived may use longer-lived |

For a deep treatment, read
[`references/captive-dependencies.md`](references/captive-dependencies.md).

## 9. Disposal ownership

- Container-created singleton: disposed when the root container is disposed.
- Container-created scoped/transient: disposed when the creating scope is
  disposed; transient resolved from root is held until root disposal.
- Instance passed to `AddSingleton(instance)`: the container does **not** dispose
  it; the creator does.
- Object created with `new` or `ActivatorUtilities`: the creator owns disposal.
- Do not call `Dispose()` on a dependency you received through constructor
  injection. The container owns it.
- For caller-owned limited-lifetime disposables, use a factory, create outside
  the container and dispose with `using`/`await using`.

Read [`references/disposal-and-factories.md`](references/disposal-and-factories.md)
when disposal or factory ownership is part of the change.

## 10. Testing lifetimes

Prefer a narrow registration test over a slow integration test:

```csharp
[Fact]
public void Registration_has_no_captive_dependencies()
{
    var services = new ServiceCollection();
    services.AddLogging();
    services.AddReporting();

    using var provider = services.BuildServiceProvider(new ServiceProviderOptions
    {
        ValidateScopes = true,
        ValidateOnBuild = true,
    });

    Assert.NotNull(provider);
}
```

- `ValidateScopes` rejects scoped services resolved from the root and scoped
  dependencies of singletons.
- `ValidateOnBuild` validates all registrations at build time, so a defect fails
  even when the test never resolves that service.
- Test the registration extension, not a hand-built subset that omits the
  defect.
- Keep a behavior test so the fix does not “pass” by deleting functionality.
- Build a fresh provider per test; do not share a mutable container.

Read [`references/testing-lifetimes.md`](references/testing-lifetimes.md) for
WebApplicationFactory, fixture and false-positive guidance.

## 11. Common wrong fixes

| Wrong fix | Why it is wrong |
|---|---|
| Set `ValidateScopes = false` / remove validation | Hides the defect; the lifetime bug remains |
| Change the scoped service to singleton | Breaks isolation; `DbContext` is not thread-safe |
| Resolve the scoped service from root “just once” | Promotes it to process lifetime |
| Inject `IServiceProvider` and call `GetRequiredService` later | Service locator; scope is usually root |
| Dispose an injected dependency | Double disposal or use-after-dispose |
| Wrap everything in a new interface/factory “for testability” | Adds infrastructure without changing ownership |
| Add `try/catch` around startup validation | Defers the failure and obscures the cause |

If a fix requires more than a lifetime/ownership change, explain why the
simplest fix is insufficient.

## 12. Verification checklist

- [ ] The failing path is reproduced or the defect is evidenced from code.
- [ ] The dependency graph and the lifetime violation are named.
- [ ] The fix changes ownership or lifetime, not validation or tests.
- [ ] Scope lifetime matches one unit of work.
- [ ] Scopes are disposed (prefer `await using` for async work).
- [ ] Disposal ownership is clear and no injected service is disposed manually.
- [ ] `ValidateScopes` and `ValidateOnBuild` remain enabled where present.
- [ ] A regression test fails before and passes after the fix.
- [ ] Build and relevant tests were run; output is reported.
- [ ] Behavior, caching and concurrency semantics are unchanged or explained.
- [ ] Any check not run is disclosed with the reason.

Commands to adapt, not to run blindly:

```bash
dotnet build
dotnet test --filter "FullyQualifiedName~<TestClass>"
dotnet test
```

## 13. Reporting requirements

Follow the repository's rules for every skill:

1. Inspect the repository and follow its conventions unless demonstrably unsafe.
2. Identify missing context before high-impact architectural assumptions.
3. Explain important choices and alternatives briefly.
4. Prefer the smallest solution; justify added infrastructure or patterns.
5. Run relevant validation when tools and permissions allow.
6. Never claim a test, scan, deployment or review succeeded unless performed and
   observed.
7. Report checks not run and why.
8. Request approval before destructive, externally visible, costly or privileged
   actions.

For a review, use the repository finding format: location/evidence, problem,
production impact, recommended solution, alternatives, validation and unverified
assumptions. Do not report generic best practice as a defect without local
justification.

## 14. References and examples

Read only what the task needs:

- [`references/captive-dependencies.md`](references/captive-dependencies.md) —
  lifetimes, detection, EF Core, options, caches, factories.
- [`references/hosted-services-and-scopes.md`](references/hosted-services-and-scopes.md)
  — `BackgroundService`, scope-per-iteration, shutdown, parallel work.
- [`references/disposal-and-factories.md`](references/disposal-and-factories.md)
  — container-owned disposal, caller-owned factories, transient leaks.
- [`references/testing-lifetimes.md`](references/testing-lifetimes.md) — provider
  validation, regression tests, integration tests.
- [`references/dotnet-version-notes.md`](references/dotnet-version-notes.md) —
  supported versions and source dates.
- [`examples/README.md`](examples/README.md) — compiled before/after patterns
  with the SDK version used.

## 15. Version coverage and limitations

- Targets **.NET 10 LTS** and the built-in
  `Microsoft.Extensions.DependencyInjection` container. The examples and
  benchmark were built with SDK **10.0.404** on 2026-11-12.
- .NET 8 and .NET 9 are out of support according to Microsoft's support policy
  and are not covered by examples. The lifetime, scope and disposal rules in
  this skill are unchanged in those versions, so the guidance still applies to
  codebases that have not upgraded; version-specific claims do not.
- Third-party containers may have different validation, child-container and
  disposal behavior. Do not apply this guidance to them without checking their
  documentation.
- Behavior of `WebApplicationBuilder`, `Host.CreateDefaultBuilder` and
  environment-specific validation was checked against Microsoft Learn on
  2026-11-12; re-check before relying on it for another version.
- Two evaluations (VS Code Copilot Chat; Claude Code with Haiku, 2026-11-28)
  found no measurable correctness improvement over a no-skill baseline. The
  skill is `experimental`.

Sources: see
[`references/dotnet-version-notes.md`](references/dotnet-version-notes.md).
