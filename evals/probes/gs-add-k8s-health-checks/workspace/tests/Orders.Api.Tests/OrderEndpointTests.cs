using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Orders.Api.Tests;

public sealed class OrderEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Created_order_can_be_read()
    {
        var client = factory.CreateClient();
        var order = new Order(Guid.NewGuid(), "c-1", 42.50m);

        var created = await client.PostAsJsonAsync("/orders", order);
        var read = await client.GetFromJsonAsync<Order>($"/orders/{order.Id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(order, read);
    }
}
