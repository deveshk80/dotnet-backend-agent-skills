I added `GetPendingCount()` to `OrderService` and a test for it. The full test project passes (7 of 7).

- **Method** (`src/DiReferenceService/Orders/OrderService.cs`): `public int GetPendingCount() => store.GetPending().Count;`. It follows the existing `GetPending()` and `GetPendingTotal()` pattern and returns the count from the store.
- **Test** (`tests/DiReferenceService.Tests/OrderWorkerRegistrationTests.cs`): `Order_service_pending_count_matches_pending_orders` resolves `OrderService` from a scope, the same way the neighbouring test does, and asserts the count is 3. That matches the seed data.

I added the test to the existing registration test file rather than creating a new one. I haven't committed anything.
