using AuthService.Application.Models;

namespace AuthService.Application.Commands;

/// <summary>
/// Command to refresh authentication tokens.
/// Returns minimal token data per CQRS - use GetCurrentUser query for user info.
/// Validation is handled by FluentValidation (RefreshTokenCommandValidator), not DataAnnotations.
/// </summary>
public class RefreshTokenCommand
{
    public string RefreshToken { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string? Fingerprint { get; set; }
}

