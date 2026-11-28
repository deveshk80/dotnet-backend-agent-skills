I added `GetPendingCount()` to `OrderService` and a test for it. The full test project passes (7 of 7).

- **Implementation** (`src/DiReferenceService/Orders/OrderService.cs`): `GetPendingCount()` returns `store.GetPending().Count` as an `int`. It follows the same pattern as `GetPending()` and `GetPendingTotal()`.
- **Test** (`tests/DiReferenceService.Tests/OrderWorkerRegistrationTests.cs`): `Order_service_pending_count_matches_pending_orders` builds an `OrderService` over `InMemoryOrderStore` and asserts the count is 3, matching the three seeded unprocessed orders.

I didn't commit anything. I put the test in `OrderWorkerRegistrationTests.cs` because that file already holds the existing `OrderService` test; a dedicated `OrderServiceTests.cs` would be a reasonable alternative if you prefer.
