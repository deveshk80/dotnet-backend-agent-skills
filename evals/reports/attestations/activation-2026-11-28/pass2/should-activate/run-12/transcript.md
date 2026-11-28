# Transcript — session b5942221-d180-49c8-8666-18ecb586aa2a

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-27T19:13:18.694Z
- Updated: 2026-11-27T19:13:22.773Z
- Model requests: gpt-6-luna ×2

## Turn 0 — user

Our singleton holds an IOptionsSnapshot and throws at runtime. What lifetime should it use?

## Turn 0 — assistant

Keep the consumer singleton and replace `IOptionsSnapshot<T>` with `IOptionsMonitor<T>`. `IOptionsSnapshot<T>` is scoped, so a singleton cannot safely capture it. `IOptionsMonitor<T>` is singleton-compatible and exposes the current value (and change notifications).

If the service specifically needs a per-request snapshot, make the consumer scoped instead. Don’t register `IOptionsSnapshot<T>` as a singleton.
