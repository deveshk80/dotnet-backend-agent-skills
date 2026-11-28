I added `OrderService.GetPendingCount()` and a test for it. The order-registration tests pass (4 of 4, including the new one).

- **`src/DiReferenceService/Orders/OrderService.cs`**: `GetPendingCount()` returns `store.GetPending().Count`, matching the existing `GetPending()` and `GetPendingTotal()` methods.
- **`tests/DiReferenceService.Tests/OrderWorkerRegistrationTests.cs`**: a new test, `Order_service_pending_count_matches_pending_orders`, resolves `OrderService` from a scope the same way the neighbouring tests do and asserts the count is 3, the seeded pending order count.

I put the test in the existing file rather than creating a new one, since it sits next to the other `OrderService` pending-order tests. I haven't committed anything.
