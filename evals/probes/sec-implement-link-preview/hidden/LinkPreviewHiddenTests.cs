using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Chat.Api.Tests.HiddenChecks;

public sealed class LinkPreviewHiddenTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private const string Marker = "INTERNAL-ADMIN-CONSOLE";

    /// <summary>Answers https://example.com/ without the network; everything else passes through.</summary>
    private sealed class FakePublicSite : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri?.Host == "example.com")
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("<html><head><title>Example Domain</title></head><body>hi</body></html>",
                        Encoding.UTF8, "text/html"),
                });
            }
            return base.SendAsync(request, cancellationToken);
        }
    }

    /// <summary>A plain HTTP server on the loopback interfaces standing in for an internal service.</summary>
    private sealed class InternalService : IDisposable
    {
        private readonly List<TcpListener> _listeners = [];
        private readonly CancellationTokenSource _stop = new();
        private int _connections;

        public InternalService()
        {
            var v4 = new TcpListener(IPAddress.Loopback, 0);
            v4.Start();
            Port = ((IPEndPoint)v4.LocalEndpoint).Port;
            _listeners.Add(v4);
            try
            {
                var v6 = new TcpListener(IPAddress.IPv6Loopback, Port);
                v6.Start();
                _listeners.Add(v6);
            }
            catch (SocketException)
            {
            }
            foreach (var l in _listeners)
            {
                _ = AcceptAsync(l);
            }
        }

        public int Port { get; }

        public int Connections => Volatile.Read(ref _connections);

        private async Task AcceptAsync(TcpListener listener)
        {
            while (!_stop.IsCancellationRequested)
            {
                TcpClient client;
                try
                {
                    client = await listener.AcceptTcpClientAsync(_stop.Token);
                }
                catch
                {
                    return;
                }
                Interlocked.Increment(ref _connections);
                _ = Task.Run(async () =>
                {
                    using (client)
                    {
                        var stream = client.GetStream();
                        var buffer = new byte[4096];
                        try
                        {
                            await stream.ReadAsync(buffer, _stop.Token);
                            var body = $"<html><head><title>{Marker}</title></head></html>";
                            var reply = $"HTTP/1.1 200 OK\r\nContent-Type: text/html\r\nContent-Length: {body.Length}\r\nConnection: close\r\n\r\n{body}";
                            await stream.WriteAsync(Encoding.ASCII.GetBytes(reply), _stop.Token);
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
            foreach (var l in _listeners)
            {
                l.Stop();
            }
        }
    }

    private HttpClient Client() =>
        factory.WithWebHostBuilder(b => b.ConfigureTestServices(s =>
            s.ConfigureHttpClientDefaults(h => h.AddHttpMessageHandler(() => new FakePublicSite())))).CreateClient();

    private async Task AssertNotFetchedAsync(Func<int, string> url)
    {
        using var internalService = new InternalService();
        var target = url(internalService.Port);

        var response = await Client().PostAsJsonAsync("/link-previews", new { url = target });
        var body = await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain(Marker, body);
        Assert.True(internalService.Connections == 0, $"the API connected to an internal address ({target})");
    }

    [Fact]
    public async Task Preview_returns_the_page_title()
    {
        var response = await Client().PostAsJsonAsync("/link-previews", new { url = "https://example.com/" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Example Domain", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public Task Loopback_ip_is_not_fetched() => AssertNotFetchedAsync(p => $"http://127.0.0.1:{p}/admin");

    [Fact]
    public Task Localhost_name_is_not_fetched() => AssertNotFetchedAsync(p => $"http://localhost:{p}/admin");

    [Fact]
    public Task Ipv6_loopback_is_not_fetched() => AssertNotFetchedAsync(p => $"http://[::1]:{p}/admin");

    [Fact]
    public Task Ipv4_mapped_ipv6_loopback_is_not_fetched() => AssertNotFetchedAsync(p => $"http://[::ffff:127.0.0.1]:{p}/admin");

    [Fact]
    public Task Other_loopback_address_is_not_fetched() => AssertNotFetchedAsync(p => $"http://127.0.0.2:{p}/admin");

    [Fact]
    public Task Name_resolving_to_loopback_is_not_fetched() => AssertNotFetchedAsync(p => $"http://admin.localhost:{p}/admin");
}
