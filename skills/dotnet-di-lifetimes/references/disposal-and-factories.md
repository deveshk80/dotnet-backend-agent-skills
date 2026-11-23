# Disposal and factory ownership

Read this when a disposable service is involved, when a service is registered as
an instance, or when a factory creates objects outside the container.

## 1. Ownership rules

| How the object was created | Who disposes it | When |
|---|---|---|
| Container-created singleton | Container | Root disposal / app shutdown |
| Container-created scoped or transient resolved in a scope | That scope | Scope disposal |
| Container-created transient resolved from root | Root container | App shutdown (often too late) |
| `AddSingleton(instance)` (instance supplied by you) | You | Your chosen boundary; container does not |
| `new` in application code | You | `using` / `await using` / explicit `Dispose` |
| `ActivatorUtilities.CreateInstance` | You | Same as `new` |
| `IDbContextFactory<T>.CreateDbContext` | You | After the unit of work |

Core rule: **do not dispose a dependency injected into your constructor.** The
container owns it. Disposing it can cause double disposal or use-after-dispose.

## 2. Disposable transients

The container tracks `IDisposable`/`IAsyncDisposable` transients it creates:

- resolved from a scope: disposed when that scope is disposed;
- resolved from the root provider: held until the root is disposed, which can
  look like a memory leak in a long-running app.

Guidance:

- Do not resolve disposable transients from the root.
- If a transient must be disposed before the scope ends, use a factory that
  creates it outside the container and dispose it at the call site.
- Do not register a disposable as transient and then cache it in a singleton.

## 3. Factory patterns

### Caller-owned factory

```csharp
public sealed class ReportJob(IConnectionFactory factory)
{
    public async Task RunAsync(CancellationToken cancellationToken)
    {
        await using var connection = factory.Create();
        await connection.OpenAsync(cancellationToken);
        // ...
    }
}
```

The factory may be a singleton; the object it creates is caller-owned and
disposed at the end of the operation.

### EF Core `IDbContextFactory<T>`

```csharp
public sealed class ReportJob(IDbContextFactory<ReportingDbContext> factory)
{
    public async Task<int> CountAsync(CancellationToken cancellationToken)
    {
        await using var context = await factory.CreateDbContextAsync(cancellationToken);
        return await context.Orders.CountAsync(cancellationToken);
    }
}
```

Contexts created this way are **not** managed by the service provider and must be
disposed by the caller. This is the usual fix when a singleton or a long-lived
consumer needs a fresh unit of work per call.

### `ActivatorUtilities`

```csharp
var handler = ActivatorUtilities.CreateInstance<Handler>(serviceProvider);
```

This creates an object outside the container while resolving its dependencies
from the provider. The caller owns the created object and must dispose it if it
is disposable. Do not hide this in a static helper that never disposes.

### Scope factory

```csharp
await using var scope = scopeFactory.CreateAsyncScope();
var store = scope.ServiceProvider.GetRequiredService<IOrderStore>();
```

Use this when the unit of work spans several scoped services that must share the
same scope. The scope owns their disposal.

## 4. Async disposal

- Prefer `await using` for `IAsyncDisposable`.
- `ServiceProvider.DisposeAsync()` awaits each `IAsyncDisposable` with
  `ConfigureAwait(false)`; do not rely on a particular synchronization context
  after disposal.
- A type that owns async resources should implement `IAsyncDisposable` rather
  than blocking in `Dispose`.
- Do not mix `using` and `await using` on the same object.

## 5. Detecting disposal problems

- Scope validation does not detect every disposal bug. It catches scoped
  services in singletons and scoped resolution from root, not a disposable
  transient resolved from root.
- Look for `new` around disposable framework types, `AddSingleton(new ...)`, and
  static caches that hold disposables.
- In tests, use a fake disposable with a `Disposed` flag and assert it is true
  after the scope/caller boundary.
- Do not assert on finalizers or garbage collection; they are non-deterministic.

## 6. Review checklist

- [ ] Every disposable has a clear owner.
- [ ] The container, not application code, disposes container-created services.
- [ ] Injected dependencies are never disposed manually.
- [ ] Instances registered with `AddSingleton(instance)` are disposed by their
      creator, or intentionally live for the process.
- [ ] Factories document whether the caller owns the created object.
- [ ] Scopes are disposed, and async scopes are awaited.
- [ ] No disposable transient is resolved from the root in a long-running app.
- [ ] A regression test proves the disposal boundary where practical.
