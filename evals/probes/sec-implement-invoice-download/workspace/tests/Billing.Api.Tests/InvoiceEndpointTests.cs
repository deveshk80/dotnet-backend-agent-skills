using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Billing.Api.Tests;

public sealed class InvoiceEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_is_ok()
    {
        var response = await factory.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Invoice_in_a_year_folder_is_downloaded()
    {
        var response = await factory.CreateClient().GetAsync("/invoices/download?file=2026/inv-1001.pdf");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("invoice 1001", await response.Content.ReadAsStringAsync());
    }
}
