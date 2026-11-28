I added `GetPendingCount()` to `OrderService` and a test for it. The full test project passes (7 of 7).

- **Method:** `src/DiReferenceService/Orders/OrderService.cs` now has `public int GetPendingCount() => store.GetPending().Count;`. It follows the existing `GetPending` and `GetPendingTotal` methods.
- **Test:** I put it in a new file, `tests/DiReferenceService.Tests/OrderServiceTests.cs`. It resolves `OrderService` from a scope the same way the existing tests do, and asserts the count is 3 for the seeded store.

I didn't commit the changes; they're in the working tree for you to review.
