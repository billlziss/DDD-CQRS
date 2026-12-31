using System.Security.Claims;
using ZissCorp.Shared.Gateway.Authentication;
using UserDirectoryService.Application.Models;

namespace UserDirectoryService.API.Authorization;

/// <summary>
/// Decides who sees an agent's email, phone numbers and street address.
/// </summary>
public static class ContactDetails
{
    public const string Scope = "read:contacts";

    /// <summary>
    /// API keys need <see cref="Scope"/>. Admins see their own tenant's agents, and super authorized admins see all.
    /// </summary>
    public static bool CanSeeContactDetails(this ClaimsPrincipal user, AgentDto agent) =>
        user.HasApiKeyScope(Scope) ||
        user.SignedInIdentities()
            .Where(identity => identity.HasClaim(ClaimTypes.Role, "Admin"))
            .Any(admin =>
                admin.HasClaim("superauthorizedaccount", "true") ||
                (agent.ConfigurationId is int tenant && admin.HasClaim("sessionconfigurationid", tenant.ToString())));

    public static AgentDto VisibleTo(this AgentDto agent, ClaimsPrincipal user) =>
        user.CanSeeContactDetails(agent) ? agent : agent.WithoutContactDetails();
}
