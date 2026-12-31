using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using CompanyEnrichment.API.Authorization;
using CompanyEnrichment.API.Commands;
using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Controllers;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.API.Queries;
using ZissCorp.Shared.Gateway.Authentication;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace CompanyEnrichment.API.Tests;

public class CompaniesAccessTests : IAsyncLifetime
{
    private static readonly Guid Id = Guid.NewGuid();
    private WebApplication _app = null!;
    private HttpClient _client = null!;

    public static IEnumerable<object[]> ReadEndpoints =>
    [
        ["GET", $"api/companies/{Id}"],
        ["GET", "api/companies/by-domain/acme.com"],
        ["GET", "api/companies"]
    ];

    public static IEnumerable<object[]> WriteEndpoints =>
    [
        ["POST", "api/companies"],
        ["POST", $"api/companies/{Id}/enrich"],
        ["POST", $"api/companies/{Id}/refresh"],
        ["POST", "api/companies/bulk-enrich"]
    ];

    public async Task InitializeAsync()
    {
        var getCompanyByIdQuery = HandlerMock.Of<GetCompanyByIdQueryHandler>();
        getCompanyByIdQuery.Setup(h => h.HandleAsync(It.IsAny<GetCompanyByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<CompanyModel>.Failure("none", ResultErrorType.NotFound));
        var getCompanyByDomainQuery = HandlerMock.Of<GetCompanyByDomainQueryHandler>();
        getCompanyByDomainQuery.Setup(h => h.HandleAsync(It.IsAny<GetCompanyByDomainQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<CompanyModel>.Failure("none", ResultErrorType.NotFound));
        var createCompanyCommand = HandlerMock.Of<CreateCompanyCommandHandler>();
        createCompanyCommand.Setup(h => h.HandleAsync(It.IsAny<CreateCompanyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<CompanyModel>.Failure("exists", ResultErrorType.Conflict));
        var enrichCompanyCommand = HandlerMock.Of<EnrichCompanyCommandHandler>();
        enrichCompanyCommand.Setup(h => h.HandleAsync(It.IsAny<EnrichCompanyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<EnrichmentResultModel>.Failure("none", ResultErrorType.NotFound));
        var refreshEnrichmentCommand = HandlerMock.Of<RefreshEnrichmentCommandHandler>();
        refreshEnrichmentCommand.Setup(h => h.HandleAsync(It.IsAny<RefreshEnrichmentCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<EnrichmentResultModel>.Failure("none", ResultErrorType.NotFound));
        var bulkEnrichCommand = HandlerMock.Of<BulkEnrichCommandHandler>();
        bulkEnrichCommand.Setup(h => h.HandleAsync(It.IsAny<BulkEnrichCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<BulkEnrichResultModel>.Failure("none", ResultErrorType.NotFound));

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Microservices:AuthService:BaseUrl"] = "http://auth",
            ["Microservices:ApiKeyService:BaseUrl"] = "http://apikeys"
        });
        builder.Services.AddZissCorpAccessPolicies(builder.Configuration, CompanyPolicies.All);
        builder.Services.AddHttpClient(nameof(JwtBearerAuthenticationHandler))
            .ConfigurePrimaryHttpMessageHandler(() => new RoleAsTokenAuthService());
        builder.Services.AddSingleton<IApiKeyValidator, ScopeAsKeyValidator>();
        builder.Services.AddSingleton(getCompanyByIdQuery.Object);
        builder.Services.AddSingleton(getCompanyByDomainQuery.Object);
        builder.Services.AddSingleton(createCompanyCommand.Object);
        builder.Services.AddSingleton(enrichCompanyCommand.Object);
        builder.Services.AddSingleton(refreshEnrichmentCommand.Object);
        builder.Services.AddSingleton(bulkEnrichCommand.Object);
        builder.Services.AddSingleton(HandlerMock.Of<SearchCompaniesQueryHandler>().Object);
        builder.Services.AddControllers().AddApplicationPart(typeof(CompaniesController).Assembly);

        _app = builder.Build();
        _app.UseAuthentication();
        _app.UseAuthorization();
        _app.MapControllers();
        await _app.StartAsync();
        _client = new HttpClient { BaseAddress = new Uri(_app.Urls.First()) };
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _app.DisposeAsync();
    }

    [Theory]
    [MemberData(nameof(ReadEndpoints))]
    [MemberData(nameof(WriteEndpoints))]
    public async Task Anonymous_callers_are_rejected(string method, string url) =>
        (await SendAsync(method, url)).Should().Be(HttpStatusCode.Unauthorized);

    [Theory]
    [MemberData(nameof(ReadEndpoints))]
    public async Task Reading_needs_a_signed_in_user_or_a_read_key(string method, string url)
    {
        IsAllowed(await SendAsync(method, url, "Authorization", "Bearer User")).Should().BeTrue();
        IsAllowed(await SendAsync(method, url, "X-API-Key", "read:companies")).Should().BeTrue();
        IsAllowed(await SendAsync(method, url, "X-API-Key", "read:properties")).Should().BeFalse();
    }

    [Theory]
    [MemberData(nameof(WriteEndpoints))]
    public async Task Writing_needs_an_admin_or_a_write_key(string method, string url)
    {
        IsAllowed(await SendAsync(method, url, "Authorization", "Bearer User")).Should().BeFalse();
        IsAllowed(await SendAsync(method, url, "X-API-Key", "read:companies")).Should().BeFalse();
        IsAllowed(await SendAsync(method, url, "Authorization", "Bearer Admin")).Should().BeTrue();
        IsAllowed(await SendAsync(method, url, "X-API-Key", "write:companies")).Should().BeTrue();
    }

    [Fact]
    public void Every_endpoint_is_covered_here()
    {
        var actions = typeof(CompaniesController)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        actions.Should().HaveCount(ReadEndpoints.Count() + WriteEndpoints.Count());
    }

    private static bool IsAllowed(HttpStatusCode status)
    {
        status.Should().NotBe(HttpStatusCode.Unauthorized);
        ((int)status).Should().BeLessThan(500);
        return status != HttpStatusCode.Forbidden;
    }

    private async Task<HttpStatusCode> SendAsync(string method, string url, string? header = null, string? value = null)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (method == "POST")
            request.Content = JsonContent.Create(new { name = "Acme", domain = "acme.com", companyIds = new[] { Id } });
        if (header != null)
            request.Headers.Add(header, value);

        using var response = await _client.SendAsync(request);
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
