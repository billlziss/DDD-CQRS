using AuthService.Application.Models;
using AuthService.Application.Services;
using Datum.Shared.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.API.Controllers;

[ApiController]
[Route("api/v1/configuration")]
public class ConfigurationController : DatumControllerBase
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
}
