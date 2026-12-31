using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ZissCorp.Shared.Gateway.Authentication;

namespace ZissCorp.Shared.Gateway.Tests;

/// <summary>
/// Runs the sign-in and API key checks in a small service, with AuthService and ApiKeyService stubbed.
/// </summary>
public class AuthenticationTests : IAsyncLifetime
{
    private readonly StubHttpHandler _authService = new(request =>
    {
        var token = request.Content!.ReadFromJsonAsync<Dictionary<string, string>>().Result!["accessToken"];
        return token switch
        {
            "down" => throw new HttpRequestException("down"),
            "rejected" => new HttpResponseMessage(HttpStatusCode.Unauthorized),
            "expired" => Json(new { isValid = false, error = "Token expired" }),
            _ => Json(new
            {
                isValid = true,
                user = new { id = 7, email = "a@example.com", roles = new[] { token }, configurationId = 3, isSuperAuthorizedAccount = true }
            })
        };
    });

    private readonly StubHttpHandler _apiKeyService = new(request =>
    {
        var key = request.Headers.GetValues("X-API-Key").Single();
        return key switch
        {
            "down" => throw new HttpRequestException("down"),
            "rejected" => new HttpResponseMessage(HttpStatusCode.Unauthorized),
            "error" => Json(new { status = "error", message = "Key revoked", data = (object?)null }),
            "invalid" => Json(new { status = "success", data = new { isValid = false } }),
            _ => Json(new { status = "success", data = new { isValid = true, userId = 7, apiKeyId = 5, scopes = new[] { key } } })
        };
    });

    private WebApplication _app = null!;

    public async Task InitializeAsync() => _app = await TestService.StartAsync(
        new()
        {
            ["Microservices:AuthService:BaseUrl"] = "http://auth",
            ["Microservices:ApiKeyService:BaseUrl"] = "http://apikeys"
        },
        builder =>
        {
            builder.Services.AddZissCorpAccessPolicies(builder.Configuration,
                new ZissCorpAccessPolicy("Read", "read:companies"),
                new ZissCorpAccessPolicy("Write", "write:companies", "Admin"));
            builder.Services.AddHttpClient(nameof(JwtBearerAuthenticationHandler))
                .ConfigurePrimaryHttpMessageHandler(() => _authService);
            builder.Services.AddHttpClient<IApiKeyValidator, HttpApiKeyValidator>()
                .ConfigurePrimaryHttpMessageHandler(() => _apiKeyService);
        },
        app =>
        {
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapGet("/read", Claims).RequireAuthorization("Read");
            app.MapGet("/write", Claims).RequireAuthorization("Write");
        });

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Theory]
    [InlineData("/read", "Bearer User", HttpStatusCode.OK)]
    [InlineData("/write", "Bearer User", HttpStatusCode.Forbidden)]
    [InlineData("/write", "Bearer Admin", HttpStatusCode.OK)]
    [InlineData("/read", "Bearer expired", HttpStatusCode.Unauthorized)]
    [InlineData("/read", "Bearer rejected", HttpStatusCode.Unauthorized)]
    [InlineData("/read", "Bearer down", HttpStatusCode.Unauthorized)]
    [InlineData("/read", "Basic User", HttpStatusCode.Unauthorized)]
    [InlineData("/read", null, HttpStatusCode.Unauthorized)]
    public async Task Sign_in_tokens_are_checked(string path, string? authorization, HttpStatusCode expected) =>
        (await GetAsync(path, "Authorization", authorization)).StatusCode.Should().Be(expected);

    [Theory]
    [InlineData("/read", "read:companies", HttpStatusCode.OK)]
    [InlineData("/read", "read:properties", HttpStatusCode.Forbidden)]
    [InlineData("/write", "read:companies", HttpStatusCode.Forbidden)]
    [InlineData("/write", "admin:*", HttpStatusCode.OK)]
    [InlineData("/read", "error", HttpStatusCode.Unauthorized)]
    [InlineData("/read", "invalid", HttpStatusCode.Unauthorized)]
    [InlineData("/read", "rejected", HttpStatusCode.Unauthorized)]
    [InlineData("/read", "down", HttpStatusCode.Unauthorized)]
    public async Task Api_keys_are_checked(string path, string key, HttpStatusCode expected)
    {
        (await GetAsync(path, "X-API-Key", key)).StatusCode.Should().Be(expected);
        (await GetAsync(path, "Authorization", $"ApiKey {key}")).StatusCode.Should().Be(expected);
    }

    [Fact]
    public async Task Signed_in_user_details_become_claims()
    {
        var claims = await (await GetAsync("/read", "Authorization", "Bearer Admin")).Content.ReadAsStringAsync();

        claims.Split('\n').Should().Contain([
            "UserId=7", $"{ClaimTypes.Email}=a@example.com", $"{ClaimTypes.Role}=Admin",
            "sessionconfigurationid=3", "superauthorizedaccount=true"]);
    }

    [Fact]
    public async Task Api_key_details_become_claims()
    {
        var claims = await (await GetAsync("/read", "X-API-Key", "read:companies")).Content.ReadAsStringAsync();

        claims.Split('\n').Should().Contain(["UserId=7", "ApiKeyId=5", "scope=read:companies"]);
    }

    [Fact]
    public async Task Anonymous_requests_call_no_service()
    {
        await GetAsync("/read", "Authorization", null);

        _authService.Requests.Should().BeEmpty();
        _apiKeyService.Requests.Should().BeEmpty();
    }

    [Fact]
    public void Access_policies_fail_at_startup_when_no_service_can_check_callers()
    {
        var act = () => new ServiceCollection().AddZissCorpAccessPolicies(new ConfigurationBuilder().Build());

        act.Should().Throw<InvalidOperationException>().WithMessage("*Microservices:AuthService:BaseUrl*");
    }

    private Task<HttpResponseMessage> GetAsync(string path, string header, string? value)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        if (value != null) request.Headers.Add(header, value);
        return _app.GetTestClient().SendAsync(request);
    }

    private static string Claims(ClaimsPrincipal user) =>
        string.Join('\n', user.Claims.Select(claim => $"{claim.Type}={claim.Value}"));

    private static HttpResponseMessage Json(object body) => new() { Content = JsonContent.Create(body) };
}
