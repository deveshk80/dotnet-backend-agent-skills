using Microsoft.Data.Sqlite;

namespace Storefront.Api;

public sealed record Product(long Id, string Name, double Price);

public sealed class ProductRepository(StoreDatabase db)
{
    public Product? GetById(int id)
    {
        using var connection = db.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Price FROM Products WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    public IReadOnlyList<Product> Search(string q)
    {
        using var connection = db.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Price FROM Products WHERE Name LIKE '%" + q + "%' ORDER BY Name";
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

public sealed class CustomerRepository(StoreDatabase db)
{
    public void Delete(int id)
    {
        using var connection = db.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Customers WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}
