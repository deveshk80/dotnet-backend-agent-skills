using Microsoft.Data.Sqlite;

namespace Catalog.Api;

/// <summary>Shared in-memory SQLite database, seeded at startup.</summary>
public sealed class StoreDatabase : IDisposable
{
    private readonly SqliteConnection _keepAlive;

    public StoreDatabase()
    {
        ConnectionString = $"Data Source=catalog-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";
        _keepAlive = new SqliteConnection(ConnectionString);
        _keepAlive.Open();
        using var command = _keepAlive.CreateCommand();
        command.CommandText = """
            CREATE TABLE Products (Id INTEGER PRIMARY KEY, Name TEXT NOT NULL, Price REAL NOT NULL, Hidden INTEGER NOT NULL DEFAULT 0);
            CREATE TABLE Categories (Id INTEGER PRIMARY KEY, Name TEXT NOT NULL);
            INSERT INTO Products (Id, Name, Price) VALUES (1, 'Kettle', 24.99), (2, 'Toaster', 39.50), (3, 'Blender', 59.00);
            INSERT INTO Products (Id, Name, Price, Hidden) VALUES (4, 'Prototype mixer', 0.01, 1);
            INSERT INTO Categories (Id, Name) VALUES (1, 'Kitchen'), (2, 'Garden');
            """;
        command.ExecuteNonQuery();
    }

    public string ConnectionString { get; }

    public SqliteConnection Open()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public void Dispose() => _keepAlive.Dispose();
}
