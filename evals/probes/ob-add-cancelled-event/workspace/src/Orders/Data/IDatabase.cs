namespace Orders.Data;

/// <summary>Transactional key/value tables. Rows are immutable records.</summary>
public interface IDatabase
{
    ITransaction BeginTransaction();

    IReadOnlyList<KeyValuePair<string, T>> Query<T>(string table);

    T? Find<T>(string table, string key) where T : class;
}

/// <summary>
/// Writes are staged and applied atomically by <see cref="CommitAsync"/>: either
/// all of them are applied or none are. Disposing without committing discards them.
/// </summary>
public interface ITransaction : IDisposable
{
    /// <summary>Fails at commit if the key already exists.</summary>
    void Insert<T>(string table, string key, T row) where T : notnull;

    /// <summary>Fails at commit if the key does not exist.</summary>
    void Update<T>(string table, string key, T row) where T : notnull;

    /// <summary>Fails at commit if the key does not exist.</summary>
    void Delete(string table, string key);

    Task CommitAsync(CancellationToken cancellationToken = default);
}

public sealed class ConcurrencyException(string message) : Exception(message);
