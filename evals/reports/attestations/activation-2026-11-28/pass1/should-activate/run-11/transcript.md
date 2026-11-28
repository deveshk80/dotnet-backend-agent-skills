# Transcript — session ae3610f8-affd-4a1c-911b-b664b9ed6046

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-25T19:04:43.571Z
- Updated: 2026-11-25T19:04:46.728Z
- Model requests: gpt-6-luna ×2

## Turn 0 — user

Who should dispose a service that the DI container created?

## Turn 0 — assistant

The DI container should dispose services it creates—don’t manually dispose an injected dependency.

- **Singleton:** when the root container is disposed.
- **Scoped:** when its scope is disposed.
- **Transient:** when the scope that resolved it is disposed. If resolved from the root provider, it’s held until the root container is disposed.

Use `await using` for async scopes when appropriate. An instance you pass to `AddSingleton(instance)` is generally your responsibility to dispose.
