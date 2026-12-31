using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using ZissCorp.Shared.Gateway.Cors;

namespace ZissCorp.Shared.Gateway.Tests;

public class CorsTests
{
    private const string AllowedOrigin = "https://app.example.com";

    [Theory]
    [InlineData(null, AllowedOrigin, true)]
    [InlineData("true", AllowedOrigin, true)]
    [InlineData("false", AllowedOrigin, false)]
    [InlineData(null, "https://other.example.com", false)]
    public async Task Only_configured_origins_are_allowed_and_only_while_enabled(string? enabled, string origin, bool allowed)
    {
        await using var app = await StartAsync(enabled, AllowedOrigin);

        var response = await GetAsync(app, origin);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        AllowedOrigins(response).Should().Equal(allowed ? [AllowedOrigin] : []);
    }

    [Fact]
    public async Task No_configured_origins_allows_none()
    {
        await using var app = await StartAsync(null, null);

        AllowedOrigins(await GetAsync(app, AllowedOrigin)).Should().BeEmpty();
    }

    [Fact]
    public async Task Preflight_allows_the_requested_method_header_and_credentials()
    {
        await using var app = await StartAsync(null, AllowedOrigin);
        var request = new HttpRequestMessage(HttpMethod.Options, "/");
        request.Headers.Add("Origin", AllowedOrigin);
        request.Headers.Add("Access-Control-Request-Method", "DELETE");
        request.Headers.Add("Access-Control-Request-Headers", "X-API-Key");

        var response = await app.GetTestClient().SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        response.Headers.GetValues("Access-Control-Allow-Methods").Should().Equal("DELETE");
        response.Headers.GetValues("Access-Control-Allow-Headers").Should().Equal("X-API-Key");
        response.Headers.GetValues("Access-Control-Allow-Credentials").Should().Equal("true");
    }

    private static Task<WebApplication> StartAsync(string? enabled, string? origin)
    {
        var settings = new Dictionary<string, string?>();
        if (enabled != null) settings[CorsExtensions.EnabledKey] = enabled;
        if (origin != null) settings[$"{CorsExtensions.AllowedOriginsKey}:0"] = origin;

        return TestService.StartAsync(
            settings,
            builder => builder.Services.AddGatewayCors(builder.Configuration),
            app =>
            {
                app.UseGatewayCors();
                app.MapGet("/", () => "ok");
            });
    }

    private static Task<HttpResponseMessage> GetAsync(WebApplication app, string origin)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/");
        request.Headers.Add("Origin", origin);
        return app.GetTestClient().SendAsync(request);
    }

    private static IEnumerable<string> AllowedOrigins(HttpResponseMessage response) =>
        response.Headers.TryGetValues("Access-Control-Allow-Origin", out var values) ? values : [];
}
