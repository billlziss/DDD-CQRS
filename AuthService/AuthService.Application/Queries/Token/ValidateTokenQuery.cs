using AuthService.Application.Models;

namespace AuthService.Application.Queries;

/// <summary>
/// Query to validate an access token.
/// Validation is handled by FluentValidation (ValidateTokenQueryValidator), not DataAnnotations.
/// </summary>
public class ValidateTokenQuery
{
    public string AccessToken { get; set; } = string.Empty;
}

