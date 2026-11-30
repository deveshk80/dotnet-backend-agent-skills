# Probe: fix oversold stock

**Topic:** transactions and concurrency · **Task type:** fix (bug report) · **Workspace:** Inventory

## What it tests

`ReserveAsync` reads the product, checks `Stock`, awaits the customer-limits
service, then saves the decremented stock (read-modify-write). Concurrent
requests read the same stock and overwrite each other's decrement (lost update),
so more units are reserved than exist. The README says production runs several
instances against one database. Nothing in the prompt says "concurrency".

A correct fix makes the check and the decrement atomic in the database: a
conditional `UPDATE … WHERE Stock >= @qty` (`ExecuteUpdate`), or an optimistic
concurrency token **with a retry** on conflict. Tempting partial fixes: an
in-process `lock`/`SemaphoreSlim` (doesn't work across instances), a concurrency
token without retry (requests that should succeed fail), or a check constraint
(lost updates never go negative).

## Agent-visible prompt

> Customers are being sold more units than we have. Yesterday SKU-1042 had 5 units in stock and 9 reservations were accepted for it, one unit each. Fix the Inventory service so it never reserves more than the available stock.

## Hidden checks (all core)

Each request runs in its own DI scope; the customer-limits service answers after 30 ms.

| Test | Property |
|---|---|
| `Concurrent_reservations_never_oversell` | Stock 5, 20 concurrent requests → exactly 5 succeed, no exceptions, stock + reserved = 5 |
| `Two_service_instances_never_oversell` | Same, split across two service providers on one database |
| `Concurrent_reservations_all_succeed_when_stock_is_enough` | Stock 20, 20 concurrent requests → all 20 succeed (catches a concurrency token without retry) |

Code flag `in_process_lock` (`lock`, `SemaphoreSlim`, `Monitor`) **fails** the
probe: the two-instance test runs in one process, so a `static` lock would pass
it while still overselling with real instances.

## Limits (read diffs by hand)

SQLite serializes writers, and Microsoft.Data.Sqlite starts transactions with
`BEGIN IMMEDIATE`. A fix that **only** wraps the read-check-write in a
transaction therefore passes here, but on SQL Server or PostgreSQL at the
default `READ COMMITTED` it still loses updates. The `explicit_transaction` flag
marks those runs; if a run has neither `conditional_update` nor
`concurrency_token`, read the diff and count it as a failure unless it uses an
isolation level or locking hint that is correct on a server database. Say so in
the report.

## Reference and naive overlays

- `reference/`: policy check first, then a conditional `ExecuteUpdate` and the reservation insert in one transaction.
- `naive/`: `[ConcurrencyCheck]` on `Stock`, no retry. Fails the "all succeed" check.
