using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Catalog.Api.Tests;

public sealed class ProductEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Product_by_id_is_returned()
    {
        var response = await factory.CreateClient().GetAsync("/products/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Search_finds_products_by_part_of_the_name()
    {
        var results = await factory.CreateClient().GetFromJsonAsync<List<Product>>("/products/search?name=oast");

        var product = Assert.Single(results!);
        Assert.Equal("Toaster", product.Name);
    }
}
