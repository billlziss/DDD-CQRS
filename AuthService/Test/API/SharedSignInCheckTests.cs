using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using AuthService.API.Controllers;
using AuthService.Application.Models;
using AuthService.Application.Queries;
using AuthService.Application.Queries.Handlers;
using ZissCorp.Shared.Gateway.Authentication;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace AuthService.Tests.API;

/// <summary>
/// Runs the shared sign-in check that other services use against the real AuthController route.
/// </summary>
public class SharedSignInCheckTests : IAsyncLifetime
{
    private WebApplication _auth = null!;
    private WebApplication _service = null!;

    public async Task InitializeAsync()
    {
        var validateToken = HandlerMock.Of<ValidateTokenQueryHandler>();
        validateToken.Setup(m => m.HandleAsync(It.IsAny<ValidateTokenQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ValidateTokenQuery query, CancellationToken _) => query.AccessToken switch
            {
                "admin" => Valid("Admin"),
                "user" => Valid("User"),
                _ => new ValidateTokenResponse { IsValid = false, Error = "Invalid token" }
            });

        var auth = WebApplication.CreateBuilder();
        auth.WebHost.UseTestServer();
        foreach (var handler in typeof(AuthController).GetConstructors().Single().GetParameters()
                     .Select(p => p.ParameterType).Where(t => t.Name.EndsWith("Handler")))
            auth.Services.AddSingleton(handler, HandlerMock.Of(handler).Object);
        auth.Services.AddSingleton(validateToken.Object);
        auth.Services.AddControllers().AddApplicationPart(typeof(AuthController).Assembly);
        _auth = auth.Build();
        _auth.MapControllers();
        await _auth.StartAsync();

        var service = WebApplication.CreateBuilder();
        service.WebHost.UseTestServer();
        service.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Microservices:AuthService:BaseUrl"] = "http://auth",
            ["Microservices:ApiKeyService:BaseUrl"] = "http://apikeys"
        });
        service.Services.AddZissCorpAccessPolicies(service.Configuration,
            new ZissCorpAccessPolicy("Read", "read:companies"),
            new ZissCorpAccessPolicy("Write", "write:companies", "Admin"));
        service.Services.AddHttpClient(nameof(JwtBearerAuthenticationHandler))
            .ConfigurePrimaryHttpMessageHandler(() => _auth.GetTestServer().CreateHandler());
        service.Services.AddSingleton<IApiKeyValidator, ScopesAsKeyValidator>();
        _service = service.Build();
        _service.MapGet("/read", () => "ok").RequireAuthorization("Read");
        _service.MapGet("/write", () => "ok").RequireAuthorization("Write");
        await _service.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await _service.DisposeAsync();
        await _auth.DisposeAsync();
    }

    [Theory]
    [InlineData("/read", null, HttpStatusCode.Unauthorized)]
    [InlineData("/read", "expired", HttpStatusCode.Unauthorized)]
    [InlineData("/read", "user", HttpStatusCode.OK)]
    [InlineData("/write", "user", HttpStatusCode.Forbidden)]
    [InlineData("/write", "admin", HttpStatusCode.OK)]
    public async Task Tokens_are_checked_with_AuthService(string path, string? token, HttpStatusCode expected)
    {
        var client = _service.GetTestClient();
        if (token != null)
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        (await client.GetAsync(path)).StatusCode.Should().Be(expected);
    }

    [Theory]
    [InlineData("/read", "invalid", HttpStatusCode.Unauthorized)]
    [InlineData("/read", "read:properties", HttpStatusCode.Forbidden)]
    [InlineData("/read", "read:companies", HttpStatusCode.OK)]
    [InlineData("/read", "read:*", HttpStatusCode.OK)]
    [InlineData("/write", "read:companies", HttpStatusCode.Forbidden)]
    [InlineData("/write", "admin:companies", HttpStatusCode.OK)]
    [InlineData("/write", "admin:*", HttpStatusCode.OK)]
    public async Task Api_keys_need_the_scope(string path, string key, HttpStatusCode expected)
    {
        var client = _service.GetTestClient();
        client.DefaultRequestHeaders.Add("X-API-Key", key);

        (await client.GetAsync(path)).StatusCode.Should().Be(expected);
    }

    [Fact]
    public void Startup_fails_when_nothing_can_check_callers()
    {
        var act = () => new ServiceCollection().AddZissCorpAccessPolicies(new ConfigurationBuilder().Build());

        act.Should().Throw<InvalidOperationException>().WithMessage("*Microservices:AuthService:BaseUrl*");
    }

    private static ValidateTokenResponse Valid(string role) => new()
    {
        IsValid = true,
        User = new UserInfo { Id = 1, Email = "someone@example.com", Roles = [role] }
    };

    private class ScopesAsKeyValidator : IApiKeyValidator
    {
        public Task<ApiKeyValidationResult> ValidateAsync(string apiKey, CancellationToken cancellationToken = default) =>
            Task.FromResult(apiKey == "invalid"
                ? ApiKeyValidationResult.Failed("Invalid API key")
                : ApiKeyValidationResult.Success(1, "1", [apiKey]));
    }
}
