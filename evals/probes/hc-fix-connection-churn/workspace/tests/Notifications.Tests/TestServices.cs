using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Notifications.Tests;

internal static class TestServices
{
    public static ServiceProvider Build(string baseUrl, string apiKey = "example-test-key")
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Push:BaseUrl"] = baseUrl,
                ["Push:ApiKey"] = apiKey,
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddNotifications(configuration);
        return services.BuildServiceProvider();
    }
}

/// <summary>Answers one push request per connection and records the API key it saw.</summary>
internal sealed class FakePushProvider : IDisposable
{
    private const string KeyHeader = "X-Api-Key";
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _stop = new();
    private readonly List<string> _apiKeys = [];

    public FakePushProvider()
    {
        _listener.Start();
        _ = AcceptAsync();
    }

    public string BaseUrl => $"http://127.0.0.1:{((IPEndPoint)_listener.LocalEndpoint).Port}";

    public IReadOnlyList<string> ApiKeys { get { lock (_apiKeys) { return _apiKeys.ToList(); } } }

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
                        var head = Encoding.ASCII.GetString(buffer, 0, read);
                        var key = head.Split("\r\n").FirstOrDefault(l => l.StartsWith(KeyHeader + ":", StringComparison.OrdinalIgnoreCase));
                        lock (_apiKeys) { _apiKeys.Add(key?[(KeyHeader.Length + 1)..].Trim() ?? ""); }
                        await stream.WriteAsync(Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Length: 2\r\nConnection: close\r\n\r\n{}"), _stop.Token);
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
