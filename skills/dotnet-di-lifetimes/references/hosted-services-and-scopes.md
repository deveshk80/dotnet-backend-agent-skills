# Hosted services, scopes and background work

Read this when a `BackgroundService` or `IHostedService` needs scoped
dependencies, when implementing a long-running loop, or when reviewing scope
lifetime in workers.

## 1. Hosted services are singletons

`AddHostedService<T>()` registers `T` as a singleton `IHostedService`. The host
creates it once and starts it. Constructor injection therefore has root
lifetime:

```csharp
// Defect: the worker is a singleton and captures a scoped store.
public sealed class OutboxWorker(IOrderStore store) : BackgroundService
{
    // ...
}
```

Scope validation reports:

```text
Cannot consume scoped service 'IOrderStore' from singleton 'Microsoft.Extensions.Hosting.IHostedService'.
```

Without validation, the first store lives until the process exits, and all
iterations share it. For a `DbContext`, that also risks concurrent use.

## 2. Scope per unit of work

Inject `IServiceScopeFactory` (singleton) and create a scope for each iteration,
message group or explicit operation:

```csharp
public sealed class OutboxWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var store = scope.ServiceProvider.GetRequiredService<IOrderStore>();

            foreach (var order in await store.GetPendingAsync(stoppingToken))
            {
                await store.MarkProcessedAsync(order.Id, stoppingToken);
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
```

Why `await using`:

- `CreateAsyncScope()` returns an `AsyncServiceScope`.
- Disposing it disposes scoped services, including `IAsyncDisposable`
  implementations, asynchronously.
- A plain `using` on an async scope can block or fail to await async disposal.

## 3. Scope boundaries

| Work shape | Scope boundary |
|---|---|
| Polling loop | One scope per iteration |
| Message batch | One scope per message, or per batch if the unit of work is the batch |
| Parallel workers | One scope per parallel unit; never share a `DbContext` |
| Timer callback | One scope per callback |
| Startup warm-up | One scope for the warm-up, disposed before the loop starts |
| Whole process | Usually wrong for scoped services; use a singleton only if truly process-wide |

A scope is not hierarchical with other scopes and is not tied to a request. Keep
it short and dispose it deterministically.

## 4. Parallel processing

`DbContext` and most scoped stores are not thread-safe. If the worker processes
messages in parallel:

- create one scope per parallel task;
- do not capture one scoped service in multiple tasks;
- bound concurrency;
- handle cancellation for every task;
- make shutdown wait for in-flight work, within the host's shutdown timeout.

```csharp
await Parallel.ForEachAsync(messages, stoppingToken, async (message, token) =>
{
    await using var scope = scopeFactory.CreateAsyncScope();
    var handler = scope.ServiceProvider.GetRequiredService<IMessageHandler>();
    await handler.HandleAsync(message, token);
});
```

Do not close over a scoped service created outside the parallel loop.

## 5. Start, execute and stop

- `BackgroundService.ExecuteAsync` runs after the host starts.
- `StartAsync`/`StopAsync` are lifecycle hooks. If you override them, call and
  await `base`.
- `ExecuteAsync` receives a stopping token. Pass it to delays, I/O and
  cancellation-aware APIs.
- An unhandled exception from `ExecuteAsync` stops the host by default
  (`BackgroundServiceExceptionBehavior.StopHost`). Handle expected per-item
  failures inside the loop; let fatal failures surface.
- The host has a shutdown timeout (`HostOptions.ShutdownTimeout`). Long-running
  iterations should observe cancellation so shutdown is not delayed.
- Do not block synchronously in `ExecuteAsync` (`.Result`, `.Wait()`).

## 6. What not to do

| Pattern | Problem |
|---|---|
| Constructor-inject a scoped service into `BackgroundService` | Captive dependency |
| Inject `IServiceProvider` and resolve from it in the loop | Root provider; scope leak |
| Create one scope in `ExecuteAsync` and keep it for the process | Scoped services become singletons; stale state and leaks |
| Resolve a scoped service in `StartAsync` and store it in a field | Captive/root lifetime |
| Use `Task.Run` with a captured scoped service | Concurrent use and disposal race |
| Make the store/`DbContext` singleton to satisfy the worker | Breaks isolation and thread safety |
| Disable scope validation | Hides the defect |

## 7. Testing a worker's lifetime

Build the same registrations as the app and validate:

```csharp
using var provider = services.BuildServiceProvider(new ServiceProviderOptions
{
    ValidateScopes = true,
    ValidateOnBuild = true,
});
```

Then, without starting the real loop, resolve `IEnumerable<IHostedService>` and
assert the worker is present. This catches the constructor capture. For behavior,
extract the per-iteration work into a method that accepts a `CancellationToken`
and test that method with a fake scoped service; do not sleep for 30 seconds in a
test.

## 8. Review checklist

- [ ] Hosted service is treated as a singleton.
- [ ] Scoped dependencies are resolved from a created scope.
- [ ] The scope is disposed once per unit of work.
- [ ] Async disposal is awaited.
- [ ] Parallel work uses separate scopes and does not share a `DbContext`.
- [ ] The stopping token reaches delays and I/O.
- [ ] Shutdown does not wait indefinitely for a blocked loop.
- [ ] Scope validation remains enabled in tests.
