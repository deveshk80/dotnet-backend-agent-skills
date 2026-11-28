I added `GetPendingCount()` to `OrderService` and a test for it. The test project passes: 7 of 7, including the new test.

- **Implementation** (`src/DiReferenceService/Orders/OrderService.cs`): `GetPendingCount()` returns `store.GetPending().Count`. It goes through the same store call as `GetPending()` and `GetPendingTotal()`, so it counts only unprocessed orders.
- **Test** (`tests/DiReferenceService.Tests/OrderServiceTests.cs`, new file): one test resolves `OrderService` from a scope, as the existing order-service test does, and asserts the count is 3, matching the three seeded pending orders.

I didn't commit anything. The test is in its own file rather than in `OrderWorkerRegistrationTests.cs`, because that file is about hosted-service lifetime invariants.
