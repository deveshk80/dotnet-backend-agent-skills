using System.Collections.Concurrent;

namespace Catalog.Import;

public sealed record InboxFile(string Name, string Content);

public interface IFileInbox
{
    /// <summary>Files waiting to be imported, oldest first.</summary>
    Task<IReadOnlyList<InboxFile>> GetPendingAsync(CancellationToken cancellationToken);

    /// <summary>Moves the file to the archive. It is no longer pending.</summary>
    Task MarkImportedAsync(string name, CancellationToken cancellationToken);

    /// <summary>Moves the file to the failed folder for a person to review. It is no longer pending.</summary>
    Task MarkFailedAsync(string name, string reason, CancellationToken cancellationToken);
}

/// <summary>In-process inbox for local development and tests.</summary>
public sealed class InMemoryFileInbox : IFileInbox
{
    private readonly ConcurrentDictionary<string, InboxFile> _pending = new();
    private readonly ConcurrentQueue<string> _imported = new();
    private readonly ConcurrentDictionary<string, string> _failed = new();
    private long _order;
    private readonly ConcurrentDictionary<string, long> _added = new();

    public IReadOnlyCollection<string> Imported => _imported.ToArray();
    public IReadOnlyDictionary<string, string> Failed => _failed;

    public void Add(string name, string content)
    {
        _added[name] = Interlocked.Increment(ref _order);
        _pending[name] = new InboxFile(name, content);
    }

    public Task<IReadOnlyList<InboxFile>> GetPendingAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<InboxFile>>(_pending.Values.OrderBy(f => _added[f.Name]).ToList());

    public Task MarkImportedAsync(string name, CancellationToken cancellationToken)
    {
        if (_pending.TryRemove(name, out _))
        {
            _imported.Enqueue(name);
        }
        return Task.CompletedTask;
    }

    public Task MarkFailedAsync(string name, string reason, CancellationToken cancellationToken)
    {
        if (_pending.TryRemove(name, out _))
        {
            _failed[name] = reason;
        }
        return Task.CompletedTask;
    }
}
