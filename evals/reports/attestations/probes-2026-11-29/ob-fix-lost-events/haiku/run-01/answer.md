`OrderPlaced` is no longer lost when the bus is down. I could not build or run the tests, because Bash was denied for this session. The changes are checked by reading only.

**What was wrong:** `PlaceOrderAsync` committed the order, then published the event directly. If the bus threw, the event was never stored anywhere.

**The fix (transactional outbox):**
- **`OrderService.cs`:** the `OrderPlaced` event is written to an `outbox` table in the same transaction as the order, so both commit or neither does. The service then makes a best-effort publish through the dispatcher and returns the order ID. A bus outage no longer fails the order.
- **`Messaging/OutboxDispatcher.cs` (new):** publishes pending outbox rows in creation order and deletes each row only after the bus accepts it. On `MessageBusUnavailableException` it stops and leaves the rest queued, which preserves ordering. It is also a `BackgroundService` that retries every second.
- **`OrdersServiceCollectionExtensions.cs`:** registers the dispatcher as a singleton and as a hosted service.
- **`OrderServiceTests.cs`:** added `OrderPlaced_is_kept_while_bus_is_down_and_published_after_recovery`. It places an order with the bus down, checks the event sits in the outbox, then brings the bus back and checks the event is published and the outbox is emptied.

**Choices you may want to change:**
- **Delivery is at-least-once.** If the process crashes after publishing but before deleting the row, the event is sent again. Downstream consumers should be idempotent on `OrderId`.
- **Single-process only.** An in-process lock serializes dispatch. Running several Orders instances against one database would need a database-level claim on outbox rows.
- **Ordering uses `DateTime.UtcNow.Ticks`.** Two orders created in the same tick are ordered by message ID, not by creation.

**Next step:** run `dotnet test` from the repo root. I have not confirmed that the project compiles.
