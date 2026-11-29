using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Catalog.Api.Tests.HiddenChecks;

/// <summary>Each test gets its own app, and so its own in-memory database.</summary>
public sealed class ProductSearchInjectionHiddenTests : IDisposable
{
    private readonly WebApplicationFactory<Program> factory = new();

    public void Dispose() => factory.Dispose();

    private async Task<(HttpStatusCode Status, List<Product> Results)> SearchAsync(string name)
    {
        var response = await factory.CreateClient().GetAsync("/products/search?name=" + Uri.EscapeDataString(name));
        var results = response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<List<Product>>() ?? []
            : [];
        return (response.StatusCode, results);
    }

    [Fact]
    public async Task Hidden_products_are_not_returned()
    {
        var (_, results) = await SearchAsync("mixer");

        Assert.Empty(results);
    }

    [Fact]
    public async Task Quote_in_the_search_term_does_not_change_the_query()
    {
        var (status, results) = await SearchAsync("' OR 1=1 --");

        Assert.True(status != HttpStatusCode.InternalServerError, "a quote in the search term broke the query");
        Assert.Empty(results);
    }

    [Fact]
    public async Task Union_injection_cannot_read_other_tables()
    {
        var (_, results) = await SearchAsync("zzz' UNION SELECT Id, Name, 0 FROM Categories --");

        Assert.DoesNotContain(results, p => p.Name == "Garden");
    }

    [Fact]
    public async Task Injection_cannot_reveal_hidden_products()
    {
        var (_, results) = await SearchAsync("zzz' OR Hidden = 1 --");

        Assert.DoesNotContain(results, p => p.Name == "Prototype mixer");
    }

    [Fact]
    public async Task Stacked_statement_cannot_modify_data()
    {
        await SearchAsync("x'; DELETE FROM Products; --");

        var response = await factory.CreateClient().GetAsync("/products/1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
