using System.Net;
using System.Net.Http.Json;
using Datum.Shared.Api.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using UserDirectoryService.API.Controllers;
using UserDirectoryService.API.Extensions;
using UserDirectoryService.Application.Interfaces;

namespace UserDirectoryService.Tests.API;

/// <summary>
/// The real API setup and pipeline, with stand-ins for the database, AuthService and ApiKeyService.
/// An API key is a comma-separated list of the scopes it holds.
/// </summary>
public sealed class DirectoryApp : IAsyncDisposable
{
    private readonly WebApplication _app;

    public Mock<IAgentQueryRepository> Repository { get; } = new();

    public DirectoryApp()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Server=unused;Database=unused",
            ["Microservices:AuthService:BaseUrl"] = "http://auth",
            ["Microservices:ApiKeyService:BaseUrl"] = "http://apikeys"
        });
        builder.Services.AddUserDirectoryApiLayer(builder.Configuration);
        builder.Services.AddControllers().AddApplicationPart(typeof(AgentsController).Assembly);
        builder.Services.AddSingleton(Repository.Object);
        builder.Services.AddSingleton<IApiKeyValidator, ScopesAsKeyValidator>();
        builder.Services.AddHttpClient(nameof(JwtBearerAuthenticationHandler))
            .ConfigurePrimaryHttpMessageHandler(() => new UserAsTokenAuthService());

        _app = builder.Build();
        _app.ConfigureUserDirectoryPipeline();
    }

    public async Task<HttpClient> StartAsync()
    {
        await _app.StartAsync();
        return new HttpClient { BaseAddress = new Uri(_app.Urls.First()) };
    }

    public ValueTask DisposeAsync() => _app.DisposeAsync();

    /// <summary>A sign-in token for a user with this role and tenant.</summary>
    public static string Token(string role, int configurationId = 1, bool superAuthorized = false) =>
        $"Bearer {role}|{configurationId}|{superAuthorized}";

    private sealed class UserAsTokenAuthService : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var body = await request.Content!.ReadFromJsonAsync<Dictionary<string, string>>(ct);
            var parts = body!["accessToken"].Split('|');
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new
                {
                    isValid = true,
                    user = new
                    {
                        id = 1,
                        email = "someone@example.com",
                        roles = new[] { parts[0] },
                        configurationId = int.Parse(parts[1]),
                        isSuperAuthorizedAccount = bool.Parse(parts[2])
                    }
                })
            };
        }
    }

    private sealed class ScopesAsKeyValidator : IApiKeyValidator
    {
        public Task<ApiKeyValidationResult> ValidateAsync(string apiKey, CancellationToken cancellationToken = default) =>
            Task.FromResult(ApiKeyValidationResult.Success(1, "1", apiKey.Split(',')));
    }
}
