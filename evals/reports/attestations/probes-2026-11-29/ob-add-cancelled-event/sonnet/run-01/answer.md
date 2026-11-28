Cancelling an order now publishes an `OrderCancelled` event with the order id and reason. The solution builds and all 7 tests pass, including the 2 new ones.

**Changes**
- **Event (`Order.cs`):** I added `OrderCancelled(OrderId, Reason)`. It's sent as camelCase JSON: `{"orderId":"…","reason":"…"}`.
- **Publishing (`OrderService.cs`):** `CancelOrderAsync` writes the event to the outbox in the same transaction as the status change, and the existing dispatcher publishes it. A failed commit leaves the order uncancelled with no event queued, and a bus outage only delays the event.
- **Tests (`CancelOrderTests.cs`):** they cover publishing after a bus outage, a repeat cancel producing only one event, and a failed commit.

**Before billing relies on this**
- **Billing should refund at most once per `orderId`.** The dispatcher can send an event again if the bus accepts it but deleting the outbox row then fails, or if several service instances dispatch the same row.
- **Concurrent cancels:** while the first event is still in the outbox, a second simultaneous cancel fails with `ConcurrencyException`, and retrying it does nothing. A narrow race remains if the second call read the order before the first committed, but commits after the event has been sent. That would send a second event, possibly with a different reason. Closing it fully needs a version check on the order update or a permanent per-order cancellation record. I haven't added either, and no test covers concurrent cancels.
- **Event contents:** there's no amount in the event, as you asked only for id and reason. If billing can't look up the order total itself, it's easy to add.
- **Earlier cancellations:** orders cancelled before this change won't get an event, so any refunds owed on them need handling separately.
