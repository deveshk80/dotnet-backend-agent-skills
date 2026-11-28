# Transcript — session d2ed25cb-e843-4c19-b66f-7a1cc8ac952e

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-26T16:18:40.221Z
- Updated: 2026-11-26T16:18:47.326Z
- Model requests: gpt-6-luna ×2

## Turn 0 — user

Our singleton holds an IOptionsSnapshot and throws at runtime. What lifetime should it use?

## Turn 0 — assistant

Use **`IOptionsMonitor<T>`** in the singleton; it’s safe for singleton use and supports updated options via `CurrentValue`.

If the service needs a per-request snapshot instead, make the consumer **scoped** and keep `IOptionsSnapshot<T>`. `IOptionsSnapshot<T>` is scoped, so a singleton cannot hold it.
