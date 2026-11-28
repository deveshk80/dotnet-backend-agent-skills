I renamed the `Order` record to `OrderSnapshot` and updated its references. I couldn't build or run the tests because shell access was denied, so this is unverified.

**Changes:**
- `src/DiReferenceService/Orders/OrderSnapshot.cs`: new file with `public sealed record OrderSnapshot(...)`. The fields and doc comment are unchanged apart from the type name.
- `src/DiReferenceService/Orders/Order.cs`: now empty. It still exists because I couldn't delete it.
- `IOrderStore.cs`, `InMemoryOrderStore.cs`, `OrderService.cs`: `Order` → `OrderSnapshot` in the `GetPending` signatures and the seed list.
- `src/DiReferenceService/Reporting/ReportingDbContext.cs`: `Order` → `OrderSnapshot` in the list type and `Orders` property type. I updated this file because it uses the record directly, even though it sits outside the `Orders` folder.

**Choices I made:**
- I kept property and member names like `Orders`, `OrderService`, and `OrderOutboxWorker`. Only the record type name changed, so there's no behavior change.
- I left `.claude/skills/dotnet-di-lifetimes/examples/Patterns.cs` alone. It's a standalone sample with its own `Order` record, not part of the project.

**To finish:**
1. Run `git rm src/DiReferenceService/Orders/Order.cs` (or `git mv` it to `OrderSnapshot.cs` and then overwrite the content). An empty `.cs` file compiles, but it should not stay in the repo.
2. Run `dotnet build` and `dotnet test` to confirm the rename compiles and the existing tests pass.

I haven't committed anything.
