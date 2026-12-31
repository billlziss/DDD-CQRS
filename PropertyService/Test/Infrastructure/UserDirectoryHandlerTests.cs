using FluentAssertions;
using PropertyService.Infrastructure.Http;
using Xunit;

namespace PropertyService.Tests.Infrastructure;

public class UserDirectoryHandlerTests
{
    [Fact]
    public async Task Agent_calls_go_to_the_directory_with_the_key()
    {
        var sent = await SendAsync("http://directory", "secret", "http://auth/api/v1/agents/child-site?configurationId=1");

        sent.RequestUri.Should().Be(new Uri("http://directory/api/v1/agents/child-site?configurationId=1"));
        sent.Headers.GetValues("X-API-Key").Should().Equal("secret");
    }

    [Theory]
    [InlineData("http://directory", "http://auth/api/users/7")]
    [InlineData(null, "http://auth/api/v1/agents")]
    public async Task Other_calls_never_carry_the_key(string? baseUrl, string url)
    {
        var sent = await SendAsync(baseUrl, "secret", url);

        sent.RequestUri.Should().Be(new Uri(url));
        sent.Headers.Contains("X-API-Key").Should().BeFalse();
    }

    private static async Task<HttpRequestMessage> SendAsync(string? baseUrl, string? apiKey, string url)
    {
        var inner = new Recorder();
        using var invoker = new HttpMessageInvoker(new UserDirectoryHandler(baseUrl, apiKey) { InnerHandler = inner });
        await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, url), CancellationToken.None);
        return inner.Request!;
    }

    private sealed class Recorder : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request;
            return Task.FromResult(new HttpResponseMessage());
        }
    }
}
