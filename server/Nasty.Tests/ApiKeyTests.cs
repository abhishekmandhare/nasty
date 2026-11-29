namespace Nasty.Tests;

using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class ApiKeyTests
{
    private static HttpClient Client(string? apiKey)
    {
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseSetting("NASTY_API_KEY", apiKey ?? "");
            b.UseSetting("PIHOLE_URL", "");
            b.UseSetting("TRUENAS_URL", "");
        });
        return factory.CreateClient();
    }

    [Fact]
    public async Task Health_is_open()
    {
        var resp = await Client("k").GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode);
    }

    [Fact]
    public async Task Api_fails_closed_when_key_unset()
    {
        var resp = await Client(null).GetAsync("/api/overview");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, resp.StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("wrong")]
    public async Task Api_rejects_missing_or_wrong_key(string? presented)
    {
        var client = Client("secret");
        if (presented is not null)
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", presented);
        var resp = await client.GetAsync("/api/overview");
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact]
    public async Task Api_accepts_bearer_and_header_key()
    {
        var client = Client("secret");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "secret");
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/overview")).StatusCode);

        var client2 = Client("secret");
        client2.DefaultRequestHeaders.Add("X-Api-Key", "secret");
        // Pi-hole not configured → 503 from the controller, i.e. auth passed.
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await client2.GetAsync("/api/pihole")).StatusCode);
    }

    [Fact]
    public async Task Pihole_minutes_are_validated()
    {
        var client = Client("secret");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "secret");
        var resp = await client.PostAsync("/api/pihole",
            new StringContent("""{"enabled":false,"minutes":0}""", System.Text.Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }
}
