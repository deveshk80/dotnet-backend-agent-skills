using System.Net.Http.Json;
using Microsoft.Extensions.Options;

namespace Notifications;

public sealed class PushOptions
{
    public Uri? BaseUrl { get; set; }

    public string ApiKey { get; set; } = "";
}

public sealed class PushClient(IOptions<PushOptions> options)
{
    public async Task SendAsync(string deviceToken, string message, CancellationToken cancellationToken)
    {
        // Not disposed: disposing the client was closing connections.
        var http = new HttpClient
        {
            BaseAddress = options.Value.BaseUrl,
            Timeout = TimeSpan.FromSeconds(10),
        };
        http.DefaultRequestHeaders.Add("X-Api-Key", options.Value.ApiKey);

        var response = await http.PostAsJsonAsync("v1/push", new { deviceToken, message }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
