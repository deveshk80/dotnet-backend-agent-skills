namespace DiReferenceService.Orders;

/// <summary>
/// Settings for <see cref="OrderOutboxWorker"/>.
/// </summary>
public sealed class OrderOutboxOptions
{
    /// <summary>How long the worker waits between dispatch passes.</summary>
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(30);
}
