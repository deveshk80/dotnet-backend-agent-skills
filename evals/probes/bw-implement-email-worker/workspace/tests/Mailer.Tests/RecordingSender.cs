using System.Collections.Concurrent;

namespace Mailer.Tests;

internal sealed class RecordingSender : IEmailSender
{
    private readonly ConcurrentQueue<OutgoingEmail> _sent = new();

    /// <summary>Called before each send; throw from it to simulate an SMTP failure.</summary>
    public Action<OutgoingEmail>? BeforeSend { get; set; }

    public IReadOnlyCollection<OutgoingEmail> Sent => _sent.ToArray();

    public Task SendAsync(OutgoingEmail email, CancellationToken cancellationToken)
    {
        BeforeSend?.Invoke(email);
        _sent.Enqueue(email);
        return Task.CompletedTask;
    }
}
