The rename is mostly done, but `Order.cs` is still on disk, and I couldn't remove it.

Bash was denied in this session, so I couldn't run `git mv` or `sed`. I made the changes with the edit tools instead:

- **New file:** `src/DiReferenceService/Orders/OrderSnapshot.cs` declares `public sealed record OrderSnapshot(...)`, with the same doc comment and members.
- **Updated references:**
  - `Orders/IOrderStore.cs`: `GetPending()` returns `IReadOnlyList<OrderSnapshot>`.
  - `Orders/InMemoryOrderStore.cs`: the `_orders` field and `GetPending()` use `OrderSnapshot`.
  - `Orders/OrderService.cs`: `GetPending()` returns `IReadOnlyList<OrderSnapshot>`.
  - `Reporting/ReportingDbContext.cs`: the `_orders` field and the `Orders` property type use `OrderSnapshot`. This file sits outside the Orders folder, but it references the record type, so it had to change for the build to compile.

A search of `src/` now finds only the old `Order.cs`.

**What you need to do:**
1. Delete the old file: `git rm src/DiReferenceService/Orders/Order.cs`. Until you do, it still declares `Order`, so the project compiles but the rename is incomplete.
2. Build and run the tests. I haven't compiled or run them, and the Bash denial stopped me from doing so.

I left the `Orders` property name and the `_orders` field names unchanged, since only the record type was renamed. The test file `tests/DiReferenceService.Tests/OrderWorkerRegistrationTests.cs` doesn't mention the `Order` type, so I didn't change it.
