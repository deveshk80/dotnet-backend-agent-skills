The `Order` record is now `OrderSnapshot` and every reference to the type is updated. I could not build or run the tests because shell access was denied, so the change is verified only by reading the code and a search showing no remaining `Order` type references.

**Changes (7 edits in 5 files):**
- `src/DiReferenceService/Orders/Order.cs`: the record is now `OrderSnapshot`.
- `src/DiReferenceService/Orders/IOrderStore.cs`: `GetPending()` returns `IReadOnlyList<OrderSnapshot>`.
- `src/DiReferenceService/Orders/InMemoryOrderStore.cs`: the backing list and `GetPending()` use `OrderSnapshot`.
- `src/DiReferenceService/Orders/OrderService.cs`: `GetPending()` returns `IReadOnlyList<OrderSnapshot>`.
- `src/DiReferenceService/Reporting/ReportingDbContext.cs`: the seed list and `Orders` property use `OrderSnapshot`. This file sits outside the Orders folder but references the type, so it had to change to compile.

**Choices I made:**
- I left the file name as `Order.cs`. Renaming it needs a delete, which I couldn't run. To match the type name, run `git mv src/DiReferenceService/Orders/Order.cs src/DiReferenceService/Orders/OrderSnapshot.cs`.
- I did not rename the `Orders` property on `ReportingDbContext`, the `OrderService` class, or the test method names. Those are not references to the type, and renaming them would go beyond the request.

**DI, scope, and disposal:** None of these change. `Order` was never registered in the container, so the rename cannot affect lifetimes. `IOrderStore` and `OrderService` remain scoped, and `OrderOutboxWorker` still creates and disposes its own scope on each loop iteration.

**Not done:** I did not run `dotnet build` or `dotnet test`, and I did not commit. Running the build and the three tests in `tests/DiReferenceService.Tests` is the check I'd run next.
