using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ConfigurationService.API.Controllers;
using ConfigurationService.API.Extensions;
using ConfigurationService.Domain.Entities;
using ConfigurationService.Domain.ValueObjects;
using ConfigurationService.Infrastructure.Context;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace ConfigurationService.Tests.API;

public class ConfigurationsControllerTests : IAsyncLifetime
{
    private const string Url = "https://one.example.com";
    private WebApplication _app = null!;
    private HttpClient _client = null!;
    private int _oneId;
    private int _twoId;
    private int _lastId;

    public async Task InitializeAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Server=unused"
        });
        builder.Services.AddConfigurationApiLayer(builder.Configuration);
        builder.Services.AddControllers().AddApplicationPart(typeof(ConfigurationsController).Assembly);

        var database = Guid.NewGuid().ToString();
        builder.Services.RemoveAll<DbContextOptions<ConfigurationDbContext>>();
        builder.Services.AddScoped(_ => new DbContextOptionsBuilder<ConfigurationDbContext>()
            .UseInMemoryDatabase(database).Options);

        _app = builder.Build();
        _app.ConfigureConfigurationPipeline();
        await _app.StartAsync();
        _client = _app.GetTestClient();

        var inactive = Configuration.Create("Off", "https://off.example.com", "KEY-OFF");
        inactive.Deactivate();
        _oneId = await AddAsync(Configuration.Create("One", Url, "KEY-1"));
        _twoId = await AddAsync(Configuration.Create("Two", "https://two.example.com", "KEY-2"));
        await AddAsync(inactive);
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Theory]
    [InlineData("api/v1/configurations/resolve")]
    [InlineData("api/v1/configuration/resolve")]
    public async Task Resolve_WithBody_ReturnsTenant(string path)
    {
        var (status, body) = await PostAsync(path, new { activationKey = "KEY-1", siteUrl = Url });

        status.Should().Be(HttpStatusCode.OK);
        body.GetProperty("isValid").GetBoolean().Should().BeTrue();
        body.GetProperty("configuration").GetProperty("configurationId").GetInt32().Should().Be(_oneId);
    }

    [Theory]
    [InlineData("GET", "X-Activation-Key", "X-Site-URL")]
    [InlineData("GET", "activation_key", "site_url")]
    [InlineData("POST", "activation_key", "site_url")]
    public async Task Resolve_WithHeaders_ReturnsTenant(string method, string keyHeader, string urlHeader)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), "api/v1/configurations/resolve");
        request.Headers.Add(keyHeader, "KEY-1");
        request.Headers.Add(urlHeader, Url);

        var (status, body) = await SendAsync(request);

        status.Should().Be(HttpStatusCode.OK);
        body.GetProperty("configuration").GetProperty("siteName").GetString().Should().Be("One");
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("KEY-1", null)]
    [InlineData("WRONG", Url)]
    [InlineData("KEY-2", Url)]
    [InlineData("KEY-OFF", "https://off.example.com")]
    public async Task Resolve_WithoutValidCredentials_Returns401(string? key, string? url)
    {
        var (status, _) = await PostAsync("api/v1/configurations/resolve", new { activationKey = key, siteUrl = url });

        status.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetById_OwnTenant_ReturnsFullDetails()
    {
        var (status, body) = await SendAsync(AsTenantOne($"api/v1/configurations/{_oneId}"));

        status.Should().Be(HttpStatusCode.OK);
        body.TryGetProperty("fromEmail", out _).Should().BeTrue();
    }

    [Fact]
    public async Task GetById_OtherTenant_ReturnsOnlyIdNameAndUrl()
    {
        var (status, body) = await SendAsync(AsTenantOne($"api/v1/configurations/{_twoId}"));

        status.Should().Be(HttpStatusCode.OK);
        body.EnumerateObject().Select(p => p.Name).Should().BeEquivalentTo("configurationId", "siteName", "siteUrl");
    }

    [Fact]
    public async Task GetById_Unknown_Returns404()
    {
        var (status, _) = await SendAsync(AsTenantOne("api/v1/configurations/9999"));

        status.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetById_WithoutHeaders_Returns401()
    {
        var (status, _) = await SendAsync(new(HttpMethod.Get, $"api/v1/configurations/{_oneId}"));

        status.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("KEY-1", true)]
    [InlineData("WRONG", false)]
    public async Task Validate_ReturnsOnlyWhetherCredentialsAreValid(string key, bool expected)
    {
        var (status, body) = await PostAsync("api/v1/configurations/validate", new { activationKey = key, siteUrl = Url });

        status.Should().Be(HttpStatusCode.OK);
        body.EnumerateObject().Should().ContainSingle();
        body.GetProperty("isValid").GetBoolean().Should().Be(expected);
    }

    [Theory]
    [InlineData("api/v1/configurations/validate")]
    [InlineData("api/v1/configurations/activation")]
    [InlineData("api/v1/pages")]
    public async Task MissingActivationKey_Returns400(string path)
    {
        var (status, _) = await PostAsync(path, new { siteUrl = Url });

        status.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Activation_UpdatesActiveDate()
    {
        await SetActiveDateAsync(DateTime.UtcNow.AddDays(-1));

        var (status, body) = await PostAsync("api/v1/configurations/activation", new { activationKey = "KEY-1", siteUrl = Url });

        status.Should().Be(HttpStatusCode.OK);
        body.GetProperty("status").GetString().Should().Be("success");
        body.GetProperty("data").GetProperty("configurationId").GetInt32().Should().Be(_oneId);
        body.GetProperty("userData").ValueKind.Should().Be(JsonValueKind.Null);
        (await GetActiveDateAsync()).Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Theory]
    [InlineData("WRONG", Url)]
    [InlineData("KEY-OFF", "https://off.example.com")]
    public async Task Activation_WithoutValidCredentials_Returns401(string key, string url)
    {
        var (status, body) = await PostAsync("api/v1/configurations/activation", new { activationKey = key, siteUrl = url });

        status.Should().Be(HttpStatusCode.Unauthorized);
        body.GetProperty("status").GetString().Should().Be("failed");
    }

    [Fact]
    public async Task Pages_UpdatesActiveDate()
    {
        await SetActiveDateAsync(DateTime.UtcNow.AddDays(-1));

        var (status, _) = await PostAsync("api/v1/pages", new { activationKey = "KEY-1", siteUrl = Url });

        status.Should().Be(HttpStatusCode.OK);
        (await GetActiveDateAsync()).Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromMinutes(1));
    }

    [Theory]
    [InlineData("KEY-1", null, HttpStatusCode.OK)]
    [InlineData("KEY-1", Url, HttpStatusCode.OK)]
    [InlineData("KEY-1", "https://two.example.com", HttpStatusCode.Unauthorized)]
    [InlineData(null, null, HttpStatusCode.Unauthorized)]
    public async Task CheckKey_ReturnsExpectedStatus(string? key, string? url, HttpStatusCode expected)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "api/v1/configurations/check-key");
        if (key != null) request.Headers.Add("activation_key", key);
        if (url != null) request.Headers.Add("site_url", url);

        var (status, _) = await SendAsync(request);

        status.Should().Be(expected);
    }

    private static HttpRequestMessage AsTenantOne(string path)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("X-Activation-Key", "KEY-1");
        request.Headers.Add("X-Site-URL", Url);
        return request;
    }

    private Task<(HttpStatusCode Status, JsonElement Body)> PostAsync(string path, object body) =>
        SendAsync(new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) });

    private async Task<(HttpStatusCode Status, JsonElement Body)> SendAsync(HttpRequestMessage request)
    {
        var response = await _client.SendAsync(request);
        return (response.StatusCode, await response.Content.ReadFromJsonAsync<JsonElement>());
    }

    private async Task<int> AddAsync(Configuration configuration)
    {
        await using var scope = _app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ConfigurationDbContext>();
        // The in-memory provider does not assign value object keys the way SQL Server's identity column does
        context.Entry(configuration).Property(c => c.Id).CurrentValue = ConfigurationId.From(++_lastId);
        context.Entry(configuration).State = EntityState.Added;
        await context.SaveChangesAsync();
        return configuration.Id.Value;
    }

    private async Task SetActiveDateAsync(DateTime date)
    {
        await using var scope = _app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ConfigurationDbContext>();
        var configuration = await context.Configurations.SingleAsync(c => c.ActivationKey == "KEY-1");
        context.Entry(configuration).Property(c => c.ActiveDate).CurrentValue = date;
        await context.SaveChangesAsync();
    }

    private async Task<DateTime> GetActiveDateAsync()
    {
        await using var scope = _app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ConfigurationDbContext>();
        return (await context.Configurations.AsNoTracking().SingleAsync(c => c.ActivationKey == "KEY-1")).ActiveDate;
    }
}
