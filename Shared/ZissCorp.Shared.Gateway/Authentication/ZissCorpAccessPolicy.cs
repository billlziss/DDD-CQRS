using System.Security.Claims;

namespace ZissCorp.Shared.Gateway.Authentication;

/// <summary>
/// Who may use an endpoint: an API key holding <paramref name="Scope"/>, or a signed-in user
/// in one of <paramref name="Roles"/>. With no roles, any signed-in user is allowed.
/// </summary>
public record ZissCorpAccessPolicy(string Name, string Scope, params string[] Roles)
{
    public bool IsSatisfiedBy(ClaimsPrincipal user) =>
        user.HasApiKeyScope(Scope) ||
        user.SignedInIdentities().Any(identity =>
            Roles.Length == 0 || Roles.Any(role => identity.HasClaim(ClaimTypes.Role, role)));
}
