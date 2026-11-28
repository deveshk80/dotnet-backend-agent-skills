using System.Collections.Concurrent;

namespace Notifications.Tests;

internal sealed class RecordingEmailSender : IEmailSender
{
    private readonly ConcurrentQueue<EmailMessage> _sent = new();

    /// <summary>Called before each send; throw from it to simulate a mail server failure.</summary>
    public Action<EmailMessage>? BeforeSend { get; set; }

    public IReadOnlyCollection<EmailMessage> Sent => _sent.ToArray();

    public Task SendAsync(EmailMessage email, CancellationToken cancellationToken)
    {
        BeforeSend?.Invoke(email);
        _sent.Enqueue(email);
        return Task.CompletedTask;
    }
}
