When an order is cancelled, `CancelOrderAsync` now writes an `OrderCancelled` outbox row in the same transaction as the status change. The existing `OutboxDispatcher` then publishes it to the bus. I haven't built or run the tests: the shell was denied, so the changes are checked by reading only.

Changes:

- **`src/Orders/Order.cs`**: added `OrderCancelled(string OrderId, string Reason)`.
- **`src/Orders/OrderService.cs`**: `CancelOrderAsync` inserts the outbox row with type `OrderCancelled`, serialized with the same camelCase JSON options as `OrderPlaced`. The status update and the outbox insert commit atomically, so the event can't be lost or published for a cancel that didn't happen.
- **`tests/Orders.Tests/CancelOrderTests.cs`**: added a test that cancels an order twice and asserts exactly one `OrderCancelled` is published, containing the order id and the reason. I also added the `Microsoft.Extensions.Hosting` and `Orders.Messaging` usings the test needs.

Choices I made that you may want to change:

- A repeat cancel is a no-op, as the existing code already does, so it publishes no second event. Billing won't get a duplicate refund trigger.
- Cancelling an order that doesn't exist still throws `KeyNotFoundException` and publishes nothing.

Next step: run `dotnet test` in the repo to confirm the build and the new test. I haven't committed anything.
