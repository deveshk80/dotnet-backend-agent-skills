# Transcript — session 0c36070e-ebe2-4e1f-84a1-3689d5f52072

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-25T19:02:13.307Z
- Updated: 2026-11-25T19:02:18.211Z
- Model requests: gpt-6-luna ×4

## Turn 0 — user

We resolve a scoped service from the root provider and it is only disposed at shutdown.

## Turn 0 — assistant

That’s expected when using Microsoft’s built-in DI container: resolving a scoped service from the **root provider** effectively gives it root lifetime, so the root provider tracks and disposes it at shutdown.

Create and dispose a scope around each unit of work, then resolve from that scope:

```csharp
await using var scope = scopeFactory.CreateAsyncScope();
var service = scope.ServiceProvider.GetRequiredService<MyScopedService>();
await service.DoWorkAsync();
```

For synchronous services, use `using var scope = scopeFactory.CreateScope();`. In a hosted service, inject `IServiceScopeFactory` and create a scope per operation or iteration. Don’t make the scoped service a singleton to work around this; enable `ValidateScopes` to catch accidental root resolutions.

The repository’s [OutboxWorker example](/private/tmp/p1-activation/.github/skills/dotnet-di-lifetimes/examples/Patterns.cs:86) uses this pattern. I didn’t find application code here showing where your root resolution occurs, so I can’t point to the specific call site.
