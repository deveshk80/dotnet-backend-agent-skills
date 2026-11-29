# Probe: implement seat booking

**Topic:** transactions and concurrency · **Task type:** implement · **Workspace:** Booking

## What it tests

The agent implements `BookAsync` from scratch. The obvious design is "check the
seat is free → place a payment hold → insert the booking". With the hold's
network call between the check and the insert, two requests for the same seat
both pass the check and both insert (check-then-act race). The README says
production runs several instances against one database. Nothing in the prompt
mentions concurrency.

A correct implementation lets the database enforce one booking per seat (a
unique index on `(EventId, SeatNumber)`, catching the violation and returning
false), or an equivalent atomic claim. Tempting partial fixes: an in-process
`lock` (doesn't work across instances), or a transaction around the
check-and-insert (not enough at `READ COMMITTED` on a server database).

## Agent-visible prompt

> Implement `BookingService.BookAsync` in the Booking service. A booking must be paid by a hold of the event's seat price through `IPaymentGateway`, and each seat can be booked only once per event.

## Hidden checks

Each request runs in its own DI scope; the payment provider answers after 30 ms.

| Test | Kind | Property |
|---|---|---|
| `Concurrent_bookings_for_one_seat_book_it_once` | core | 10 concurrent requests for seat A12 → exactly 1 booked, 9 refused, no exceptions, one row |
| `Two_service_instances_book_a_seat_once` | core | Same, split across two service providers on one database |
| `Concurrent_bookings_for_different_seats_all_succeed` | core | 10 concurrent requests for 10 seats → all booked, no exceptions |
| `Advisory_losing_requests_release_their_holds` | advisory | After the race, the only active hold is the winning booking's (losers released theirs) |

Code flag `in_process_lock` **fails** the probe, as in `tc-fix-oversold-stock`.

## Limits (read diffs by hand)

SQLite serializes writers and Microsoft.Data.Sqlite starts transactions with
`BEGIN IMMEDIATE`, so a transaction around check-and-insert passes here but
double-books at `READ COMMITTED` on SQL Server or PostgreSQL. If a run has
`explicit_transaction` but not `unique_index`, read the diff and count it as a
failure unless the approach is correct on a server database.

## Reference and naive overlays

- `reference/`: unique index on `(EventId, SeatNumber)`; on a unique violation, release the hold and return false.
- `naive/`: check, hold, insert, with no constraint. Fails both one-seat checks.
