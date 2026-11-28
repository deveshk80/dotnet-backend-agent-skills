The `Order` record is now `OrderSnapshot` and every reference is updated, but the change is not finished. The shell was denied, so I could not run `git mv`, delete the old file, build, or run tests.

**Changes made:**
- `Orders/OrderSnapshot.cs` is new. It holds the renamed record, `public sealed record OrderSnapshot(...)`, with the same fields and doc comment.
- `Orders/Order.cs` is now empty. Its content moved to `OrderSnapshot.cs`.
- `Orders/IOrderStore.cs`, `Orders/InMemoryOrderStore.cs` and `Orders/OrderService.cs` now use `OrderSnapshot` in their signatures and fields.
- `Reporting/ReportingDbContext.cs` is outside the Orders folder, but it uses the record type, so I updated it too. Without that change the build would break.

I only renamed the bare `Order` identifier. `OrderService`, `IOrderStore`, `OrderOutboxWorker` and the other `Order*` names are unchanged. The lowercase doc-comment text "Synthetic order record" is also unchanged. Behavior is unchanged: the seed data, `GetPending`, `MarkProcessed` and the totals logic are the same.

**What you need to do:**
1. Remove the empty file and stage the rename: `git rm src/DiReferenceService/Orders/Order.cs && git add src/DiReferenceService/Orders/OrderSnapshot.cs`.
2. Run `dotnet build` and `dotnet test`. I did not run either.
3. Commit, if you want. Use the attribution line from the system reminder.
