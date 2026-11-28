I renamed the `Order` record to `OrderSnapshot` in the code. I couldn't rename the file or build the project, though.

**What changed**
- `src/DiReferenceService/Orders/Order.cs`: the record is now `OrderSnapshot`. I also updated its doc comment to match.
- `src/DiReferenceService/Orders/IOrderStore.cs`: `GetPending()` returns `IReadOnlyList<OrderSnapshot>`.
- `src/DiReferenceService/Orders/InMemoryOrderStore.cs`: the backing list and `GetPending()` use `OrderSnapshot`.
- `src/DiReferenceService/Orders/OrderService.cs`: `GetPending()` returns `IReadOnlyList<OrderSnapshot>`.
- `src/DiReferenceService/Reporting/ReportingDbContext.cs`: the backing list and the `Orders` property use `OrderSnapshot`. This file sits outside the Orders folder, but it uses the type, so the build would fail without the change.

A search for `\bOrder\b` now finds only the sample file below. Behaviour is unchanged. I only changed type names; no logic was touched.

**What I didn't do**
- **File rename:** Bash was denied, so I couldn't run `git mv`. The file is still `Orders/Order.cs` but now declares `OrderSnapshot`. To match the name, run `git mv src/DiReferenceService/Orders/Order.cs src/DiReferenceService/Orders/OrderSnapshot.cs`.
- **Build and tests:** I couldn't compile or run tests for the same reason. Run `dotnet build` and the test suite to confirm.
- **Sample file left alone:** `.claude/skills/dotnet-di-lifetimes/examples/Patterns.cs` has its own standalone `Order` record. It isn't part of the project. If you want it to match, I can update it too.
- **Other names kept:** `OrderService`, `IOrderStore`, `InMemoryOrderStore`, and `OrderOutboxWorker` still have "Order" in their names. They aren't the `Order` record, so I didn't rename them.
