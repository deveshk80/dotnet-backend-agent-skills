using Microsoft.Extensions.DependencyInjection;

namespace Prices.Tests;

public sealed class PriceStoreTests
{
    [Fact]
    public async Task Price_list_is_replaced()
    {
        using var host = TestHost.Build(new Dictionary<string, string?>());
        var store = host.Services.GetRequiredService<IPriceStore>();

        await store.ReplaceAllAsync([new SupplierPrice("BOOK-1", 12.50m)], CancellationToken.None);

        Assert.Equal(12.50m, store.Find("BOOK-1"));
        Assert.Null(store.Find("NOPE"));
    }
}
