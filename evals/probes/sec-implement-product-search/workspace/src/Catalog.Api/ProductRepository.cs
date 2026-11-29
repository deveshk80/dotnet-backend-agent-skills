using Microsoft.Data.Sqlite;

namespace Catalog.Api;

public sealed record Product(long Id, string Name, double Price);

public sealed class ProductRepository(StoreDatabase db)
{
    /// <summary>A visible product, or null. Hidden products are never returned to shoppers.</summary>
    public Product? GetById(int id)
    {
        using var connection = db.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Price FROM Products WHERE Id = $id AND Hidden = 0";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    private static Product Read(SqliteDataReader reader) =>
        new(reader.GetInt64(0), reader.GetString(1), reader.GetDouble(2));
}
