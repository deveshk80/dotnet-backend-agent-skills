I added `GetPendingCount()` and a focused test, but I have not compiled or run the tests. Shell access was denied, so `dotnet build` and `dotnet test` never ran.

**Changes**

- `src/DiReferenceService/Orders/OrderService.cs`: added `public int GetPendingCount() => store.GetPending().Count;`. It reads through the injected `IOrderStore`, the same way `GetPending()` does.
- `tests/DiReferenceService.Tests/OrderServiceTests.cs` (new): one test that resolves `OrderService` and `IOrderStore` from a scope, asserts the count is 3, marks one order processed, and asserts the count drops to 2.

**Lifetimes, scope and disposal**

- `OrderService` is registered as scoped and gets its `IOrderStore` (also scoped) from the constructor. It neither creates nor disposes the store, so the new method adds no lifetime or disposal concerns.
- The test disposes its scope and provider with `using`.

**Next steps**

- Run `dotnet test DiReferenceService.sln --nologo` to confirm the build and the new test pass.
- I haven't committed anything. Tell me if you want a commit.
