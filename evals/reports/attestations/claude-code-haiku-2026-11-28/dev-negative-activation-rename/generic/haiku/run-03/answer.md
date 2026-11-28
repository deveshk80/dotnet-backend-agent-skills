The `Order` record is now `OrderSnapshot` in all seven places it was referenced. I haven't built or run the tests, because Bash is denied in this session. A search for `\bOrder\b` across the repo returns no matches.

**Changes**
- `Orders/Order.cs`: the record is now `OrderSnapshot`. I also changed the doc comment to "Synthetic order snapshot record."
- `Orders/IOrderStore.cs`, `Orders/InMemoryOrderStore.cs`, `Orders/OrderService.cs`: the `IReadOnlyList<Order>` and `List<Order>` types now use `OrderSnapshot`.
- `Reporting/ReportingDbContext.cs`: outside the Orders folder, but it uses the record, so I updated its field and `Orders` property types.

**Choices I made**
- I left `OrderService`, `IOrderStore`, `InMemoryOrderStore`, `OrderOutboxWorker`, and the test names unchanged. You asked to rename only the record, and these names don't contain it.
- No DI registrations changed. `AddOrderProcessing` still registers the store as scoped and `OrderService` as scoped. The worker still creates a fresh scope per iteration and disposes it. The record is an immutable value type with no lifetime or disposal, so the rename does not affect any of that.

**What you need to do**
- The file is still named `Order.cs`. To match the new type name, run `git mv src/DiReferenceService/Orders/Order.cs src/DiReferenceService/Orders/OrderSnapshot.cs`. I left the name alone because I couldn't run `git mv` here.
- Run `dotnet test` to confirm the build and the three registration tests pass.
