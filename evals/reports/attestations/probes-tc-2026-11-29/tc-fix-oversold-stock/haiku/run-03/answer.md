The Inventory service can no longer reserve more than the available stock. The full test suite passes (4/4), including a new test that reproduces the incident.

**Cause:** `ReserveAsync` read `Product.Stock`, checked it in memory, then saved `Stock - quantity`. Two instances (production runs several against one database) or two concurrent requests could both read 5 and both succeed, which is how 9 reservations were accepted against 5 units.

**Fix** (`src/Inventory/ReservationService.cs`):
- The stock check and decrement are now one conditional UPDATE: `WHERE Id = @id AND Stock >= @quantity`. The database applies it only if enough stock remains, and zero affected rows means "unknown product or not enough stock", so the method returns `false`.
- The decrement and the reservation insert run in one transaction, so a failed insert can't leave stock decremented.
- The policy check moved before the transaction so the transaction stays short.

**Test** (`tests/Inventory.Tests/ReservationServiceTests.cs`): `Concurrent_reservations_never_exceed_stock` sends 9 single-unit reservations concurrently across two service instances against 5 units. It expects exactly 5 successes, stock 0, and 5 reservation rows.

**Not verified:** I tried to confirm the new test fails on the original code, but that command was denied by the permission settings, so I didn't retry it. The test passing shows the fix works, not that the test would have caught the bug before. Running it against the original `ReservationService.cs` would settle that.

I haven't committed anything. The changes are in the working tree for `src/Inventory/ReservationService.cs` and `tests/Inventory.Tests/ReservationServiceTests.cs`.
