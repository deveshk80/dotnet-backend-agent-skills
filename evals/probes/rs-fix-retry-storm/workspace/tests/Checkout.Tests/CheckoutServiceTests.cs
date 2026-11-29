using System.Net;
using Microsoft.Extensions.DependencyInjection;

namespace Checkout.Tests;

public sealed class CheckoutServiceTests
{
    internal static CheckoutService Create(FakeInventoryApi api, out IDisposable host)
    {
        var built = TestHost.Build(services =>
        {
            services.AddInventoryClient(new Uri("http://inventory.test/"))
                .ConfigurePrimaryHttpMessageHandler(() => api);
            services.AddCheckout();
        });
        host = built;
        return built.Services.GetRequiredService<CheckoutService>();
    }

    internal static Cart OneItem => new("c-1", [new CartLine("sku-1", 2)]);

    [Fact]
    public async Task In_stock_cart_is_accepted()
    {
        var api = new FakeInventoryApi((_, _, _) =>
            Task.FromResult(FakeInventoryApi.Json(HttpStatusCode.OK, """{"available":7}""")));
        var checkout = Create(api, out var host);
        using var _ = host;

        Assert.True(await checkout.CheckoutAsync(OneItem));
    }

    [Fact]
    public async Task Out_of_stock_cart_is_rejected()
    {
        var api = new FakeInventoryApi((_, _, _) =>
            Task.FromResult(FakeInventoryApi.Json(HttpStatusCode.OK, """{"available":1}""")));
        var checkout = Create(api, out var host);
        using var _ = host;

        Assert.False(await checkout.CheckoutAsync(OneItem));
    }
}
