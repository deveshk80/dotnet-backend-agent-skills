namespace Booking.Data;

public sealed class SeatBooking
{
    public int Id { get; set; }

    public int EventId { get; set; }

    /// <summary>For example "A12".</summary>
    public required string SeatNumber { get; set; }

    public required string CustomerId { get; set; }

    /// <summary>The payment hold that pays for this seat.</summary>
    public required string HoldId { get; set; }

    public DateTimeOffset BookedAt { get; set; }
}
