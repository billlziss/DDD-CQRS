using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ZissCorp.Shared.Api;
using ZissCorp.Shared.Gateway.CorrelationId;
using ZissCorp.Shared.Api.Errors;
using ZissCorp.Shared.Api.Exceptions;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ApiKeyService.Tests.Shared;

public class ErrorHandlingTests : IAsyncLifetime
{
    private WebApplication _app = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddCorrelationIdTracking();
        builder.Services.AddZissCorpErrorHandling();
        builder.Services.AddControllers().AddApplicationPart(typeof(ErrorProbeController).Assembly);

        _app = builder.Build();
        _app.UseCorrelationId();
        _app.UseZissCorpErrorHandling(typeof(FormatException));
        _app.MapControllers();
        await _app.StartAsync();
        _client = _app.GetTestClient();
    }

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Theory]
    [InlineData("throw/bad-request", 400, "bad-request")]
    [InlineData("throw/domain", 400, "domain")]
    [InlineData("throw/not-found", 404, "not-found")]
    [InlineData("throw/conflict", 409, "conflict")]
    [InlineData("throw/unexpected", 500, "An unexpected error occurred")]
    [InlineData("text", 400, "Name is required")]
    public async Task Errors_HaveStatusMessageAndCorrelationId(string path, int status, string message)
    {
        var (response, body) = await SendAsync(new HttpRequestMessage(HttpMethod.Get, $"probe/{path}"));

        ((int)response.StatusCode).Should().Be(status);
        body.GetProperty("status").GetString().Should().Be("error");
        body.GetProperty("message").GetString().Should().Be(message);
        body.GetProperty("correlationId").GetString().Should().Be("test-id");
        response.Headers.GetValues("X-Correlation-ID").Should().Equal("test-id");
    }

    [Fact]
    public async Task ObjectBody_KeepsItsFieldsAndGainsCorrelationId()
    {
        var (_, body) = await SendAsync(new HttpRequestMessage(HttpMethod.Get, "probe/object"));

        body.GetProperty("error").GetString().Should().Be("Not here");
        body.GetProperty("correlationId").GetString().Should().Be("test-id");
    }

    [Fact]
    public async Task UnknownRoute_ReturnsBody()
    {
        var (response, body) = await SendAsync(new HttpRequestMessage(HttpMethod.Get, "nothing-here"));

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        body.GetProperty("correlationId").GetString().Should().Be("test-id");
    }

    [Fact]
    public async Task MalformedJson_ReturnsFieldErrorWithoutTypeNames()
    {
        var (response, body) = await SendAsync(new HttpRequestMessage(HttpMethod.Post, "probe")
        {
            Content = new StringContent("{\"count\":\"abc\"}", Encoding.UTF8, "application/json")
        });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        body.GetProperty("message").GetString().Should().Be("Validation failed");
        body.GetProperty("errors").EnumerateArray().Select(e => e.GetProperty("field").GetString()).Should().Equal("count");
        body.GetRawText().Should().NotContain("System.");
        body.GetProperty("correlationId").GetString().Should().Be("test-id");
    }

    [Fact]
    public async Task Success_IsUnchanged()
    {
        var (response, body) = await SendAsync(new HttpRequestMessage(HttpMethod.Post, "probe")
        {
            Content = JsonContent.Create(new { count = 1 })
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        body.TryGetProperty("correlationId", out _).Should().BeFalse();
    }

    [Fact]
    public async Task OversizedCorrelationId_IsReplaced()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "probe/text");
        request.Headers.Add("X-Correlation-ID", new string('a', 129));

        var response = await _client.SendAsync(request);

        Guid.TryParse(response.Headers.GetValues("X-Correlation-ID").Single(), out _).Should().BeTrue();
    }

    private async Task<(HttpResponseMessage Response, JsonElement Body)> SendAsync(HttpRequestMessage request)
    {
        request.Headers.Add("X-Correlation-ID", "test-id");
        var response = await _client.SendAsync(request);
        return (response, await response.Content.ReadFromJsonAsync<JsonElement>());
    }
}

[Route("probe")]
public class ErrorProbeController : ZissCorpControllerBase
{
    [HttpGet("throw/{kind}")]
    public IActionResult Throw(string kind) => throw (kind switch
    {
        "bad-request" => new BadRequestException(kind),
        "domain" => new FormatException(kind),
        "not-found" => new NotFoundException(kind),
        "conflict" => new ConflictException(kind),
        _ => new InvalidOperationException("internal detail")
    });

    [HttpGet("text")]
    public IActionResult Text() => BadRequest("Name is required");

    [HttpGet("object")]
    public IActionResult Object() => NotFound(new { error = "Not here" });

    [HttpPost]
    public IActionResult Post([FromBody] ProbeRequest request) => ApiOk(request.Count);
}

public class ProbeRequest
{
    public int Count { get; set; }
}
