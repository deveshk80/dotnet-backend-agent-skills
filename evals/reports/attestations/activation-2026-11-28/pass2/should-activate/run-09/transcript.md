# Transcript — session f7ca22fe-2832-42d4-b310-680403604bb1

- Workspace: `/private/tmp/p1-activation`
- Created: 2026-11-27T19:10:25.769Z
- Updated: 2026-11-27T19:10:28.449Z
- Model requests: mai-code-2-flash ×2

## Turn 0 — user

Who should dispose a service that the DI container created?

## Turn 0 — assistant

The DI container should dispose services it creates.

- **Singleton:** disposed when the root container/provider is disposed.
- **Scoped/transient:** disposed when their creating scope is disposed.
- **Instances registered with `AddSingleton(instance)`:** your code owns them; the container does not dispose them.
- **Objects created with `new` or `ActivatorUtilities`:** the creator owns disposal.

Do not call `Dispose()` on a service received through constructor injection.
