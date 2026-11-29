`BookingService.BookAsync` is implemented, but I haven't compiled or run the tests. Bash was denied in this session, so the code is checked by reading only.

**Changes**

- **`src/Booking/BookingService.cs`**: `BookAsync` now does the following:
  1. Loads the event. If it doesn't exist, returns `false`.
  2. Pre-checks whether the seat is already booked, and returns `false` without charging if it is.
  3. Calls `payments.HoldAsync` for the event's `SeatPrice`.
  4. Inserts the `SeatBooking` with the hold id and `clock.GetUtcNow()`.
  5. If the insert fails, releases the hold. If the failure is a `DbUpdateException` and the seat is now booked, it returns `false`. Otherwise it rethrows.
- **`src/Booking/Data/BookingDbContext.cs`**: replaced the non-unique `EventId` index with a unique index on `(EventId, SeatNumber)`. Several instances share one database, so only the database can reliably stop two bookings of the same seat. The pre-check alone would not.

**Decisions I made**

- The hold is released with `CancellationToken.None`, so a cancelled request doesn't leave money reserved.
- A declined card (`HoldAsync` throws) propagates as an exception, not `false`. The doc comment only lists "event missing" and "seat booked" as `false` cases. In `Program.cs` that becomes a 500, so you may want a distinct response for declines.

**Not verified / needs follow-up**

- Nothing was built or tested. Please run `dotnet test Booking.slnx --nologo`.
- The unique index only applies to new databases. `EnsureCreated` does not alter an existing schema, so a deployed database needs a migration or a manual index creation before the race protection takes effect.
- I did not commit anything.
