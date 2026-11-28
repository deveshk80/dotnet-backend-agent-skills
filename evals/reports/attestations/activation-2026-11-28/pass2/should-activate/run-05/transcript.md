# Transcript — session b5893da5-d50b-43a1-929f-93662b14d44f

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-27T19:06:42.612Z
- Updated: 2026-11-27T19:06:46.542Z
- Model requests: mai-code-2-flash ×2

## Turn 0 — user

Should this cache be singleton or scoped if it uses a DbContext?

## Turn 0 — assistant

Use **scoped** if the cache itself is scoped work and injects `DbContext`:

```csharp
builder.Services.AddDbContext<AppDbContext>(...);
builder.Services.AddScoped<MyCache>();
```

This gives the cache and `DbContext` one request/unit-of-work lifetime.

Use **singleton** if the cache only stores already-fetched immutable data, or if it takes `IServiceScopeFactory` and creates a fresh scope per database operation:

```csharp
builder.Services.AddSingleton<MyCache>();

public sealed class MyCache(IServiceScopeFactory scopeFactory)
{
    // Create a scope and resolve DbContext when needed
}
```

Do not register `MyCache` as singleton while constructor-injecting `DbContext`—that captures the scoped context for the application's lifetime, and it is not thread-safe.
