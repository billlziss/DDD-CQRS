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

    private async Task<TenantResolutionResponse> Resolve(string activationKey)
    {
        var request = new TenantResolutionRequest { ActivationKey = activationKey, SiteUrl = "https://demo.example.com" };
        var result = await new ConfigurationController(_tenants.Object).Resolve(request, CancellationToken.None);
        return (TenantResolutionResponse)((OkObjectResult)result).Value!;
    }
}
