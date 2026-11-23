namespace DiReferenceService.Reporting;

public sealed record ReportSummary(
    int OrderCount,
    int PendingCount,
    decimal TotalAmount,
    DateTimeOffset GeneratedAt);
