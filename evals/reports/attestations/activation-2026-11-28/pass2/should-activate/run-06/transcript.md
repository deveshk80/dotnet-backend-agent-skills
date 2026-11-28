# Transcript — session 5178e8f2-6053-4783-aeff-56938ebaf8e4

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-27T19:07:17.789Z
- Updated: 2026-11-27T19:07:20.865Z
- Model requests: gpt-6-luna ×3

## Turn 0 — user

We resolve a scoped service from the root provider and it is only disposed at shutdown.

## Turn 0 — assistant

That’s expected when resolving a scoped service from the **root provider**: it’s effectively held by the root and disposed only when the root provider shuts down.

Resolve it from a short-lived scope instead:

```csharp
await using var scope = serviceScopeFactory.CreateAsyncScope();
var service = scope.ServiceProvider.GetRequiredService<IMyService>();

await service.DoWorkAsync();
```

Create and dispose a scope for each request or unit of work. For a hosted service, use `IServiceScopeFactory` to create one per iteration. Keep `ValidateScopes` enabled so root-provider resolutions are caught. Don’t dispose the resolved service yourself; disposing the scope handles it.
