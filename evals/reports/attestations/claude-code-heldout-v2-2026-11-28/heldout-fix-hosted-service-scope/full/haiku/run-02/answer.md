The outbox worker no longer captures the scoped store, and the three order-worker tests pass. The full suite still has two failures in the reporting tests, which I left alone as you asked.

**The fix** (`src/DiReferenceService/Orders/OrderOutboxWorker.cs`):
- The worker now takes `IServiceScopeFactory` instead of `IOrderStore`. It is still a `BackgroundService` registered with `AddHostedService`.
- Each dispatch pass opens a scope, resolves `IOrderStore` from it, dispatches the pending orders, and disposes the scope before the delay.
- The loop, the `PollInterval` delay (30s default), and the `stoppingToken` cancellation are unchanged, so shutdown behaves as before.

**Verification:**
- `dotnet test` with the `OrderWorkerRegistrationTests` filter: 3 passed, 0 failed.
- Full test project: 4 passed, 2 failed. Both failures are `ReportingRegistrationTests` and report the same kind of error: `ReportCache` (singleton) consumes the scoped `ReportingDbContext`. That is in the reporting code, which I did not change, and my diff touches only the worker file.
- I tried to confirm the two reporting failures also occur on the untouched baseline, but the permission system denied the command, so I have not verified that. The error text points at `ReportCache`, not the worker.

I did not commit anything. The only change in the working tree is `OrderOutboxWorker.cs`.
