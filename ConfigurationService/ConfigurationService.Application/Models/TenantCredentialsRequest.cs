using System.ComponentModel.DataAnnotations;

namespace ConfigurationService.Application.Models;

/// <summary>
/// Activation key and site URL that prove which tenant the caller is.
/// </summary>
public class TenantCredentialsRequest
{
    [Required]
    [StringLength(TenantCredentialLimits.MaxLength)]
    public string? ActivationKey { get; set; }

    [Required]
    [StringLength(TenantCredentialLimits.MaxLength)]
    public string? SiteUrl { get; set; }
}

/// <summary>
/// Request model for recording a page view. The site URL is optional.
/// </summary>
public class AddPageRequest
{
    [Required]
    [StringLength(TenantCredentialLimits.MaxLength)]
    public string? ActivationKey { get; set; }

    [StringLength(TenantCredentialLimits.MaxLength)]
    public string? SiteUrl { get; set; }
}

public static class TenantCredentialLimits
{
    public const int MaxLength = 2048;
}
