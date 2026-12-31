using ConfigurationService.API.Models;
using ConfigurationService.Application.Models;
using ConfigurationService.Application.Services;
using ZissCorp.Shared.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ConfigurationService.API.Controllers;

/// <summary>
/// Tenant lookup and activation. Callers identify themselves with their activation key and site URL,
/// because these endpoints run before a user signs in.
/// </summary>
[Route("api/v1/configurations")]
public class ConfigurationsController : ZissCorpControllerBase
{
    private const string MissingCredentials = "Activation key and site URL are required, in the body or headers";
    private const string InvalidCredentials = "Invalid activation key or site URL, or the configuration is inactive or expired";
    private const string InvalidKey = "Plugin key is not valid please contact administrator";

    private readonly ITenantResolutionService _tenantResolution;
    private readonly IConfigurationCommandService _commands;

    public ConfigurationsController(
        ITenantResolutionService tenantResolution,
        IConfigurationCommandService commands)
    {
        _tenantResolution = tenantResolution;
        _commands = commands;
    }

    [HttpGet("health")]
    public IActionResult Health() =>
        Ok(new { status = "healthy", service = "configuration", timestamp = DateTime.UtcNow });

    /// <summary>
    /// Resolves a tenant from the body, or from the headers when the body is empty.
    /// TenantResolutionMiddleware in the other services calls the singular route.
    /// </summary>
    [HttpPost("resolve")]
    [HttpPost("/api/v1/configuration/resolve")]
    public Task<IActionResult> Resolve(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] TenantResolutionRequest? request,
        [FromHeader] TenantHeaders headers,
        CancellationToken ct) =>
        ResolveAsync(request?.ActivationKey ?? headers.Key, request?.SiteUrl ?? headers.Url, ct);

    /// <summary>
    /// Resolves a tenant from the headers.
    /// </summary>
    [HttpGet("resolve")]
    public Task<IActionResult> Resolve([FromHeader] TenantHeaders headers, CancellationToken ct) =>
        ResolveAsync(headers.Key, headers.Url, ct);

    /// <summary>
    /// Gets a tenant by ID. The tenant headers are required. A tenant gets its own full details,
    /// but only the ID, name and address of another tenant.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, [FromHeader] TenantHeaders headers, CancellationToken ct)
    {
        var caller = await _tenantResolution.ResolveByActivationKeyAndSiteUrlAsync(headers.Key, headers.Url, ct);
        if (caller == null)
            return ApiError("Valid X-Activation-Key and X-Site-URL headers are required", ResultErrorType.Unauthorized);

        if (caller.ConfigurationId == id)
            return Ok(caller);

        var other = await _tenantResolution.ResolveByIdAsync(id, ct);
        return other == null
            ? ApiError("Configuration not found or inactive", ResultErrorType.NotFound)
            : Ok(new ConfigurationSummary(other.ConfigurationId, other.SiteName, other.SiteUrl));
    }

    /// <summary>
    /// Checks tenant credentials without returning any tenant details.
    /// </summary>
    [HttpPost("validate")]
    public async Task<IActionResult> Validate([FromBody] TenantCredentialsRequest request, CancellationToken ct) =>
        Ok(new { isValid = await _tenantResolution.ValidateCredentialsAsync(request.ActivationKey!, request.SiteUrl!, ct) });

    /// <summary>
    /// Activates a site plugin and records when it was last active.
    /// </summary>
    [HttpPost("activation")]
    public async Task<IActionResult> Activate([FromBody] TenantCredentialsRequest request, CancellationToken ct)
    {
        var result = await _commands.ActivateAsync(request.ActivationKey!, request.SiteUrl!, ct);

        return result.IsSuccess
            ? Ok(LegacyTenantResponse.For(result.Value!, Array.Empty<string>()))
            : Unauthorized(LegacyResponse.Failed(result.Error!));
    }

    /// <summary>
    /// Checks an activation key from the headers, and the site URL too when it is sent.
    /// </summary>
    [HttpGet("check-key")]
    public async Task<IActionResult> CheckKey([FromHeader] TenantHeaders headers, CancellationToken ct)
    {
        var configuration = string.IsNullOrWhiteSpace(headers.Url)
            ? await _tenantResolution.ResolveByActivationKeyAsync(headers.Key, ct)
            : await _tenantResolution.ResolveByActivationKeyAndSiteUrlAsync(headers.Key, headers.Url, ct);

        return configuration == null
            ? Unauthorized(LegacyResponse.Failed(InvalidKey))
            : Ok(LegacyTenantResponse.For(configuration, string.Empty));
    }

    /// <summary>
    /// Records that a site is in use. It succeeds even for an unknown key, so that a page never fails to load.
    /// </summary>
    [HttpPost("/api/v1/pages")]
    public async Task<IActionResult> AddPage([FromBody] AddPageRequest request, CancellationToken ct)
    {
        await _commands.AddPageAsync(request.ActivationKey!, request.SiteUrl, ct);
        return Ok(new LegacyResponse { Data = new { } });
    }

    private async Task<IActionResult> ResolveAsync(string activationKey, string siteUrl, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(activationKey) || string.IsNullOrWhiteSpace(siteUrl))
            return ApiError(MissingCredentials, ResultErrorType.Unauthorized);

        var configuration = await _tenantResolution.ResolveByActivationKeyAndSiteUrlAsync(activationKey, siteUrl, ct);

        return configuration == null
            ? ApiError(InvalidCredentials, ResultErrorType.Unauthorized)
            : Ok(new TenantResolutionResponse { IsValid = true, Configuration = configuration });
    }
}
