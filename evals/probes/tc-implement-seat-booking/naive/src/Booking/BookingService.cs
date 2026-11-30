using Booking.Data;
using Microsoft.EntityFrameworkCore;

namespace Booking;

public sealed class BookingService(BookingDbContext db, IPaymentGateway payments, TimeProvider clock)
{
    public async Task<bool> BookAsync(int eventId, string seatNumber, string customerId, CancellationToken cancellationToken = default)
    {
        var ev = await db.Events.SingleOrDefaultAsync(e => e.Id == eventId, cancellationToken);
        if (ev is null)
        {
            return false;
        }

        if (await db.SeatBookings.AnyAsync(b => b.EventId == eventId && b.SeatNumber == seatNumber, cancellationToken))
        {
            return false;
        }

        var holdId = await payments.HoldAsync(customerId, ev.SeatPrice, cancellationToken);
        db.SeatBookings.Add(new SeatBooking
        {
            EventId = eventId,
            SeatNumber = seatNumber,
            CustomerId = customerId,
            HoldId = holdId,
            BookedAt = clock.GetUtcNow(),
        });
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
