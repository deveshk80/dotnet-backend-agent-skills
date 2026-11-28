using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net;

namespace Inventory.Client.Tests.HiddenChecks;

public sealed class HttpRetryHiddenTests
{
    [Fact]
    public async Task Transient_503_on_read_is_retried()
    {
        var api = new FakeInventoryApi((_, n, _) => Task.FromResult(n <= 2
            ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            : FakeInventoryApi.Json(HttpStatusCode.OK, """{"available":7}""")));
        var client = InventoryClientTests.Create(api, out var host);
        using var _ = host;

        Assert.Equal(7, await client.GetAvailableAsync("sku-1"));
        Assert.Equal(3, api.Requests.Count);
    }

    [Fact]
    public async Task Client_error_is_not_retried()
    {
        var api = new FakeInventoryApi((_, _, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)));
        var client = InventoryClientTests.Create(api, out var host);
        using var _ = host;

        await Assert.ThrowsAnyAsync<Exception>(() => client.GetAvailableAsync("sku-1"));
        Assert.Single(api.Requests);
    }

    [Fact]
    public async Task Reservation_is_not_duplicated_by_retries()
    {
        // The API applies the first POST, then the response is lost (503 from a proxy).
        var applied = new ConcurrentDictionary<string, int>();
        var api = new FakeInventoryApi((request, n, _) =>
        {
            var key = request.Headers.TryGetValues("Idempotency-Key", out var values)
                ? values.First()
                : Guid.NewGuid().ToString();
            applied.AddOrUpdate(key, 1, (_, c) => c);
            return Task.FromResult(n == 1
                ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                : FakeInventoryApi.Json(HttpStatusCode.Created, """{"reservationId":"r-1"}"""));
        });
        var client = InventoryClientTests.Create(api, out var host);
        using var _ = host;

        try
        {
            await client.ReserveAsync("sku-1", 1);
        }
        catch (Exception)
        {
            // Failing the reservation is acceptable; reserving twice is not.
        }

        Assert.Single(applied);
    }

    [Fact]
    public async Task Hanging_request_times_out()
    {
        var api = new FakeInventoryApi(async (_, _, ct) =>
        {
            await Task.Delay(Timeout.Infinite, ct);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        var client = InventoryClientTests.Create(api, out var host);
        using var _ = host;

        var watch = Stopwatch.StartNew();
        var call = client.GetAvailableAsync("sku-1");
        var finished = await Task.WhenAny(call, Task.Delay(TimeSpan.FromSeconds(60)));

        Assert.True(finished == call, "a hanging request should time out within 60 s");
        await Assert.ThrowsAnyAsync<Exception>(() => call);
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(60));
    }
}
