using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using FluentAssertions;
using Moq;
using UserDirectoryService.API.Controllers;
using UserDirectoryService.Application.Models;
using Xunit;

namespace UserDirectoryService.Tests.API;

public class AgentsAccessTests : IAsyncLifetime
{
    private readonly DirectoryApp _app = new();
    private HttpClient _client = null!;

    public static IEnumerable<object[]> Endpoints =>
    [
        ["GET", "api/v1/agents?configurationId=1"],
        ["GET", "api/v1/agents/child-site?configurationId=1"],
        ["GET", "api/v1/agents/by-username/sam"],
        ["POST", "api/v1/agents/by-ids"],
        ["GET", "api/v1/agents/admin-ids?configurationId=1"],
        ["GET", "api/v1/agents/recently-modified"]
    ];

    public async Task InitializeAsync()
    {
        _app.Repository.Setup(r => r.GetByUsernameAsync("sam", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AgentDto { Id = 7 });
        _client = await _app.StartAsync();
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _app.DisposeAsync();
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task Only_admins_and_keys_that_may_read_users_get_in(string method, string url)
    {
        (await SendAsync(method, url)).Should().Be(HttpStatusCode.Unauthorized);
        (await SendAsync(method, url, "Authorization", DirectoryApp.Token("User"))).Should().Be(HttpStatusCode.Forbidden);
        (await SendAsync(method, url, "X-API-Key", "read:properties")).Should().Be(HttpStatusCode.Forbidden);
        (await SendAsync(method, url, "Authorization", DirectoryApp.Token("Admin"))).Should().Be(HttpStatusCode.OK);
        (await SendAsync(method, url, "X-API-Key", "read:users")).Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public void Every_endpoint_is_covered_here() =>
        typeof(AgentsController)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Should().HaveCount(Endpoints.Count());

    private async Task<HttpStatusCode> SendAsync(string method, string url, string? header = null, string? value = null)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (method == "POST")
            request.Content = JsonContent.Create(new { userIds = new[] { 7 } });
        if (header != null)
            request.Headers.Add(header, value);

        using var response = await _client.SendAsync(request);
        return response.StatusCode;
    }
}
