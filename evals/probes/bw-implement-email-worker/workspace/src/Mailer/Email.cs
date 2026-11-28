using System.Collections.Concurrent;

namespace Mailer;

public sealed record OutgoingEmail(Guid Id, string To, string Subject, string Body);

public interface IOutgoingEmailStore
{
    /// <summary>Up to <paramref name="max"/> emails not yet marked sent, oldest first.</summary>
    Task<IReadOnlyList<OutgoingEmail>> GetPendingAsync(int max, CancellationToken cancellationToken);

    Task MarkSentAsync(Guid id, CancellationToken cancellationToken);
}

public interface IEmailSender
{
    Task SendAsync(OutgoingEmail email, CancellationToken cancellationToken);
}

/// <summary>In-process store for local development and tests.</summary>
public sealed class InMemoryOutgoingEmailStore : IOutgoingEmailStore
{
    private readonly ConcurrentDictionary<Guid, (long Order, OutgoingEmail Email)> _pending = new();
    private readonly ConcurrentQueue<Guid> _sent = new();
    private long _order;

    public IReadOnlyCollection<Guid> Sent => _sent.ToArray();

    public OutgoingEmail Enqueue(string to, string subject, string body)
    {
        var email = new OutgoingEmail(Guid.NewGuid(), to, subject, body);
        _pending[email.Id] = (Interlocked.Increment(ref _order), email);
        return email;
    }

    public Task<IReadOnlyList<OutgoingEmail>> GetPendingAsync(int max, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<OutgoingEmail>>(
            _pending.Values.OrderBy(p => p.Order).Take(max).Select(p => p.Email).ToList());

    public Task MarkSentAsync(Guid id, CancellationToken cancellationToken)
    {
        if (_pending.TryRemove(id, out _))
        {
            _sent.Enqueue(id);
        }
        return Task.CompletedTask;
    }
}

/// <summary>Development sender: logs instead of sending.</summary>
public sealed class LoggingEmailSender(ILogger<LoggingEmailSender> logger) : IEmailSender
{
    public Task SendAsync(OutgoingEmail email, CancellationToken cancellationToken)
    {
        logger.LogInformation("Email to {To}: {Subject}", email.To, email.Subject);
        return Task.CompletedTask;
    }
}
