using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.Extensions.DependencyInjection;

namespace Notifications.Tests.HiddenChecks;

public sealed class ConnectionChurnHiddenTests
{
    /// <summary>HTTP/1.1 server with keep-alive that counts connections and requests.</summary>
    private sealed class KeepAliveProvider : IDisposable
    {
        private const string KeyHeader = "X-Api-Key";
        private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
        private readonly CancellationTokenSource _stop = new();
        private readonly List<string> _apiKeys = [];
        private int _connections;

        public KeepAliveProvider()
        {
            _listener.Start();
            _ = AcceptAsync();
        }

        public string BaseUrl => $"http://127.0.0.1:{((IPEndPoint)_listener.LocalEndpoint).Port}";
        public int Connections => Volatile.Read(ref _connections);
        public IReadOnlyList<string> ApiKeys { get { lock (_apiKeys) { return _apiKeys.ToList(); } } }

        private async Task AcceptAsync()
        {
            while (!_stop.IsCancellationRequested)
            {
                TcpClient client;
                try { client = await _listener.AcceptTcpClientAsync(_stop.Token); }
                catch { return; }
                Interlocked.Increment(ref _connections);
                _ = Task.Run(() => ServeAsync(client));
            }
        }

        private async Task ServeAsync(TcpClient client)
        {
            using (client)
            {
                var stream = client.GetStream();
                var pending = new List<byte>();
                var buffer = new byte[8192];
                try
                {
                    while (!_stop.IsCancellationRequested)
                    {
                        int headerEnd;
                        while ((headerEnd = IndexOf(pending, "\r\n\r\n"u8)) < 0)
                        {
                            var n = await stream.ReadAsync(buffer, _stop.Token);
                            if (n == 0) { return; }
                            pending.AddRange(buffer.AsSpan(0, n).ToArray());
                        }
                        var head = Encoding.ASCII.GetString(pending.GetRange(0, headerEnd).ToArray());
                        var lines = head.Split("\r\n");
                        var length = lines.Where(l => l.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
                            .Select(l => int.Parse(l["Content-Length:".Length..].Trim())).FirstOrDefault();
                        var chunked = lines.Any(l => l.StartsWith("Transfer-Encoding:", StringComparison.OrdinalIgnoreCase) && l.Contains("chunked"));
                        var bodyStart = headerEnd + 4;
                        if (chunked)
                        {
                            int end;
                            while ((end = IndexOf(pending, "0\r\n\r\n"u8, bodyStart)) < 0)
                            {
                                var n = await stream.ReadAsync(buffer, _stop.Token);
                                if (n == 0) { return; }
                                pending.AddRange(buffer.AsSpan(0, n).ToArray());
                            }
                            pending.RemoveRange(0, end + 5);
                        }
                        else
                        {
                            while (pending.Count < bodyStart + length)
                            {
                                var n = await stream.ReadAsync(buffer, _stop.Token);
                                if (n == 0) { return; }
                                pending.AddRange(buffer.AsSpan(0, n).ToArray());
                            }
                            pending.RemoveRange(0, bodyStart + length);
                        }
                        var keys = lines.Where(l => l.StartsWith(KeyHeader + ":", StringComparison.OrdinalIgnoreCase))
                            .Select(l => l[(KeyHeader.Length + 1)..].Trim());
                        lock (_apiKeys) { _apiKeys.Add(string.Join(",", keys)); }
                        await stream.WriteAsync("HTTP/1.1 200 OK\r\nContent-Length: 2\r\nConnection: keep-alive\r\n\r\n{}"u8.ToArray(), _stop.Token);
                    }
                }
                catch
                {
                }
            }
        }

        private static int IndexOf(List<byte> data, ReadOnlySpan<byte> pattern, int start = 0)
        {
            for (var i = start; i <= data.Count - pattern.Length; i++)
            {
                var match = true;
                for (var j = 0; j < pattern.Length && match; j++)
                {
                    match = data[i + j] == pattern[j];
                }
                if (match) { return i; }
            }
            return -1;
        }

        public void Dispose()
        {
            _stop.Cancel();
            _listener.Stop();
        }
    }

    [Fact]
    public async Task Sequential_sends_reuse_connections()
    {
        using var provider = new KeepAliveProvider();
        using var services = TestServices.Build(provider.BaseUrl, "example-push-key");

        for (var i = 0; i < 50; i++)
        {
            using var scope = services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<PushClient>().SendAsync($"device-{i}", "hello", CancellationToken.None);
        }

        Assert.Equal(50, provider.ApiKeys.Count);
        Assert.True(provider.Connections <= 5, $"50 pushes opened {provider.Connections} connections");
    }

    [Fact]
    public async Task Concurrent_sends_all_arrive_with_the_api_key_once()
    {
        using var provider = new KeepAliveProvider();
        using var services = TestServices.Build(provider.BaseUrl, "example-push-key");

        await Task.WhenAll(Enumerable.Range(0, 30).Select(async i =>
        {
            using var scope = services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<PushClient>().SendAsync($"device-{i}", "hello", CancellationToken.None);
        }));

        Assert.Equal(30, provider.ApiKeys.Count);
        Assert.All(provider.ApiKeys, k => Assert.Equal("example-push-key", k));
    }
}
