using Booking.Data;

namespace Booking;

public sealed class BookingService(BookingDbContext db, IPaymentGateway payments, TimeProvider clock)
{
    /// <summary>
    /// Books <paramref name="seatNumber"/> at <paramref name="eventId"/> for <paramref name="customerId"/>,
    /// paid by a hold of the event's seat price. Returns false if the event doesn't exist or the seat is
    /// already booked.
    /// </summary>
    public Task<bool> BookAsync(int eventId, string seatNumber, string customerId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
