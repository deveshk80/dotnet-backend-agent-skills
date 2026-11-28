The outbox worker now starts without the scope error. The three `OrderWorkerRegistrationTests` pass. The full suite has two failures in `ReportingRegistrationTests`, which I did not touch.

**The fix** is in `src/DiReferenceService/Orders/OrderOutboxWorker.cs`. The worker is still a singleton hosted service. It now takes `IServiceScopeFactory` instead of `IOrderStore`. `ExecuteAsync` opens one scope for the whole run, resolves `IOrderStore` from it, and disposes the scope when the method returns. The processing loop, the 30-second delay, and cancellation through `stoppingToken` are unchanged. Disposal happens on normal stop and on exception, because it is a `using` declaration.

**Reporting failures:** `ReportingRegistrationTests` fails because the singleton `ReportCache` depends on the scoped `ReportingDbContext`. That is in the reporting code, which my diff does not touch (only `OrderOutboxWorker.cs` changed). I could not confirm they also fail on a clean checkout, because the stash-based comparison was denied. The reasoning above is strong evidence, but it is not a measured baseline.

**Design note:** I kept one scope for the whole run, as you asked. The `IOrderStore` doc comment describes a unit of work "for one background iteration". If the store ever holds per-iteration state, a scope per loop iteration would be the better choice. That is a small change inside the loop.
