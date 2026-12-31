using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using ZissCorp.Shared.Gateway.CorrelationId;

namespace ZissCorp.Shared.Gateway.Tests;

public class CorrelationIdTests : IAsyncLifetime
{
    private readonly StubHttpHandler _otherService = new(_ => new HttpResponseMessage());
    private WebApplication _app = null!;

    public async Task InitializeAsync() => _app = await TestService.StartAsync(
        [],
        builder =>
        {
            builder.Services.AddCorrelationIdTracking();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddTransient<CorrelationIdDelegatingHandler>();
            builder.Services.AddHttpClient("other")
                .AddHttpMessageHandler<CorrelationIdDelegatingHandler>()
                .ConfigurePrimaryHttpMessageHandler(() => _otherService);
        },
        app =>
        {
            app.UseCorrelationId();
            app.MapGet("/", (HttpContext context, ICorrelationIdProvider provider) =>
                $"{context.GetCorrelationId()} {provider.CorrelationId}");
            app.MapGet("/forward", async (IHttpClientFactory clients) =>
            {
                await clients.CreateClient("other").GetAsync("http://other/");
            });
        });

    public async Task DisposeAsync() => await _app.DisposeAsync();

    [Theory]
    [InlineData("X-Correlation-ID")]
    [InlineData("X-Request-ID")]
    [InlineData("Request-Id")]
    [InlineData("X-Ms-Request-Id")]
    [InlineData("Correlation-Context")]
    public async Task Incoming_id_reaches_the_code_and_the_response(string header)
    {
        var response = await GetAsync("/", (header, "abc-123"));

        ResponseId(response).Should().Be("abc-123");
        (await response.Content.ReadAsStringAsync()).Should().Be("abc-123 abc-123");
    }

    [Fact]
    public async Task First_header_in_the_list_wins()
    {
        var response = await GetAsync("/", ("Request-Id", "second"), ("X-Correlation-ID", "first"));

        ResponseId(response).Should().Be("first");
    }

    public static TheoryData<string?> UnusableIds => new() { null, new string('a', 129), "has space", "caf\u00e9" };

    [Theory]
    [MemberData(nameof(UnusableIds))]
    public async Task Missing_or_unusable_id_is_replaced(string? id)
    {
        var context = await _app.GetTestServer().SendAsync(c =>
        {
            c.Request.Path = "/";
            if (id != null) c.Request.Headers["X-Correlation-ID"] = id;
        });

        Guid.TryParse(context.Response.Headers["X-Correlation-ID"], out _).Should().BeTrue();
    }

    [Fact]
    public async Task Id_is_forwarded_to_other_services()
    {
        await GetAsync("/forward", ("X-Correlation-ID", "abc-123"));

        _otherService.Requests.Should().ContainSingle()
            .Which.Headers.GetValues("X-Correlation-ID").Should().Equal("abc-123");
    }

    [Fact]
    public async Task Calls_outside_a_request_go_out_without_an_id()
    {
        await _app.Services.GetRequiredService<IHttpClientFactory>().CreateClient("other").GetAsync("http://other/");

        _otherService.Requests.Should().ContainSingle()
            .Which.Headers.Contains("X-Correlation-ID").Should().BeFalse();
    }

    private Task<HttpResponseMessage> GetAsync(string path, params (string Name, string Value)[] headers)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);
        foreach (var (name, value) in headers)
            request.Headers.TryAddWithoutValidation(name, value);
        return _app.GetTestClient().SendAsync(request);
    }

    private static string ResponseId(HttpResponseMessage response) =>
        response.Headers.GetValues("X-Correlation-ID").Single();
}
