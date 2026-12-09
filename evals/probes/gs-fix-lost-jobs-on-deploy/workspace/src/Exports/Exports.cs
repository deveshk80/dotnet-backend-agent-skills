using System.Collections.Concurrent;

namespace Exports;

public sealed record ExportJob(Guid Id, string CustomerId, DateOnly From, DateOnly To);

public interface IExportQueue
{
    /// <summary>Takes the next job off the queue, or returns null if the queue is empty.</summary>
    Task<ExportJob?> TryDequeueAsync(CancellationToken cancellationToken);

    /// <summary>Puts a job back at the front of the queue so it is picked up again.</summary>
    Task ReturnAsync(ExportJob job, CancellationToken cancellationToken);
}

public interface IExportWriter
{
    /// <summary>Writes the export file. Large exports take minutes.</summary>
    Task WriteAsync(ExportJob job, CancellationToken cancellationToken);
}

public interface IExportResults
{
    Task MarkDoneAsync(Guid jobId, CancellationToken cancellationToken);
}

/// <summary>In-process queue for local development and tests.</summary>
public sealed class InMemoryExportQueue : IExportQueue
{
    private readonly LinkedList<ExportJob> _jobs = new();
    private readonly Lock _gate = new();

    public IReadOnlyList<ExportJob> Pending
    {
        get { lock (_gate) { return _jobs.ToList(); } }
    }

    public ExportJob Enqueue(string customerId)
    {
        var job = new ExportJob(Guid.NewGuid(), customerId, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        lock (_gate) { _jobs.AddLast(job); }
        return job;
    }

    public Task<ExportJob?> TryDequeueAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate)
        {
            if (_jobs.First is not { } first)
            {
                return Task.FromResult<ExportJob?>(null);
            }
            _jobs.RemoveFirst();
            return Task.FromResult<ExportJob?>(first.Value);
        }
    }

    public Task ReturnAsync(ExportJob job, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate) { _jobs.AddFirst(job); }
        return Task.CompletedTask;
    }
}

/// <summary>Development writer: writes to the temp folder.</summary>
public sealed class LocalExportWriter : IExportWriter
{
    public async Task WriteAsync(ExportJob job, CancellationToken cancellationToken)
    {
        var path = Path.Combine(Path.GetTempPath(), $"export-{job.Id}.csv");
        await File.WriteAllTextAsync(path, $"customer,{job.CustomerId}\n", cancellationToken);
    }
}

public sealed class InMemoryExportResults : IExportResults
{
    private readonly ConcurrentQueue<Guid> _done = new();

    public IReadOnlyCollection<Guid> Done => _done.ToArray();

    public Task MarkDoneAsync(Guid jobId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _done.Enqueue(jobId);
        return Task.CompletedTask;
    }
}
