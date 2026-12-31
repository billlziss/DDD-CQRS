using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DocumentService.API.Extensions;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DocumentService.Tests.API;

public class DocumentPipelineTests
{
    [Fact]
    public async Task FailedValidation_Returns400WithCorrelationId()
    {
        await using var app = await StartAsync();

        var response = await app.GetTestClient().GetAsync("/test/invalid");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        body.GetProperty("errors")[0].GetProperty("field").GetString().Should().Be("PropertyId");
        body.GetProperty("correlationId").GetString()
            .Should().Be(response.Headers.GetValues("X-Correlation-ID").Single());
    }

    [Fact]
    public async Task MissingToken_Returns401WithBody()
    {
        await using var app = await StartAsync();

        var response = await app.GetTestClient().GetAsync("/api/v1/documents/vault/1");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        body.GetProperty("correlationId").GetString().Should().NotBeNullOrEmpty();
    }

    private static async Task<WebApplication> StartAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Server=unused;Database=unused",
            ["Microservices:AuthService:BaseUrl"] = "http://unused"
        });
        builder.Services.AddDocumentApiLayer(builder.Configuration);
        builder.Services.AddControllers().AddApplicationPart(typeof(DocumentService.API.Controllers.DocumentVaultController).Assembly);

        var app = builder.Build();
        app.ConfigureDocumentPipeline();
        app.MapGet("/test/invalid", IResult () =>
            throw new ValidationException(new[] { new ValidationFailure("PropertyId", "Required") }));
        await app.StartAsync();
        return app;
    }
}
