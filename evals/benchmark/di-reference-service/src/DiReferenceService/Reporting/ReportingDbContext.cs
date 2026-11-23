using DiReferenceService.Orders;

namespace DiReferenceService.Reporting;

/// <summary>
/// Synthetic scoped unit of work. It stands in for an EF Core DbContext or a
/// database connection without taking a dependency on a real database.
/// </summary>
public sealed class ReportingDbContext : IDisposable
{
    private readonly List<Order> _orders =
    [
        new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "Synthetic Customer A", 120.50m, false),
        new(Guid.Parse("22222222-2222-2222-2222-222222222222"), "Synthetic Customer B", 80.00m, true),
        new(Guid.Parse("33333333-3333-3333-3333-333333333333"), "Synthetic Customer C", 45.25m, false),
    ];

    public IReadOnlyList<Order> Orders => _orders;

    public bool Disposed { get; private set; }

    public void Dispose() => Disposed = true;
}
