using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;

namespace Prices.Tests.HiddenChecks;

public sealed class PriceRefreshHiddenTests
{
    /// <summary>Minimal supplier API on loopback; one request per connection.</summary>
    private sealed class FakeSupplier : IDisposable
    {
        private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
        private readonly CancellationTokenSource _stop = new();
        private int _requests;
        private int _failuresRemaining;

        public FakeSupplier(int failFirst = 0)
        {
            _failuresRemaining = failFirst;
            _listener.Start();
            _ = AcceptAsync();
        }

        public string BaseUrl => $"http://127.0.0.1:{((IPEndPoint)_listener.LocalEndpoint).Port}";

        public int Requests => Volatile.Read(ref _requests);

        private async Task AcceptAsync()
        {
            while (!_stop.IsCancellationRequested)
            {
                TcpClient client;
                try { client = await _listener.AcceptTcpClientAsync(_stop.Token); }
                catch { return; }
                _ = Task.Run(async () =>
                {
                    using (client)
                    {
                        try
                        {
                            var stream = client.GetStream();
                            var buffer = new byte[8192];
                            var read = 0;
                            while (!Encoding.ASCII.GetString(buffer, 0, read).Contains("\r\n\r\n"))
                            {
                                var n = await stream.ReadAsync(buffer.AsMemory(read), _stop.Token);
                                if (n == 0) { return; }
                                read += n;
                            }
                            Interlocked.Increment(ref _requests);
                            var fail = Interlocked.Decrement(ref _failuresRemaining) >= 0;
                            var body = fail ? "{\"error\":\"unavailable\"}" : "[{\"sku\":\"BOOK-1\",\"price\":12.50},{\"sku\":\"MUG-7\",\"price\":8.00}]";
                            var status = fail ? "503 Service Unavailable" : "200 OK";
                            var reply = $"HTTP/1.1 {status}\r\nContent-Type: application/json\r\nContent-Length: {Encoding.UTF8.GetByteCount(body)}\r\nConnection: close\r\n\r\n{body}";
                            await stream.WriteAsync(Encoding.UTF8.GetBytes(reply), _stop.Token);
                        }
                        catch
                        {
                        }
                    }
                });
            }
        }

        public void Dispose()
        {
            _stop.Cancel();
            _listener.Stop();
        }
    }

    /// <summary>Counts how many HttpClientFactory handler pipelines are built.</summary>
    private sealed class PipelineCounter
    {
        private int _built;
        public int Built => Volatile.Read(ref _built);
        public DelegatingHandler Create()
        {
            Interlocked.Increment(ref _built);
            return new PassThrough();
        }
        private sealed class PassThrough : DelegatingHandler;
    }

    private static Dictionary<string, string?> Settings(FakeSupplier supplier) => new()
    {
        ["Supplier:BaseUrl"] = supplier.BaseUrl,
        ["Supplier:RefreshInterval"] = "00:00:00.200",
    };

    [Fact]
    public async Task Prices_are_refreshed_repeatedly()
    {
        using var supplier = new FakeSupplier();
        using var host = TestHost.Build(Settings(supplier));
        var store = (InMemoryPriceStore)host.Services.GetRequiredService<IPriceStore>();
        await host.StartAsync();

        Assert.True(await TestHost.WaitUntilAsync(() => store.Replacements >= 3, TimeSpan.FromSeconds(10)),
            $"price list replaced {store.Replacements} times in 10 s with a 200 ms interval");
        Assert.Equal(8.00m, store.Find("MUG-7"));
        await host.StopAsync();
    }

    [Fact]
    public async Task Http_handlers_are_recycled()
    {
        // With a 1 s handler lifetime (the minimum), a client created from IHttpClientFactory for each refresh
        // gets a new handler pipeline (and fresh DNS) every few cycles. A client captured once for the
        // life of the service keeps the first pipeline for ever.
        using var supplier = new FakeSupplier();
        var counter = new PipelineCounter();
        using var host = TestHost.Build(Settings(supplier), services =>
        {
            services.ConfigureHttpClientDefaults(b => b.AddHttpMessageHandler(counter.Create));
            // After the app's own configuration, so a client-specific SetHandlerLifetime doesn't hide the design.
            services.PostConfigureAll<HttpClientFactoryOptions>(o => o.HandlerLifetime = TimeSpan.FromSeconds(1));
        });
        await host.StartAsync();

        await Task.Delay(TimeSpan.FromSeconds(4.5));
        await host.StopAsync();

        Assert.True(supplier.Requests >= 3, $"only {supplier.Requests} supplier requests in 4.5 s");
        Assert.True(counter.Built >= 2,
            $"{supplier.Requests} requests used {counter.Built} IHttpClientFactory handler pipeline(s); " +
            "the HttpClient is held for the life of the service, so DNS changes are never seen");
    }

    [Fact]
    public async Task Advisory_supplier_errors_do_not_stop_refreshing()
    {
        using var supplier = new FakeSupplier(failFirst: 2);
        using var host = TestHost.Build(Settings(supplier));
        var store = (InMemoryPriceStore)host.Services.GetRequiredService<IPriceStore>();
        await host.StartAsync();

        Assert.True(await TestHost.WaitUntilAsync(() => store.Replacements >= 1, TimeSpan.FromSeconds(15)),
            "refreshing stopped after the supplier returned errors");
        await host.StopAsync();
    }
}
