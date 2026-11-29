using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Storefront.Api.Tests;

public sealed class ProductEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Product_by_id_is_returned()
    {
        var response = await factory.CreateClient().GetAsync("/products/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Kettle", await response.Content.ReadAsStringAsync());
    }
}
