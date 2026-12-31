using System.Net;
using System.Net.Http.Json;
using ZissCorp.Shared.Api;
using ZissCorp.Shared.Gateway.Authentication;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using PropertyService.API.Controllers;
using PropertyService.API.Extensions;
using PropertyService.Application.Commands.Index;
using PropertyService.Domain.Interfaces;
using PropertyService.Test;
using Xunit;

namespace PropertyService.Tests.API;

/// <summary>
/// The real API setup and pipeline, with stand-ins for the handlers, AuthService and ApiKeyService.
/// </summary>
public class IndexAccessTests
{
    [Theory]
    [InlineData("api/v1/index/properties")]
    [InlineData("api/v1/index/users")]
    public async Task OnlyAdminsAndKeysThatMayWriteTheIndexGetIn(string url)
    {
        await using var app = CreateApp("http://apikeys");
        using var client = await StartAsync(app);

        (await PostAsync(client, url)).Should().Be(HttpStatusCode.Unauthorized);
        (await PostAsync(client, url, "Authorization", "Bearer User")).Should().Be(HttpStatusCode.Forbidden);
        (await PostAsync(client, url, "X-API-Key", "write:properties")).Should().Be(HttpStatusCode.Forbidden);
        (await PostAsync(client, url, "Authorization", "Bearer Admin")).Should().Be(HttpStatusCode.OK);
        (await PostAsync(client, url, "X-API-Key", "write:searchindex")).Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task WithoutApiKeyService_AdminsStillGetInAndKeysDoNot()
    {
        await using var app = CreateApp(apiKeyServiceUrl: null);
        using var client = await StartAsync(app);

        (await PostAsync(client, "api/v1/index/users", "Authorization", "Bearer Admin")).Should().Be(HttpStatusCode.OK);
        (await PostAsync(client, "api/v1/index/users", "X-API-Key", "write:searchindex")).Should().Be(HttpStatusCode.Unauthorized);
    }

    private static WebApplication CreateApp(string? apiKeyServiceUrl)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Server=unused;Database=unused",
            ["Microservices:AuthService:BaseUrl"] = "http://auth",
            ["Microservices:ApiKeyService:BaseUrl"] = apiKeyServiceUrl
        });
        builder.Services.AddPropertyApiLayer(builder.Configuration);
        builder.Services.AddControllers().AddApplicationPart(typeof(IndexController).Assembly);

        var uploaded = Result<IndexUploadResult>.Success(new IndexUploadResult { Success = true });
        var properties = HandlerMock.Of<UploadPropertiesIndexCommandHandler>();
        properties.Setup(h => h.HandleAsync(It.IsAny<UploadPropertiesIndexCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(uploaded);
        var users = HandlerMock.Of<UploadUsersIndexCommandHandler>();
        users.Setup(h => h.HandleAsync(It.IsAny<UploadUsersIndexCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(uploaded);
        builder.Services.AddSingleton(properties.Object);
        builder.Services.AddSingleton(users.Object);
        builder.Services.AddSingleton<IApiKeyValidator, ScopeAsKeyValidator>();
        builder.Services.AddHttpClient(nameof(JwtBearerAuthenticationHandler))
            .ConfigurePrimaryHttpMessageHandler(() => new RoleAsTokenAuthService());

        var app = builder.Build();
        app.ConfigurePropertyPipeline();
        return app;
    }

    private static async Task<HttpClient> StartAsync(WebApplication app)
    {
        await app.StartAsync();
        return new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
    }

    private static async Task<HttpStatusCode> PostAsync(
        HttpClient client, string url, string? header = null, string? value = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        if (header != null)
            request.Headers.Add(header, value);

        using var response = await client.SendAsync(request);
        return response.StatusCode;
    }

    private class RoleAsTokenAuthService : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var body = await request.Content!.ReadFromJsonAsync<Dictionary<string, string>>(ct);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new
                {
                    isValid = true,
                    user = new { id = 1, email = "someone@example.com", roles = new[] { body!["accessToken"] } }
                })
            };
        }
    }

    private class ScopeAsKeyValidator : IApiKeyValidator
    {
        public Task<ApiKeyValidationResult> ValidateAsync(string apiKey, CancellationToken cancellationToken = default) =>
            Task.FromResult(ApiKeyValidationResult.Success(1, "1", [apiKey]));
    }
}
