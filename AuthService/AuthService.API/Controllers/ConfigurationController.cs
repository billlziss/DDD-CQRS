using AuthService.Application.Models;
using AuthService.Application.Services;
using ZissCorp.Shared.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.API.Controllers;

[ApiController]
[Route("api/v1/configuration")]
public class ConfigurationController : ZissCorpControllerBase
{
    private readonly ITenantResolutionService _tenantResolutionService;

    public ConfigurationController(ITenantResolutionService tenantResolutionService)
    {
        _tenantResolutionService = tenantResolutionService;
    }

    /// <summary>
    /// Resolve a tenant by activation key and site URL. Called by TenantResolutionMiddleware in other services.
    /// </summary>
    [HttpPost("resolve")]
    [AllowAnonymous]
    public async Task<IActionResult> Resolve([FromBody] TenantResolutionRequest request, CancellationToken ct)
    {
        var configuration = await _tenantResolutionService.ResolveByActivationKeyAndSiteUrlAsync(
            request.ActivationKey, request.SiteUrl, ct);

        return Ok(new TenantResolutionResponse
        {
            IsValid = configuration != null,
            Configuration = configuration,
            ErrorMessage = configuration == null ? "Invalid activation key or site URL" : null
        });
    }

    /// <summary>
    /// Get a tenant by ID. The caller proves which tenant it is with the X-Activation-Key and X-Site-URL headers.
    /// It gets its own full details, but only the name and address of another tenant's site.
    /// </summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous] // The tenant headers are checked below instead of a user token
    public async Task<IActionResult> GetById(
        int id,
        [FromHeader(Name = "X-Activation-Key")] string? activationKey,
        [FromHeader(Name = "X-Site-URL")] string? siteUrl,
        CancellationToken ct)
    {
        var caller = await _tenantResolutionService.ResolveByActivationKeyAndSiteUrlAsync(
            activationKey ?? string.Empty, siteUrl ?? string.Empty, ct);

        if (caller == null)
            return ApiError("Valid X-Activation-Key and X-Site-URL headers are required", ResultErrorType.Unauthorized);

        if (caller.ConfigurationId == id)
            return Ok(caller);

        var other = await _tenantResolutionService.ResolveByIdAsync(id, ct);

        return other == null
            ? ApiError("Configuration not found", ResultErrorType.NotFound)
            : Ok(new PublicConfigurationInfo(other.ConfigurationId, other.SiteName, other.SiteUrl));
    }
}
