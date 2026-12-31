using System.Security.Claims;
using FluentAssertions;
using ZissCorp.Shared.Gateway.Authentication;

namespace ZissCorp.Shared.Gateway.Tests;

public class AccessPolicyTests
{
    [Theory]
    [InlineData("read:companies", true)]
    [InlineData("READ:Companies", true)]
    [InlineData("admin:*", true)]
    [InlineData("admin:companies", true)]
    [InlineData("read:*", true)]
    [InlineData("write:companies", false)]
    [InlineData("read:properties", false)]
    [InlineData("admin:properties", false)]
    public void Api_key_scopes_follow_the_ApiKeyService_rules(string held, bool accepted) =>
        User(ApiKeyAuthenticationOptions.DefaultScheme, new Claim("scope", held))
            .HasApiKeyScope("read:companies").Should().Be(accepted);

    [Fact]
    public void A_scope_claim_in_a_sign_in_token_does_not_count_as_an_api_key() =>
        User(JwtBearerAuthenticationOptions.DefaultScheme, new Claim("scope", "read:companies"))
            .HasApiKeyScope("read:companies").Should().BeFalse();

    [Fact]
    public void A_role_claim_on_an_api_key_does_not_count_as_a_signed_in_admin() =>
        new ZissCorpAccessPolicy("Write", "write:companies", "Admin")
            .IsSatisfiedBy(User(ApiKeyAuthenticationOptions.DefaultScheme, new Claim(ClaimTypes.Role, "Admin")))
            .Should().BeFalse();

    [Fact]
    public void A_scope_without_a_resource_is_refused()
    {
        var act = () => new ClaimsPrincipal().HasApiKeyScope("read");

        act.Should().Throw<ArgumentException>();
    }

    private static ClaimsPrincipal User(string scheme, params Claim[] claims) =>
        new(new ClaimsIdentity(claims, scheme));
}
