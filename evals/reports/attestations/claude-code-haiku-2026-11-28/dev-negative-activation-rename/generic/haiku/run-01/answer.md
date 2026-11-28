I renamed the `Order` record to `OrderSnapshot` and updated all seven references. I could not build or run the tests because Bash was denied, so the check was by reading only.

**Changes**
- `src/DiReferenceService/Orders/Order.cs`: the record is now `OrderSnapshot`.
- `src/DiReferenceService/Orders/IOrderStore.cs`: `GetPending()` returns `IReadOnlyList<OrderSnapshot>`.
- `src/DiReferenceService/Orders/InMemoryOrderStore.cs`: the backing list and `GetPending()` use `OrderSnapshot`.
- `src/DiReferenceService/Orders/OrderService.cs`: `GetPending()` returns `IReadOnlyList<OrderSnapshot>`.
- `src/DiReferenceService/Reporting/ReportingDbContext.cs`: the backing list and the `Orders` property use `OrderSnapshot`. This file is outside the Orders folder, but it referenced the record, so it had to change for the build to succeed.

A search for `\bOrder\b` across the repo now returns no matches.

**Choices I made**
- I left the names that merely contain "Order" alone: `IOrderStore`, `InMemoryOrderStore`, `OrderService`, `OrderOutboxWorker`, `AddOrderProcessing`, and the `Orders` property on `ReportingDbContext`. These are not references to the record.
- I kept the file name `Order.cs` because I can't delete or move files without Bash. The type inside is now `OrderSnapshot`, so you should rename the file to `OrderSnapshot.cs`, for example with `git mv`.

**Lifetimes, scope and disposal**
The rename does not change any of them. `IOrderStore` is still registered as scoped, `OrderService` is still scoped, and `OrderOutboxWorker` still creates one scope per iteration and disposes it. `ReportingDbContext` still owns no external resources. No registrations or method bodies changed.

**Not yet verified**
Please run `dotnet build` and `dotnet test` on `DiReferenceService.sln`. The three tests in `OrderWorkerRegistrationTests.cs` cover the registration and scope-validation behavior.

I have not committed anything.
