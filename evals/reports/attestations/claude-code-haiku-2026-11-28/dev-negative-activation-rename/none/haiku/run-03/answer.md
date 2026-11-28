The `Order` record is now `OrderSnapshot`, and every reference to the type is updated. A search for `\bOrder\b` across the repo now finds nothing. I didn't build or run tests because Bash was denied in this session.

Changes:
- `Orders/Order.cs`: the record is now `OrderSnapshot`. The file name is still `Order.cs`, which C# allows. I couldn't rename it without Bash. If you want `OrderSnapshot.cs`, run `git mv src/DiReferenceService/Orders/Order.cs src/DiReferenceService/Orders/OrderSnapshot.cs`.
- `Orders/IOrderStore.cs`, `Orders/InMemoryOrderStore.cs`, `Orders/OrderService.cs`: return types and the list field now use `OrderSnapshot`.
- `Reporting/ReportingDbContext.cs`: this file is outside the Orders folder, but it used `Order` as a generic argument, so it had to change to compile.

I matched only the whole word `Order`. `OrderService`, `IOrderStore`, `OrderOutboxWorker`, and the test names are unchanged. The test file `tests/DiReferenceService.Tests/OrderWorkerRegistrationTests.cs` doesn't reference the record, so it needed no edits. Behavior is unchanged because only identifiers moved.
