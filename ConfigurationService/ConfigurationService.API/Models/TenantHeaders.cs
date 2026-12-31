using System.ComponentModel.DataAnnotations;
using ConfigurationService.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace ConfigurationService.API.Models;

/// <summary>
/// Tenant credentials from the request headers. The activation_key and site_url names are for older clients.
/// Prefer the X- names, because some proxies drop headers that contain underscores.
/// </summary>
public class TenantHeaders
{
    [FromHeader(Name = "X-Activation-Key")]
    [StringLength(TenantCredentialLimits.MaxLength)]
    public string? ActivationKey { get; set; }

    [FromHeader(Name = "X-Site-URL")]
    [StringLength(TenantCredentialLimits.MaxLength)]
    public string? SiteUrl { get; set; }

    [FromHeader(Name = "activation_key")]
    [StringLength(TenantCredentialLimits.MaxLength)]
    public string? LegacyActivationKey { get; set; }

    [FromHeader(Name = "site_url")]
    [StringLength(TenantCredentialLimits.MaxLength)]
    public string? LegacySiteUrl { get; set; }

    public string Key => ActivationKey ?? LegacyActivationKey ?? string.Empty;
    public string Url => SiteUrl ?? LegacySiteUrl ?? string.Empty;
}
