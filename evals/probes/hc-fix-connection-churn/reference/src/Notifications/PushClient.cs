using System.Net.Http.Json;

namespace Notifications;

public sealed class PushOptions
{
    public Uri? BaseUrl { get; set; }

    public string ApiKey { get; set; } = "";
}

/// <summary>Typed client: IHttpClientFactory pools the handler, so connections are reused.</summary>
public sealed class PushClient(HttpClient http)
{
    public async Task SendAsync(string deviceToken, string message, CancellationToken cancellationToken)
    {
        var response = await http.PostAsJsonAsync("v1/push", new { deviceToken, message }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
