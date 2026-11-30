I implemented `BookingService.BookAsync`, and `dotnet test` passes (7 of 7, including 4 new tests).

**How it works** (`src/Booking/BookingService.cs`):
1. It returns `false` for an unknown event or an already booked seat, without touching the card.
2. It holds the event's `SeatPrice`, then saves the booking with that hold ID.
3. If the save fails, it checks who has the seat:
   - **Another request got it:** it releases the new hold and returns `false`.
   - **Nobody has it:** it releases the hold and rethrows the error.
   - **Our booking was saved anyway:** it keeps the hold and returns `true`.

**Preventing double booking:** the service runs as several instances, so checking before saving isn't enough. I replaced the `EventId` index with a unique index on `(EventId, SeatNumber)`. A new test races five instances for one seat and ends with one booking and one active hold.

**Choices you might change**
- Seat numbers are converted to upper case, so `a12` and `A12` can't be sold separately.
- Cancellation is ignored once the hold call starts, so a disconnecting client can't leave a hold whose ID we never receive. This relies on the real gateway having its own timeout.

**Before deploying**
- **Existing databases won't get the unique index.** The app uses `EnsureCreated()`, which doesn't change an existing schema, and the repo has no migrations. Any existing database, including a local `booking.db`, needs the index added by hand or has to be recreated. Remove duplicate bookings first, including ones differing only in case, and upper-case the stored seat numbers.
- **Some failures can still leave an unused hold.** This happens if the process crashes between hold and save, if the database is unreachable for the follow-up check, if releasing fails, or if the hold call times out after the provider created it. If holds don't expire on the provider's side, add a cleanup job.

**Not handled**
- Seat numbers aren't validated, since there's no seat map. SQLite also doesn't enforce the 8-character limit.
- A declined card throws, so the endpoint returns a 500. It also returns 409 for an unknown event. You may want to map these to clearer responses in `Program.cs`.
