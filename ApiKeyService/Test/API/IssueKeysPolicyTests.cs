using System.Security.Claims;
using ApiKeyService.API.Controllers;
using ApiKeyService.API.Extensions;
using ZissCorp.Shared.Gateway.Authentication;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ApiKeyService.Tests.API;

public class IssueKeysPolicyTests
{
    [Theory]
    [InlineData(JwtBearerAuthenticationOptions.DefaultScheme, ClaimTypes.Role, "User", false)]
    [InlineData(JwtBearerAuthenticationOptions.DefaultScheme, ClaimTypes.Role, "Admin", true)]
    [InlineData(ApiKeyAuthenticationOptions.DefaultScheme, "scope", "read:apikeys", false)]
    [InlineData(ApiKeyAuthenticationOptions.DefaultScheme, "scope", "write:apikeys", true)]
    public async Task Only_admins_and_key_managing_keys_may_issue_keys(string scheme, string claim, string value, bool allowed)
    {
        var policy = typeof(ApiKeysController).GetMethod(nameof(ApiKeysController.Create))!
            .GetCustomAttributes(typeof(AuthorizeAttribute), false).Cast<AuthorizeAttribute>().Single().Policy!;
        var services = new ServiceCollection().AddLogging();
        services.AddAuthorization();
        services.AddApiAuthorization(new ConfigurationBuilder().Build());
        services.Remove(services.Single(s => s.ServiceType == typeof(IAuthorizationHandler)
            && s.ImplementationType?.Name == "DynamicScopeAuthorizationHandler"));
        var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(claim, value)], scheme));

        var result = await services.BuildServiceProvider()
            .GetRequiredService<IAuthorizationService>().AuthorizeAsync(user, policy);

        result.Succeeded.Should().Be(allowed);
    }
}
