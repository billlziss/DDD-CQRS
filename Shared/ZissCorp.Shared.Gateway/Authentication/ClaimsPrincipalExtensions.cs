using System.Security.Claims;

namespace ZissCorp.Shared.Gateway.Authentication;

public static class ClaimsPrincipalExtensions
{
    private const string ScopeClaimType = "scope";

    /// <summary>
    /// Identities that came from a user's sign-in token rather than an API key.
    /// </summary>
    public static IEnumerable<ClaimsIdentity> SignedInIdentities(this ClaimsPrincipal user) =>
        user.Identities.Where(i =>
            i.IsAuthenticated && i.AuthenticationType == JwtBearerAuthenticationOptions.DefaultScheme);

    /// <summary>
    /// True when the caller's API key holds the scope. Follows the same rules as ApiKeyService:
    /// exact match, "admin:*", "admin:{resource}" and "{action}:*".
    /// </summary>
    public static bool HasApiKeyScope(this ClaimsPrincipal user, string requiredScope)
    {
        var parts = requiredScope.Split(':');
        if (parts.Length != 2)
            throw new ArgumentException("A scope must look like 'action:resource'.", nameof(requiredScope));

        string[] accepted = [requiredScope, "admin:*", $"admin:{parts[1]}", $"{parts[0]}:*"];

        return user.Identities
            .Where(i => i.IsAuthenticated && i.AuthenticationType == ApiKeyAuthenticationOptions.DefaultScheme)
            .SelectMany(i => i.FindAll(ScopeClaimType))
            .Any(claim => accepted.Contains(claim.Value, StringComparer.OrdinalIgnoreCase));
    }
}
