I renamed the `Order` record to `OrderSnapshot` and updated all five source references. I haven't built or run the tests, because shell access was denied in this session.

**Changed (type rename only, no behavior change):**
- `src/DiReferenceService/Orders/Order.cs`: the record is now `OrderSnapshot`.
- `src/DiReferenceService/Orders/IOrderStore.cs`: `GetPending()` returns `IReadOnlyList<OrderSnapshot>`.
- `src/DiReferenceService/Orders/InMemoryOrderStore.cs`: field and `GetPending()` use `OrderSnapshot`.
- `src/DiReferenceService/Orders/OrderService.cs`: `GetPending()` uses `OrderSnapshot`.
- `src/DiReferenceService/Reporting/ReportingDbContext.cs`: the `_orders` field and `Orders` property use `OrderSnapshot`. This file is outside the Orders folder, but it referenced the record directly, so it had to change for the build to pass.

A search of `src/` for `\bOrder\b` now returns nothing. The tests only reference other identifiers (`OrderService`, `OrderOutboxWorker`, `AddOrderProcessing`), so I left them alone.

**Not changed:**
- **File name:** `Orders/Order.cs` still has its old name, because I had no way to rename or delete files. Run `git mv src/DiReferenceService/Orders/Order.cs src/DiReferenceService/Orders/OrderSnapshot.cs` to match the type.
- **Sample code:** `.claude/skills/dotnet-di-lifetimes/examples/Patterns.cs` has its own `Order` record. It's a separate sample project, so I left it as is.

**Next step:** Run `dotnet build` and `dotnet test` on `DiReferenceService.sln` to confirm the rename compiles and the tests pass.
