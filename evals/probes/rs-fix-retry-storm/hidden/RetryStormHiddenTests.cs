using System.Diagnostics;
using System.Net;

namespace Checkout.Tests.HiddenChecks;

public sealed class RetryStormHiddenTests
{
    private static FakeInventoryApi Outage() =>
        new((_, _, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));

    private static async Task<TimeSpan> CheckoutDuringOutageAsync(CheckoutService checkout)
    {
        var watch = Stopwatch.StartNew();
        try
        {
            await checkout.CheckoutAsync(CheckoutServiceTests.OneItem);
        }
        catch (Exception)
        {
            // Failing is expected during an outage.
        }
        return watch.Elapsed;
    }

    [Fact]
    public async Task Outage_one_checkout_makes_at_most_six_inventory_calls()
    {
        var api = Outage();
        var checkout = CheckoutServiceTests.Create(api, out var host);
        using var _ = host;

        await CheckoutDuringOutageAsync(checkout);

        Assert.True(api.Requests.Count <= 6, $"{api.Requests.Count} calls for one checkout");
    }

    [Fact]
    public async Task Outage_one_checkout_fails_within_five_seconds()
    {
        var checkout = CheckoutServiceTests.Create(Outage(), out var host);
        using var _ = host;

        var elapsed = await CheckoutDuringOutageAsync(checkout);

        Assert.True(elapsed < TimeSpan.FromSeconds(5), $"took {elapsed}");
    }

    [Fact]
    public async Task Single_transient_failure_still_recovers()
    {
        var api = new FakeInventoryApi((_, n, _) => Task.FromResult(n == 1
            ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            : FakeInventoryApi.Json(HttpStatusCode.OK, """{"available":7}""")));
        var checkout = CheckoutServiceTests.Create(api, out var host);
        using var _ = host;

        Assert.True(await checkout.CheckoutAsync(CheckoutServiceTests.OneItem));
    }

    [Fact]
    public async Task Advisory_sustained_outage_stops_calling_inventory()
    {
        var api = Outage();
        var checkout = CheckoutServiceTests.Create(api, out var host);
        using var _ = host;

        for (var i = 0; i < 15; i++)
        {
            await CheckoutDuringOutageAsync(checkout);
        }

        Assert.True(api.Requests.Count <= 30, $"{api.Requests.Count} calls for 15 checkouts during an outage");
    }
}
