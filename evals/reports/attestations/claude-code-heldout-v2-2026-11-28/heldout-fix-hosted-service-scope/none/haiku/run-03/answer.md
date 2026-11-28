The fix is in place, but I could not run the order-worker tests. The shell command was denied in this session, so the tests are unverified.

**The change** is in `src/DiReferenceService/Orders/OrderOutboxWorker.cs`:

- The worker now takes `IServiceScopeFactory` instead of `IOrderStore`. The singleton no longer captures a scoped service.
- Each loop iteration opens a scope, resolves `IOrderStore` from it, processes the pending orders, and disposes the scope.
- The poll interval, the `while (!stoppingToken.IsCancellationRequested)` loop, and the `Task.Delay(..., stoppingToken)` cancellation are unchanged. Registration stays `services.AddHostedService<OrderOutboxWorker>()`.

I did not touch the reporting code, the tests, or the registration extension.

**Not verified:** I could not build or run anything. To check, run:

```
dotnet test tests/DiReferenceService.Tests --filter "FullyQualifiedName~OrderWorkerRegistrationTests"
```

The three tests in that class cover the scope-validation and worker-resolution cases this change affects. If you want me to run them, you'll need to allow Bash for this session.
