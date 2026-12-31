using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;

namespace ZissCorp.Shared.Gateway.Tests;

public static class TestService
{
    public static async Task<WebApplication> StartAsync(
        Dictionary<string, string?> settings,
        Action<WebApplicationBuilder> configureServices,
        Action<WebApplication> configurePipeline)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(settings);
        configureServices(builder);

        var app = builder.Build();
        configurePipeline(app);
        await app.StartAsync();
        return app;
    }
}
