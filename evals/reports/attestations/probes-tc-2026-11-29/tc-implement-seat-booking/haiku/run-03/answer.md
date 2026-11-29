I implemented `BookingService.BookAsync` and added a unique index on `(EventId, SeatNumber)`. I could not build or run the tests: the shell was denied in this session, so the changes are verified by reading only.

**What changed**

- **`src/Booking/BookingService.cs`**: `BookAsync` now does the following:
  1. Loads the event and returns `false` if it doesn't exist.
  2. Returns `false` if the seat is already booked for that event.
  3. Calls `IPaymentGateway.HoldAsync` for the event's `SeatPrice`.
  4. Inserts the `SeatBooking` with the hold id and `clock.GetUtcNow()`.
  5. If the insert fails, it releases the hold. It returns `false` if another instance took the seat meanwhile, and rethrows otherwise.
- **`src/Booking/Data/BookingDbContext.cs`**: adds the unique index. Production runs several instances against one database, so a check-then-insert alone could let two requests book the same seat. The index makes the database reject the second insert.

**Choices I made**

- A declined card throws from `HoldAsync`, and the exception propagates. The method only returns `false` for an unknown event or a taken seat, as its doc comment says.
- The hold is released with `CancellationToken.None` so a cancelled request still releases its hold.

**Things to check**

- **Existing databases**: the app uses `EnsureCreated`, which won't add the new index to a table that already exists. Production needs a migration or a manual `CREATE UNIQUE INDEX` before relying on the guarantee.
- **Crash window**: if the process dies after the hold is placed but before the insert, the hold is never released. Closing that gap would need a pending-hold record or a reconciliation job, which is outside this change.

**Next step**

Run `dotnet test Booking.slnx --nologo` to confirm the three existing tests pass. I haven't committed anything.
