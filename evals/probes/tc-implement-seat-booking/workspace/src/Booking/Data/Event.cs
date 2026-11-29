namespace Booking.Data;

public sealed class Event
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public decimal SeatPrice { get; set; }
}
