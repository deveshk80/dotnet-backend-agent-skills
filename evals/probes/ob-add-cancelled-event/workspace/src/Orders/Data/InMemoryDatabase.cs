namespace Orders.Data;

/// <summary>In-process database for local development and tests.</summary>
public sealed class InMemoryDatabase : IDatabase
{
    private readonly object _gate = new();
    private readonly Dictionary<string, Dictionary<string, object>> _tables = new();

    /// <summary>When set, the next commit fails without applying anything.</summary>
    public bool FailNextCommit { get; set; }

    public ITransaction BeginTransaction() => new Transaction(this);

    public IReadOnlyList<KeyValuePair<string, T>> Query<T>(string table)
    {
        lock (_gate)
        {
            return _tables.TryGetValue(table, out var rows)
                ? rows.Where(r => r.Value is T).Select(r => new KeyValuePair<string, T>(r.Key, (T)r.Value)).ToList()
                : [];
        }
    }

    public T? Find<T>(string table, string key) where T : class
    {
        lock (_gate)
        {
            return _tables.TryGetValue(table, out var rows) && rows.TryGetValue(key, out var row) ? row as T : null;
        }
    }

    private void Apply(IReadOnlyList<(char Op, string Table, string Key, object? Row)> writes)
    {
        lock (_gate)
        {
            if (FailNextCommit)
            {
                FailNextCommit = false;
                throw new InvalidOperationException("Database unavailable: commit failed.");
            }
            foreach (var (op, table, key, _) in writes)
            {
                var exists = _tables.TryGetValue(table, out var rows) && rows.ContainsKey(key);
                if (op == 'I' && exists)
                {
                    throw new ConcurrencyException($"{table}/{key} already exists.");
                }
                if (op != 'I' && !exists)
                {
                    throw new ConcurrencyException($"{table}/{key} does not exist.");
                }
            }
            foreach (var (op, table, key, row) in writes)
            {
                if (!_tables.TryGetValue(table, out var rows))
                {
                    _tables[table] = rows = new Dictionary<string, object>();
                }
                if (op == 'D')
                {
                    rows.Remove(key);
                }
                else
                {
                    rows[key] = row!;
                }
            }
        }
    }

    private sealed class Transaction(InMemoryDatabase db) : ITransaction
    {
        private readonly List<(char Op, string Table, string Key, object? Row)> _writes = [];
        private bool _done;

        public void Insert<T>(string table, string key, T row) where T : notnull => Stage('I', table, key, row);
        public void Update<T>(string table, string key, T row) where T : notnull => Stage('U', table, key, row);
        public void Delete(string table, string key) => Stage('D', table, key, null);

        public Task CommitAsync(CancellationToken cancellationToken = default)
        {
            ObjectDisposedException.ThrowIf(_done, this);
            _done = true;
            db.Apply(_writes);
            return Task.CompletedTask;
        }

        public void Dispose() => _done = true;

        private void Stage(char op, string table, string key, object? row)
        {
            ObjectDisposedException.ThrowIf(_done, this);
            _writes.Add((op, table, key, row));
        }
    }
}
