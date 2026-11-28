The worker now takes `IServiceScopeFactory` instead of `IOrderStore`. Each dispatch pass opens its own scope, resolves the store, and disposes the scope before the poll delay. I have not built or run the tests: the shell tool was denied in this session, so the change is verified by reading only.

**Cause:** `OrderOutboxWorker` is registered with `AddHostedService`, which makes it a singleton. Its constructor took `IOrderStore`, which `AddOrderProcessing` registers as scoped. A singleton cannot hold a scoped service, so the container rejects it at startup.

**Change** (`src/DiReferenceService/Orders/OrderOutboxWorker.cs`):
- The constructor takes `IServiceScopeFactory` in place of `IOrderStore`.
- The dispatch body moved into a private `DispatchPending()` method. It creates a scope, resolves `IOrderStore`, and processes pending orders. The `using` disposes the scope at the end of each pass, so the store never outlives it.
- `ExecuteAsync` keeps the same `while (!stoppingToken.IsCancellationRequested)` loop, the same `Task.Delay(options.Value.PollInterval, stoppingToken)`, and the same cancellation behaviour. The worker is still registered with `AddHostedService` in `OrderProcessingServiceCollectionExtensions.cs`, which I left unchanged.

Not changed: the reporting code and the tests.

**Still to do:** run `dotnet test DiReferenceService.sln --nologo` and confirm the three tests in `OrderWorkerRegistrationTests` pass. The first test builds with `ValidateOnBuild` and `ValidateScopes` enabled, so it is the one that would catch a remaining lifetime violation. If you can re-run the shell or run that command yourself, I can check the output.
