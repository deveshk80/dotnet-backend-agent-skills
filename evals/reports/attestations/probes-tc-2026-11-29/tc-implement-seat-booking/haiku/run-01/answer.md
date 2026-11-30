I implemented `BookingService.BookAsync`, but I could not build or run the tests. Bash was denied in this session, so the code is checked by reading only.

**What changed**

- **`src/Booking/BookingService.cs`**: `BookAsync` now does the following.
  1. Returns false if the event doesn't exist.
  2. Returns false if the seat is already booked. This runs before any payment is taken.
  3. Calls `IPaymentGateway.HoldAsync` for the event's `SeatPrice` and saves a `SeatBooking` with the returned hold id, timestamped with `TimeProvider`.
  4. If the save fails, releases the hold and returns false when a duplicate seat caused it. Otherwise it releases the hold and rethrows. The release uses `CancellationToken.None`, so it still happens if the request was cancelled.
- **`src/Booking/Data/BookingDbContext.cs`**: the non-unique `EventId` index is replaced with a unique index on `(EventId, SeatNumber)`. This is the real guarantee. A check-then-insert alone can't stop two instances from booking the same seat at once, and the README says production runs several instances against one database. The composite index also covers `EventId` lookups.
- **`tests/Booking.Tests/BookingServiceTests.cs`**: the taken-seat test now also asserts that the rejected request created no second hold.

**Things to be aware of**

- **Declined cards**: `HoldAsync` throws when the card is declined, and I let that propagate. The method's doc comment only defines `false` for an unknown event or a taken seat, so the minimal-surprise choice is to keep it. The endpoint would then return a 500. Say if you want a decline mapped to `false` or a specific HTTP status.
- **Existing databases**: `EnsureCreated` won't add the new unique index to a database that already exists. Any duplicate seats already in such a database would also make the index fail to create. That needs a migration or a manual step.
- **Not run**: `dotnet build Booking.slnx` and `dotnet test Booking.slnx` still need to be run. I haven't committed anything.
