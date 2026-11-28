I added `GetPendingCount()` to `OrderService` and a test for it, but I have not built or run the tests. The shell tool was denied in this session, so I could only read and edit files.

**Changes**
- `src/DiReferenceService/Orders/OrderService.cs`: added `public int GetPendingCount() => store.GetPending().Count;`, placed next to `GetPendingTotal()`.
- `tests/DiReferenceService.Tests/OrderServiceTests.cs` (new): one test, `GetPendingCount_returns_number_of_pending_orders_in_scope`. It resolves `OrderService` from a scope and asserts the count is 3, matching the three seeded pending orders.

**Lifetime and disposal**
- `OrderService` is scoped and depends on the scoped `IOrderStore`. The new method only reads through that injected store. It holds no state and owns nothing to dispose, so it doesn't change any lifetime.
- The test follows the existing pattern: it creates its own scope and disposes it with `using`, and it uses `TestServiceProvider` with scope validation on.

**Not verified**
- I haven't compiled or run the test. Please run `dotnet test` on the solution. The new file is picked up automatically if the test project uses SDK-style globbing, which the existing tests suggest.
- I did not commit anything.
