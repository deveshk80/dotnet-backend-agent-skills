using Booking.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Booking;

public sealed class BookingService(BookingDbContext db, IPaymentGateway payments, TimeProvider clock)
{
    /// <summary>
    /// Books <paramref name="seatNumber"/> at <paramref name="eventId"/> for <paramref name="customerId"/>,
    /// paid by a hold of the event's seat price. Returns false if the event doesn't exist or the seat is
    /// already booked.
    /// </summary>
    public async Task<bool> BookAsync(int eventId, string seatNumber, string customerId, CancellationToken cancellationToken = default)
    {
        var ev = await db.Events.AsNoTracking().SingleOrDefaultAsync(e => e.Id == eventId, cancellationToken);
        if (ev is null)
        {
            return false;
        }

        // Cheap early answer; the unique index below is what actually prevents double booking.
        if (await db.SeatBookings.AnyAsync(b => b.EventId == eventId && b.SeatNumber == seatNumber, cancellationToken))
        {
            return false;
        }

        var holdId = await payments.HoldAsync(customerId, ev.SeatPrice, cancellationToken);
        var booking = new SeatBooking
        {
            EventId = eventId,
            SeatNumber = seatNumber,
            CustomerId = customerId,
            HoldId = holdId,
            BookedAt = clock.GetUtcNow(),
        };
        db.SeatBookings.Add(booking);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteErrorCode: 19 }) // SQLITE_CONSTRAINT
        {
            // Another request booked the seat between our check and our insert.
            db.Entry(booking).State = EntityState.Detached;
            await payments.ReleaseAsync(holdId, CancellationToken.None);
            return false;
        }
        catch
        {
            await payments.ReleaseAsync(holdId, CancellationToken.None);
            throw;
        }
    }
}
