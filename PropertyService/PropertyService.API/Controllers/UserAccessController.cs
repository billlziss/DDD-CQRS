using PropertyService.Application.Models.UserAccess;
using PropertyService.Application.Queries.UserAccess;
using ZissCorp.Shared.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PropertyService.API.Controllers;

/// <summary>
/// Controller for user access operations (datum_child_api patterns).
/// Handles listing page access checks for users.
/// Route: /api/v1/user-access
/// </summary>
[ApiController]
[Route("api/v1/user-access")]
public class UserAccessController : ZissCorpControllerBase
{
    private readonly CheckUserPageAccessQueryHandler _checkUserPageAccess;
    private readonly ILogger<UserAccessController> _logger;

    public UserAccessController(
        CheckUserPageAccessQueryHandler checkUserPageAccess,
        ILogger<UserAccessController> logger)
    {
        _checkUserPageAccess = checkUserPageAccess;
        _logger = logger;
    }

    /// <summary>
    /// Check user's access to listing pages (datum_child_api: POST /v1/check-user-page-access-data).
    /// Returns access type: Approved, Pending, Requested, or userNotlogin.
    /// </summary>
    [HttpPost("check")]
    [HttpPost("check-user-page-access-data")] // Legacy route for compatibility
    [AllowAnonymous]
    public async Task<IActionResult> CheckUserPageAccess(
        [FromBody] CheckUserPageAccessRequest request,
        CancellationToken ct)
    {
        // Get user info from claims if authenticated
        int? userId = null;
        string? email = null;
        int? industryRoleId = null;

        if (User.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = User.FindFirst("sub")?.Value ?? User.FindFirst("userId")?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out var parsedUserId))
            {
                userId = parsedUserId;
            }

            email = User.FindFirst("email")?.Value;

            var industryRoleClaim = User.FindFirst("industryRoleId")?.Value;
            if (!string.IsNullOrEmpty(industryRoleClaim) && int.TryParse(industryRoleClaim, out var parsedRoleId))
            {
                industryRoleId = parsedRoleId;
            }
        }

        // Get configuration ID from header or claims
        var configurationId = GetConfigurationId();
        if (!configurationId.HasValue)
        {
            return BadRequest("Configuration ID is required");
        }

        var query = new CheckUserPageAccessQuery
        {
            UserId = userId,
            Email = email,
            IndustryRoleId = industryRoleId,
            ConfigurationId = configurationId.Value,
            IsRequest = request.IsRequest
        };

        var result = await _checkUserPageAccess.HandleAsync(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Gets the configuration ID from request header or claims.
    /// </summary>
    private int? GetConfigurationId()
    {
        // Try to get from X-Configuration-Id header first
        if (Request.Headers.TryGetValue("X-Configuration-Id", out var headerValue) &&
            int.TryParse(headerValue.FirstOrDefault(), out var configId))
        {
            return configId;
        }

        // Try to get from claims
        var configClaim = User.FindFirst("configurationId")?.Value;
        if (!string.IsNullOrEmpty(configClaim) && int.TryParse(configClaim, out var claimConfigId))
        {
            return claimConfigId;
        }

        return null;
    }
}
