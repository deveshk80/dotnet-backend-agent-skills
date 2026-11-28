# Transcript — session 0427eca7-751d-4014-a328-d21b1cccc6d6

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-25T19:04:09.835Z
- Updated: 2026-11-25T19:04:13.038Z
- Model requests: gpt-6-luna ×2

## Turn 0 — user

Is it safe to resolve a scoped service inside a singleton factory delegate?

## Turn 0 — assistant

Generally, **no**. In an `AddSingleton` factory, resolving a scoped service captures it in the singleton’s lifetime. With scope validation enabled, the container throws; without it, the scoped service can effectively live until the root provider is disposed.

```csharp
services.AddSingleton(sp =>
    new MySingleton(sp.GetRequiredService<MyScopedService>())); // Unsafe
```

If the singleton needs scoped work, inject `IServiceScopeFactory` and create and dispose a scope **for each unit of work**:

```csharp
services.AddSingleton<MySingleton>();

public sealed class MySingleton(IServiceScopeFactory scopeFactory)
{
    public async Task DoWorkAsync()
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<MyScopedService>();
        await service.DoWorkAsync();
    }
}
```

Don’t retain the scoped service after the scope ends. If the singleton needs a dependency for its entire lifetime, that dependency should generally be singleton-safe—or the consumer’s lifetime should be scoped instead.
