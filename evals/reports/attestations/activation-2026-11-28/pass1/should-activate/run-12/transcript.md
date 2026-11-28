# Transcript — session 13744c1c-454e-4869-b2b8-392aa473a824

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-25T19:05:15.509Z
- Updated: 2026-11-25T19:05:18.710Z
- Model requests: gpt-6-luna ×4

## Turn 0 — user

A transient IDisposable resolved from the root provider keeps growing memory.

## Turn 0 — assistant

A disposable transient resolved from the **root provider** is retained for disposal when the root provider shuts down. In a long-running process, that can look like unbounded memory growth. `ValidateScopes` won’t catch this case.

Resolve it from a short-lived scope instead:

```csharp
await using var scope = scopeFactory.CreateAsyncScope();
var service = scope.ServiceProvider.GetRequiredService<MyDisposableTransient>();
await service.ExecuteAsync();
```

Dispose the scope at the end of each operation; it owns and disposes the service. If the object must be disposed sooner, use a factory that returns a caller-owned instance and dispose it with `using` or `await using`.

I didn’t find application code or registrations to change in the workspace—only the DI lifetime examples and guidance in [disposal-and-factories.md](/private/tmp/p1-activation/.github/skills/dotnet-di-lifetimes/references/disposal-and-factories.md).
