The order-worker fix is in and its three tests pass. The full solution still has 2 failing tests, both in the reporting code, which I was told not to touch.

**The fix** (`src/DiReferenceService/Orders/OrderOutboxWorker.cs`, the only file changed)

- The worker was a singleton hosted service that took `IOrderStore` (scoped) in its constructor. That is what the startup error was rejecting.
- It now takes `IServiceScopeFactory` instead. Each dispatch pass opens a scope, resolves `IOrderStore` from it, processes the pending orders, and disposes the scope at the end of the pass.
- The loop, the `PollInterval` delay, and the `stoppingToken` handling are unchanged, so shutdown behaves as before. The registration in `OrderProcessingServiceCollectionExtensions.cs` is also unchanged and it is still `AddHostedService<OrderOutboxWorker>()`.

**Verification**

- `dotnet test --filter OrderWorkerRegistrationTests`: 3 passed, 0 failed.
- Full solution `dotnet test DiReferenceService.sln`: 4 passed, 2 failed. Both failures are in `ReportingRegistrationTests`. The stack trace shows `ReportCache` (a singleton) consuming the scoped `ReportingDbContext`, which is the same lifetime bug in the reporting code. I did not change that code, per your instructions.
- I was trying to confirm the 2 reporting failures also occur on the untouched baseline. The shell command was denied by the permission mode, so I did not run that check. The stack trace points to `ReportCache`, which my change does not touch, so I expect they are pre-existing, but I have not confirmed it.

**Not done**

- I did not commit anything; the change is in the working tree only.
- The reporting lifetime bug needs a separate fix in `ReportCache` and its registration if you want the full suite green.
