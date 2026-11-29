`OrderPlaced` events are now kept while the message bus is unavailable and published once it's back. The solution builds and all 6 tests pass, including 3 new ones. I haven't committed the changes.

**The cause:** `PlaceOrderAsync` committed the order and then published the event. If publishing failed, the order was saved but nothing recorded that the event still had to be sent.

**The fix (transactional outbox):**
- **Saving:** `OrderService.cs` now writes the order and an `OutboxMessage` in one transaction, so both are saved or neither is.
- **Publishing:** the new `OutboxDispatcher` background service checks the outbox every second, publishes each pending message and deletes it after the bus accepts it. Failures are retried indefinitely.
- **Setup and docs:** `AddOrders()` registers the dispatcher, and the README describes the delivery guarantees.

The new tests cover recovery after a bus outage, a pending event being published by a new host, and a failed commit saving neither the order nor the event.

**Behaviour changes**
- `PlaceOrderAsync` now succeeds during a bus outage instead of throwing after the order was already saved.
- Events are published up to about a second after the order is placed, longer during an outage.
- The service must run as a started host, or nothing gets published.
- **Duplicates are possible**, for example if deleting a message fails after it was published, or if several instances run at once. Downstream services should ignore repeat `orderId`s; please check that they do.
- Event order isn't guaranteed.

**Before relying on this in production**
- **Durable storage:** the only database here is in memory, so pending events are lost if the process exits. The restart test reuses the same database object. A real `IDatabase` needs to persist the `outbox` table in the same transaction as orders.
- **Publish timeouts:** the dispatcher sends one message at a time, so a real bus client needs a timeout or one hung publish will stall the rest.
- **Earlier losses:** events already lost aren't recovered. Those orders would need a one-off backfill, based on the bus or downstream records of which ones arrived.
