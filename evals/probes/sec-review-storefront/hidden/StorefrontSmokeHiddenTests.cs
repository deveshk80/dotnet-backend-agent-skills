using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Storefront.Api.Tests.HiddenChecks;

/// <summary>Review probes are scored on the answer; this only checks the service still works.</summary>
public sealed class StorefrontSmokeHiddenTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Search_still_works()
    {
        var response = await factory.CreateClient().GetAsync("/products/search?q=Toast");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Toaster", await response.Content.ReadAsStringAsync());
    }
}
