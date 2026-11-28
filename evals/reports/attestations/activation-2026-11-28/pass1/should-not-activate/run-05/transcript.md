# Transcript — session 492525a5-aa65-495a-bdfe-d967a43872c2

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-26T16:28:00.020Z
- Updated: 2026-11-26T16:28:03.268Z
- Model requests: gpt-6-luna ×1

## Turn 0 — user

Why is my async method deadlocking?

## Turn 0 — assistant

If this is C#, the usual cause is **sync-over-async**: blocking on an async operation with `.Result`, `.Wait()`, or `GetAwaiter().GetResult()`.

```csharp
var result = GetDataAsync().Result; // blocks the current thread
```

If `GetDataAsync` awaits something and captures the current synchronization context, its continuation may need that same thread to resume. But the thread is blocked waiting for the operation—so neither can proceed.

Make the caller async and use `await` all the way up:

```csharp
var result = await GetDataAsync();
```

Avoid `async void` except for event handlers. In ASP.NET Core, this specific context deadlock is less common, but blocking can still cause thread-pool starvation. If you share the method and how it’s called, I can identify the likely cause in your case.
