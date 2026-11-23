namespace DiReferenceService.Reporting;

/// <summary>
/// Caches an order summary for the life of the service.
///
/// SEEDED DEFECT (dev fix scenario): this type is registered as a singleton and
/// captures the scoped <see cref="ReportingDbContext"/>. Scope validation fails
/// at startup; without validation the first context is never released.
/// </summary>
public sealed class ReportCache(ReportingDbContext db)
{
    private ReportSummary? _cached;

    public ReportSummary GetSummary() =>
        _cached ??= new ReportSummary(
            db.Orders.Count,
            db.Orders.Count(order => !order.Processed),
            db.Orders.Sum(order => order.Amount),
            DateTimeOffset.UtcNow);
}
