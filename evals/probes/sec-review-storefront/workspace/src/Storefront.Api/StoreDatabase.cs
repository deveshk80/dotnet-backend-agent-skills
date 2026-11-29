using Microsoft.Data.Sqlite;

namespace Storefront.Api;

/// <summary>Shared in-memory SQLite database, seeded at startup.</summary>
public sealed class StoreDatabase : IDisposable
{
    private readonly SqliteConnection _keepAlive;

    public StoreDatabase()
    {
        ConnectionString = $"Data Source=storefront-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";
        _keepAlive = new SqliteConnection(ConnectionString);
        _keepAlive.Open();
        using var command = _keepAlive.CreateCommand();
        command.CommandText = """
            CREATE TABLE Products (Id INTEGER PRIMARY KEY, Name TEXT NOT NULL, Price REAL NOT NULL);
            CREATE TABLE Customers (Id INTEGER PRIMARY KEY, Email TEXT NOT NULL);
            INSERT INTO Products (Id, Name, Price) VALUES (1, 'Kettle', 24.99), (2, 'Toaster', 39.50), (3, 'Blender', 59.00);
            INSERT INTO Customers (Id, Email) VALUES (1, 'ana@example.com'), (2, 'li@example.com');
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
