# Transcript — session de5996f8-91e7-4c99-84cc-718d929b0ec4

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-27T19:09:46.942Z
- Updated: 2026-11-27T19:09:51.070Z
- Model requests: mai-code-2-flash ×2

## Turn 0 — user

Is it safe to resolve a scoped service inside a singleton factory delegate?

## Turn 0 — assistant

No.

A singleton factory can resolve a scoped service, but it then becomes a captive dependency:

- In the root provider, the scoped service is effectively promoted to singleton lifetime.
- With `ValidateScopes = true`, resolving it through the singleton factory typically fails or may be detected when validating the singleton graph.
- It can retain stale state and become inaccessible to concurrent request scopes.

For singleton consumers, prefer creating a scope when each operation starts:

```csharp
public sealed class Worker(IServiceScopeFactory scopeFactory)
{
    public void Process()
    {
        using var scope = scopeFactory.CreateScope();
        var scoped = scope.ServiceProvider.GetRequiredService<MyScopedService>();
        scoped.Execute();
    }
}
```

If the factory should create only a short-lived object for a caller-provided scope, inject `IServiceScopeFactory` or register the object in the appropriate scoped lifetime.
