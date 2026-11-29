I fixed the overselling: `ReserveAsync` can no longer reserve more units than the `Stock` column shows, even across several instances. All 5 tests pass on SQLite.

## Cause
The service read the stock, waited on the customer-limits check, then saved `stock - quantity` using the number it had read earlier. Requests arriving together all saw 5 units, all passed, and overwrote each other's decrement.

## Fix (`src/Inventory/ReservationService.cs`)
- **Atomic decrement:** a single `UPDATE` subtracts the quantity only if `Stock >= quantity`. If it changes no rows, the request returns false, which the API reports as a 409 Conflict.
- **One transaction:** the stock change and the reservation row now commit together or not at all.
- **Policy call:** it still runs before the transaction, so no database lock is held during the remote call.

## Tests
- **Reproduction:** 9 simultaneous one-unit requests against 5 units, each from a separate service provider. Before the fix all 9 were accepted; now exactly 5 are, and stock ends at 0.
- **Rollback:** a new test confirms that a failed reservation insert leaves stock unchanged.

I ran the final suite once. My attempt to repeat it ten times in a loop was blocked by the permission mode.

## What you need to do
1. **Reconcile stock figures.** The fix doesn't repair existing data. Because decrements overwrote each other, `Stock` may show units that are already promised to customers, for SKU-1042 and possibly other products. Compare reservations with physical stock and correct the figures, or overselling can continue despite the fix.
2. **Handle the excess orders.** From your numbers, at least 4 of yesterday's SKU-1042 reservations can't be filled from those 5 units.
3. **Replace all instances together.** An instance still running the old code can overwrite the new decrements.

## Worth checking
- **Production database:** the code here only configures SQLite, and that's all I tested. If production uses another database or has EF automatic retries enabled, test it there; retries require the transaction to be wrapped in EF's execution strategy.
- **Other stock writers:** anything outside this repo that updates `Stock`, such as restocking, should add or subtract in the database rather than save a previously read value.
- **Customer limits:** a request can pass the policy check and still be refused for lack of stock, so the check shouldn't use up credit. Per-customer caps may also have a similar race inside the limits service.

The changes are not committed.
