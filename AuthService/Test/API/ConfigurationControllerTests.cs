using System.Reflection;
using AuthService.API.Controllers;
using AuthService.Application.Models;
using AuthService.Application.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace AuthService.Test.API;

public class ConfigurationControllerTests
{
    private readonly Mock<ITenantResolutionService> _tenants = new();

    [Fact]
    public void Resolve_ShouldBeServedAtTheAddressOtherServicesCall()
    {
        var prefix = typeof(ConfigurationController).GetCustomAttribute<RouteAttribute>()!.Template;
        var action = typeof(ConfigurationController).GetMethod(nameof(ConfigurationController.Resolve))!
            .GetCustomAttribute<HttpPostAttribute>()!.Template;

        $"{prefix}/{action}".Should().Be("api/v1/configuration/resolve");
    }

    [Fact]
    public async Task Resolve_WithValidCredentials_ShouldReturnTheConfiguration()
    {
        _tenants.Setup(t => t.ResolveByActivationKeyAndSiteUrlAsync("key", "https://demo.example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConfigurationInfo { ConfigurationId = 7 });

        var response = await Resolve("key");

        response.IsValid.Should().BeTrue();
        response.Configuration!.ConfigurationId.Should().Be(7);
    }

    [Fact]
    public async Task Resolve_WithUnknownCredentials_ShouldNotBeValid()
    {
        var response = await Resolve("wrong");

        response.IsValid.Should().BeFalse();
        response.Configuration.Should().BeNull();
    }

    [Fact]
    public async Task GetById_ForTheCallersOwnTenant_ShouldReturnTheFullDetails()
    {
        SetUpCaller();

        var result = await GetById(7, "key");

        result.Should().BeOfType<OkObjectResult>().Which.Value.Should().BeOfType<ConfigurationInfo>()
            .Which.FromEmail.Should().Be("own@example.com");
    }

    [Fact]
    public async Task GetById_ForAnotherTenant_ShouldReturnOnlyTheSiteNameAndAddress()
    {
        SetUpCaller();
        _tenants.Setup(t => t.ResolveByIdAsync(8, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConfigurationInfo { ConfigurationId = 8, SiteName = "Other", SiteUrl = "other.example.com", FromEmail = "secret@example.com" });

        var result = await GetById(8, "key");

        result.Should().BeOfType<OkObjectResult>().Which.Value.Should()
            .Be(new PublicConfigurationInfo(8, "Other", "other.example.com"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("wrong")]
    public async Task GetById_WithoutValidTenantHeaders_ShouldBeUnauthorized(string? activationKey)
    {
        SetUpCaller();

        var result = await GetById(7, activationKey);

        result.Should().BeOfType<UnauthorizedObjectResult>();
        _tenants.Verify(t => t.ResolveByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetById_ForAnUnknownTenant_ShouldBeNotFound()
    {
        SetUpCaller();

        (await GetById(99, "key")).Should().BeOfType<NotFoundObjectResult>();
    }

    private void SetUpCaller() =>
        _tenants.Setup(t => t.ResolveByActivationKeyAndSiteUrlAsync("key", "https://demo.example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ConfigurationInfo { ConfigurationId = 7, FromEmail = "own@example.com" });

    private Task<IActionResult> GetById(int id, string? activationKey) =>
        new ConfigurationController(_tenants.Object).GetById(id, activationKey, "https://demo.example.com", CancellationToken.None);

    private async Task<TenantResolutionResponse> Resolve(string activationKey)
    {
        var request = new TenantResolutionRequest { ActivationKey = activationKey, SiteUrl = "https://demo.example.com" };
        var result = await new ConfigurationController(_tenants.Object).Resolve(request, CancellationToken.None);
        return (TenantResolutionResponse)((OkObjectResult)result).Value!;
    }
}
