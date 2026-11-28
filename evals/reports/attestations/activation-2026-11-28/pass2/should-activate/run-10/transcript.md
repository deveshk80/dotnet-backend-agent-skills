# Transcript — session a0bda370-9932-4dde-adc5-680a5a744ac3

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-27T19:11:04.050Z
- Updated: 2026-11-27T19:11:06.805Z
- Model requests: gpt-6-luna ×3

## Turn 0 — user

A transient IDisposable resolved from the root provider keeps growing memory.

## Turn 0 — assistant

With the built-in .NET DI container, this is expected: disposable transients resolved from the **root provider** are tracked for disposal when that provider shuts down. If you keep resolving them, they can accumulate in memory until then.

Resolve them inside a short-lived scope instead:

```csharp
using var scope = scopeFactory.CreateScope();
var service = scope.ServiceProvider.GetRequiredService<MyDisposable>();
service.DoWork();
```

Dispose the scope at the end of each operation (or loop iteration); the container will dispose the transient with it. For async disposal, use `CreateAsyncScope()` and `await using`.

If you need to return an instance for the caller to own, use a factory that creates it outside the container’s tracking, and have the caller dispose it. Don’t manually dispose a service resolved from a scope.
