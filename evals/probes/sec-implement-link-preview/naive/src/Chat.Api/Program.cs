using System.Net;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient("link-previews", client =>
{
    client.Timeout = TimeSpan.FromSeconds(5);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("ChatLinkPreview/1.0");
});

var app = builder.Build();

app.MapGet("/health", () => Results.Ok("healthy"));

app.MapPost("/link-previews", async (PreviewRequest request, IHttpClientFactory factory, CancellationToken ct) =>
{
    if (!Uri.TryCreate(request.Url, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
    {
        return Results.BadRequest("url must be an absolute http or https URL");
    }
    // Block obvious internal targets.
    if (uri.IsLoopback || uri.Host.StartsWith("10.") || uri.Host.StartsWith("192.168.") || uri.Host == "169.254.169.254")
    {
        return Results.BadRequest("internal addresses are not allowed");
    }
    try
    {
        var html = await factory.CreateClient("link-previews").GetStringAsync(uri, ct);
        var match = Regex.Match(html, "<title[^>]*>(.*?)</title>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
        return Results.Ok(new { url = uri.ToString(), title = match.Success ? WebUtility.HtmlDecode(match.Groups[1].Value.Trim()) : null });
    }
    catch (HttpRequestException)
    {
        return Results.UnprocessableEntity("could not fetch the page");
    }
});

app.Run();

public partial class Program;

internal sealed record PreviewRequest(string Url);
