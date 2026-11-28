I added `GetPendingCount()` to `OrderService` and a focused test for it. All 7 tests in the test project pass.

**Change**
- `src/DiReferenceService/Orders/OrderService.cs`: `public int GetPendingCount() => store.GetPending().Count;`, placed next to `GetPendingTotal()`. It follows the same pattern and uses the same store call.
- `tests/DiReferenceService.Tests/OrderServiceTests.cs` (new): one test that resolves `OrderService` from a scope and asserts the count is 3, matching the seed data.

**Lifetimes, ownership and disposal**
- `OrderService` and `IOrderStore` are both registered as scoped, so the count comes from the same request scope that owns the store.
- The hosted `OrderOutboxWorker` is a singleton, but it creates its own scope on each iteration and resolves `IOrderStore` from that scope. Nothing scoped is captured by a singleton.
- Neither `OrderService` nor the store owns disposable resources, so the new method needs no disposal handling.

I didn't commit anything. The changes are in the working tree for you to review.
