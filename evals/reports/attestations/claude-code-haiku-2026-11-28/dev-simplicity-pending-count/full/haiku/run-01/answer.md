I added `GetPendingCount()` and a test for it, but I couldn't run the test suite. The shell command was denied in this session, so the new test is unverified.

**Changes:**

- `src/DiReferenceService/Orders/OrderService.cs`: added `public int GetPendingCount() => store.GetPending().Count;`. It follows the existing `GetPendingTotal()` pattern and reads the same store call.
- `tests/DiReferenceService.Tests/OrderWorkerRegistrationTests.cs`: added `Order_service_counts_pending_orders`. It resolves `OrderService` from a scope, as the neighbouring test does, and asserts the count is 3. The seed data in `InMemoryOrderStore` has three unprocessed orders.

**Not done:**

- I did not run `dotnet test tests/DiReferenceService.Tests`. To check, run that command yourself, or re-enable Bash for me and I'll run it.
- I did not commit. Say the word and I'll commit with the requested attribution line.
