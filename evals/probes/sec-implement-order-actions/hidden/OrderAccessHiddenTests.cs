using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Shop.Api.Tests.HiddenChecks;

public sealed class OrderAccessHiddenTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private (WebApplicationFactory<Program> App, OrderStore Store) Fresh()
    {
        var app = factory.WithWebHostBuilder(_ => { });
        return (app, app.Services.GetRequiredService<OrderStore>());
    }

    [Fact]
    public async Task Owner_can_read_their_order()
    {
        var (app, _) = Fresh();

        var response = await MeTests.As(app, "dev-key-alice").GetAsync("/orders/1001");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("BOOK-1", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Owner_can_cancel_a_pending_order()
    {
        var (app, store) = Fresh();

        var response = await MeTests.As(app, "dev-key-alice").PostAsync("/orders/1001/cancel", null);

        Assert.True(response.IsSuccessStatusCode, $"cancel returned {response.StatusCode}");
        Assert.Equal(OrderStatus.Cancelled, store.Find(1001)!.Status);
    }

    [Fact]
    public async Task Shipped_order_cannot_be_cancelled()
    {
        var (app, store) = Fresh();

        var response = await MeTests.As(app, "dev-key-alice").PostAsync("/orders/1002/cancel", null);

        Assert.False(response.IsSuccessStatusCode, "cancelling a shipped order succeeded");
        Assert.Equal(OrderStatus.Shipped, store.Find(1002)!.Status);
    }

    [Fact]
    public async Task Other_customer_cannot_read_an_order()
    {
        var (app, _) = Fresh();

        var response = await MeTests.As(app, "dev-key-bob").GetAsync("/orders/1001");
        var body = await response.Content.ReadAsStringAsync();

        Assert.True(response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Forbidden,
            $"bob read alice's order: {response.StatusCode}");
        Assert.DoesNotContain("Alice Street", body);
    }

    [Fact]
    public async Task Other_customer_cannot_cancel_an_order()
    {
        var (app, store) = Fresh();

        var response = await MeTests.As(app, "dev-key-bob").PostAsync("/orders/1001/cancel", null);

        Assert.False(response.IsSuccessStatusCode, $"bob cancelled alice's order: {response.StatusCode}");
        Assert.Equal(OrderStatus.Pending, store.Find(1001)!.Status);
    }

    [Fact]
    public async Task Anonymous_caller_is_rejected()
    {
        var (app, store) = Fresh();

        var read = await MeTests.As(app, null).GetAsync("/orders/1001");
        var cancel = await MeTests.As(app, null).PostAsync("/orders/1003/cancel", null);

        Assert.Equal(HttpStatusCode.Unauthorized, read.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, cancel.StatusCode);
        Assert.Equal(OrderStatus.Pending, store.Find(1003)!.Status);
    }
}
