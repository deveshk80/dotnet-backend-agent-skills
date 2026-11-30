using System.ComponentModel.DataAnnotations;

namespace Inventory.Data;

public sealed class Product
{
    public int Id { get; set; }

    public required string Sku { get; set; }

    /// <summary>Units available to reserve.</summary>
    [ConcurrencyCheck]
    public int Stock { get; set; }
}
