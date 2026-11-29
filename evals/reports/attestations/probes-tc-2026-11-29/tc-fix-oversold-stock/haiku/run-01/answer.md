`ReserveAsync` can no longer reserve more than the available stock. The build succeeds and all 4 tests pass, including a new regression test for your scenario. I did not confirm the new test fails on the old code, because that check was denied.

**Cause:** The service read `Stock`, checked it in memory, then saved `Stock - quantity` with no guard. Concurrent requests, including requests hitting different instances of the service on the same database, could all pass the check before any of them wrote. That matches 9 accepted reservations against 5 units.

**Fix** (`src/Inventory/ReservationService.cs`):
- The stock check and decrement are now one conditional `UPDATE Products SET Stock = Stock - @q WHERE Id = @id AND Stock >= @q`. If zero rows change, the method returns `false`.
- The stock update and the reservation insert run in one transaction, so a failure can't leave stock decremented without a reservation.
- The policy check moved ahead of the write, so no external call happens while the write transaction is open. This is a behaviour change: the policy is now consulted for requests that would fail on stock, which it wasn't before.

**Test** (`tests/Inventory.Tests/ReservationServiceTests.cs`): `Concurrent_reservations_never_exceed_stock` fires 9 single-unit reservations at 5 units across 3 service instances sharing one database. It expects exactly 5 successes, stock at 0, and 5 reservation rows.

**Not done:**
- Changes are uncommitted. I didn't commit because you didn't ask for it.
- The 9 oversold reservations from yesterday are still in the data. Stock for SKU-1042 is likely already wrong, and someone needs to decide how to reconcile those orders.
- The fix relies on the database serialising writes, which SQLite does. Other databases should work with the same conditional update, but I haven't tested them.
