namespace Inventory.Data;

public sealed class Reservation
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public required string CustomerId { get; set; }

    public int Quantity { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
