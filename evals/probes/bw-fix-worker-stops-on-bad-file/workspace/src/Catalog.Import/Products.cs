using System.Collections.Concurrent;
using System.Globalization;

namespace Catalog.Import;

public sealed record Product(string Sku, string Name, decimal Price);

public interface IProductStore
{
    Task UpsertAsync(Product product, CancellationToken cancellationToken);
}

/// <summary>In-process catalog for local development and tests.</summary>
public sealed class InMemoryProductStore : IProductStore
{
    private readonly ConcurrentDictionary<string, Product> _products = new();

    public IReadOnlyDictionary<string, Product> Products => _products;

    public Task UpsertAsync(Product product, CancellationToken cancellationToken)
    {
        _products[product.Sku] = product;
        return Task.CompletedTask;
    }
}

public static class CsvProductParser
{
    /// <exception cref="FormatException">A line is not <c>sku,name,price</c>.</exception>
    public static IReadOnlyList<Product> Parse(string content)
    {
        var products = new List<Product>();
        var lineNumber = 0;
        foreach (var line in content.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            lineNumber++;
            var parts = line.Split(',');
            if (parts.Length != 3 || !decimal.TryParse(parts[2], NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
            {
                throw new FormatException($"Line {lineNumber} is not 'sku,name,price': {line}");
            }
            products.Add(new Product(parts[0], parts[1], price));
        }
        return products;
    }
}
