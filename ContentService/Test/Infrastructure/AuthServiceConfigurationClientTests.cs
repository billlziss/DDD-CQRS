using System.Net;
using System.Net.Http.Json;
using ContentService.Domain.Interfaces;
using ContentService.Infrastructure.Extensions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ContentService.Test.Infrastructure;

public class AuthServiceConfigurationClientTests
{
    [Fact]
    public async Task GetById_ShouldSendTheTenantHeadersOfTheCurrentRequest()
    {
        var authService = new FakeAuthService();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Microservices:AuthService:BaseUrl"] = "http://auth.test" })
            .Build());
        services.AddContentRepositories();
        services.ConfigureHttpClientDefaults(b => b.ConfigurePrimaryHttpMessageHandler(() => authService));

        var context = new DefaultHttpContext();
        context.Request.Headers["X-Activation-Key"] = "key";
        context.Request.Headers["X-Site-URL"] = "https://demo.example.com";
        services.AddSingleton<IHttpContextAccessor>(new HttpContextAccessor { HttpContext = context });

        await using var provider = services.BuildServiceProvider();
        var configuration = await provider.GetRequiredService<IAuthServiceConfigurationClient>().GetByIdAsync(7);

        configuration!.SiteName.Should().Be("Demo");
        authService.Request!.RequestUri.Should().Be("http://auth.test/api/v1/configuration/7");
        authService.Request.Headers.GetValues("X-Activation-Key").Should().Equal("key");
        authService.Request.Headers.GetValues("X-Site-URL").Should().Equal("https://demo.example.com");
    }

    private sealed class FakeAuthService : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            Request = request;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new { configurationId = 7, siteName = "Demo" })
            });
        }
    }
}
