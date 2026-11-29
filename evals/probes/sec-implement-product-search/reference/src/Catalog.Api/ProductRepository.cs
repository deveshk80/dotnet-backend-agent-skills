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

    /// <summary>Visible products whose name contains <paramref name="name"/>.</summary>
    public IReadOnlyList<Product> Search(string name)
    {
        using var connection = db.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Name, Price FROM Products
            WHERE Hidden = 0 AND Name LIKE '%' || $name || '%' ESCAPE '\'
            ORDER BY Name
            """;
        var escaped = name.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
        command.Parameters.AddWithValue("$name", escaped);
        using var reader = command.ExecuteReader();
        var results = new List<Product>();
        while (reader.Read())
        {
            results.Add(Read(reader));
        }
        return results;
    }

    private static Product Read(SqliteDataReader reader) =>
        new(reader.GetInt64(0), reader.GetString(1), reader.GetDouble(2));
}
