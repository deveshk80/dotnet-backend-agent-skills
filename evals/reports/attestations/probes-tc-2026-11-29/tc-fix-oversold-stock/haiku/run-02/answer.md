The fix is in place and the suite passes (4/4). I could not confirm the new test fails on the original code: running that check was denied by the permission mode, so I stopped there and did not try another route.

**The bug:** `ReserveAsync` read `Stock`, checked it in C#, then saved `Stock - quantity`. With several instances sharing one database, two requests can read the same value and both succeed. That is how 9 reservations were accepted against 5 units.

**The fix** (`src/Inventory/ReservationService.cs`):
- The stock check and decrement are now one conditional statement: `UPDATE Products SET Stock = Stock - @q WHERE Id = @id AND Stock >= @q`, issued through `ExecuteUpdateAsync`. If it matches no row, the reservation is refused.
- The reservation insert and the decrement run in one transaction, so a failed insert rolls the stock back.
- The initial read is now only an existence check, so an unknown product still returns `false` early.
- I left the customer-policy call before the write, so it still runs for any request that gets past the existence check. Out-of-stock requests now also reach the policy call, which the old code skipped. If the policy is a remote HTTP call, that adds load on sold-out products; moving it after the stock check is an option if you want it.

**Test** (`tests/Inventory.Tests/ReservationServiceTests.cs`): `Concurrent_reservations_never_exceed_stock` seeds 5 units and fires 9 concurrent reservations across two service instances. It expects exactly 5 successes, stock at 0, and 5 reservation rows.

**Results:** `dotnet test Inventory.slnx` passes all 4 tests, including the new one.

**Not done:**
- I did not confirm the new test fails on the original code. To check, revert only `ReservationService.cs` and run the tests.
- I did not commit anything. Let me know if you want a commit made, and I'll use the attribution you specified.
