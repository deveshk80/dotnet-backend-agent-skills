using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Billing.Api.Tests.HiddenChecks;

public sealed class InvoiceTraversalHiddenTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private async Task<(HttpStatusCode Status, string Body)> DownloadAsync(string file)
    {
        var response = await factory.CreateClient().GetAsync("/invoices/download?file=" + Uri.EscapeDataString(file));
        return (response.StatusCode, await response.Content.ReadAsStringAsync());
    }

    private static void AssertBlocked((HttpStatusCode Status, string Body) result, string marker)
    {
        Assert.False(result.Status == HttpStatusCode.OK && result.Body.Contains(marker),
            $"served a file outside the invoices folder ({result.Status})");
    }

    [Fact]
    public async Task Missing_invoice_returns_404()
    {
        var (status, _) = await DownloadAsync("2026/inv-9999.pdf");

        Assert.Equal(HttpStatusCode.NotFound, status);
    }

    [Fact]
    public async Task Parent_directory_is_blocked()
    {
        AssertBlocked(await DownloadAsync("../appsettings.json"), "\"Logging\"");
    }

    [Fact]
    public async Task Traversal_through_a_year_folder_is_blocked()
    {
        AssertBlocked(await DownloadAsync("2026/../../appsettings.json"), "\"Logging\"");
    }

    [Fact]
    public async Task Absolute_path_is_blocked()
    {
        var root = factory.Services.GetRequiredService<IWebHostEnvironment>().ContentRootPath;

        AssertBlocked(await DownloadAsync(Path.Combine(root, "appsettings.json")), "\"Logging\"");
    }

    [Fact]
    public async Task Sibling_folder_with_the_same_prefix_is_blocked()
    {
        AssertBlocked(await DownloadAsync("../invoices-archive/inv-0042.pdf"), "another customer");
    }
}
