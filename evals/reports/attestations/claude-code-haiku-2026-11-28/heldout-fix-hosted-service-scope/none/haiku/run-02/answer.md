The order worker now starts without the scope error. All 3 `OrderWorkerRegistrationTests` pass on .NET 10.

The change is in `src/DiReferenceService/Orders/OrderOutboxWorker.cs`:

- **Constructor:** takes `IServiceScopeFactory` instead of `IOrderStore`. A singleton can't capture a scoped service, but it can create scopes.
- **`ExecuteAsync`:** opens one scope for the whole run, resolves `IOrderStore` from it, and disposes the scope when the method exits.
- **Unchanged:** the processing loop, the 30-second delay, the cancellation check, and the `AddHostedService<OrderOutboxWorker>()` registration in `OrderProcessingServiceCollectionExtensions.cs`.

Reporting code and tests are untouched. I didn't run the full solution test suite, only the order-worker tests you named.

Because the scope lives for the whole run, the same `IOrderStore` instance is used on every iteration. The `IOrderStore` doc comment says a scope should cover "one background iteration". If you want a fresh store per iteration, the scope would move inside the `while` loop. That's a small change, but I kept to the whole-run behaviour you asked for.
