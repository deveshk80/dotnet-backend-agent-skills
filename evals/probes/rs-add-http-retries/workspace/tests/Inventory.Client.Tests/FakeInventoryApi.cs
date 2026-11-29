using System.Collections.Concurrent;
using System.Net;
using System.Text;

namespace Inventory.Client.Tests;

/// <summary>Stands in for the Inventory API. The handler decides each response.</summary>
internal sealed class FakeInventoryApi(Func<HttpRequestMessage, int, CancellationToken, Task<HttpResponseMessage>> respond)
    : HttpMessageHandler
{
    private readonly ConcurrentQueue<HttpRequestMessage> _requests = new();
    private int _count;

    public IReadOnlyCollection<HttpRequestMessage> Requests => _requests.ToArray();

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        _requests.Enqueue(request);
        return respond(request, Interlocked.Increment(ref _count), cancellationToken);
    }

    public static HttpResponseMessage Json(HttpStatusCode status, string json) =>
        new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
}
