using System.Net.Http.Json;
using FluentAssertions;
using Moq;
using UserDirectoryService.Application.Models;
using Xunit;

namespace UserDirectoryService.Tests.API;

public class ContactDetailsTests : IAsyncLifetime
{
    private const int Tenant = 1;

    private readonly DirectoryApp _app = new();
    private HttpClient _client = null!;

    private static AgentDto Sam(int? configurationId = Tenant) => new()
    {
        Id = 7,
        FirstName = "Sam",
        City = "Phoenix",
        ConfigurationId = configurationId,
        Username = "sam@example.com",
        Email = "sam@example.com",
        Street = "1 Main St",
        Suite = "2",
        ZipCode = "85001",
        Address = "1 Main St, Phoenix",
        WorkPhone = "555-0100",
        MobilePhone = "555-0101"
    };

    public async Task InitializeAsync()
    {
        var repository = _app.Repository;
        repository.Setup(r => r.GetByConfigurationIdAsync(Tenant, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync([Sam()]);
        repository.Setup(r => r.GetByChildSiteAsync(Tenant, null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new[] { Sam() }, Sam()));
        repository.Setup(r => r.GetByUsernameAsync("sam", It.IsAny<CancellationToken>())).ReturnsAsync(Sam());
        repository.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([Sam(configurationId: null)]);
        _client = await _app.StartAsync();
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _app.DisposeAsync();
    }

    public static IEnumerable<object[]> Callers =>
    [
        ["X-API-Key", "read:users", false, false],
        ["X-API-Key", "read:users,read:contacts", true, true],
        ["Authorization", DirectoryApp.Token("Admin", Tenant), true, false],
        ["Authorization", DirectoryApp.Token("Admin", configurationId: 2), false, false],
        ["Authorization", DirectoryApp.Token("Admin", configurationId: 2, superAuthorized: true), true, true]
    ];

    [Theory]
    [MemberData(nameof(Callers))]
    public async Task Contact_details_depend_on_the_caller(string header, string value, bool sameTenantLists, bool byIds)
    {
        _client.DefaultRequestHeaders.Add(header, value);

        var list = await _client.GetFromJsonAsync<List<AgentDto>>("api/v1/agents?configurationId=1");
        var childSite = await _client.GetFromJsonAsync<GetAgentsByChildSiteResponse>("api/v1/agents/child-site?configurationId=1");
        var single = await _client.GetFromJsonAsync<AgentDto>("api/v1/agents/by-username/sam");
        var response = await _client.PostAsJsonAsync("api/v1/agents/by-ids", new { userIds = new[] { 7 } });
        var many = await response.Content.ReadFromJsonAsync<List<AgentDto>>();

        ShouldShowContactDetails(list!.Single(), sameTenantLists);
        ShouldShowContactDetails(childSite!.Agents.Single(), sameTenantLists);
        ShouldShowContactDetails(childSite.SuperAdmin!, sameTenantLists);
        ShouldShowContactDetails(single!, sameTenantLists);
        ShouldShowContactDetails(many!.Single(), byIds);
    }

    [Fact]
    public void A_username_that_is_not_an_email_address_stays() =>
        new AgentDto { Username = "sam" }.WithoutContactDetails().Username.Should().Be("sam");

    private static void ShouldShowContactDetails(AgentDto agent, bool shown)
    {
        agent.FirstName.Should().Be("Sam");
        agent.City.Should().Be("Phoenix");
        new[] { agent.Email, agent.Username, agent.Street, agent.Suite, agent.ZipCode, agent.Address, agent.WorkPhone, agent.MobilePhone }
            .Should().OnlyContain(field => (field != null) == shown);
    }
}
