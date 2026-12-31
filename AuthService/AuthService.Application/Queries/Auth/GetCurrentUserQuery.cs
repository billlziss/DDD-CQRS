using AuthService.Application.Models;

namespace AuthService.Application.Queries;

/// <summary>
/// Query to get current user information from JWT token.
/// AccessToken is extracted from Authorization header by the handler using IHttpContextAccessor.
/// </summary>
public class GetCurrentUserQuery
{
    // Token is extracted from HttpContext by handler
}

