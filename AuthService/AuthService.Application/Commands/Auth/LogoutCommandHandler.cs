using AuthService.Application.Constants;
using AuthService.Application.Models;
using AuthService.Application.Services;
using AuthService.Domain.ValueObjects;
using ZissCorp.Shared.Api.Results;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Commands.Handlers;

public class LogoutCommandHandler
{
    private readonly IValidator<LogoutCommand> _validator;
    private readonly ITokenService _tokenService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<LogoutCommandHandler> _logger;

    public LogoutCommandHandler(
        IValidator<LogoutCommand> validator,
        ITokenService tokenService,
        IHttpContextAccessor httpContextAccessor,
        ILogger<LogoutCommandHandler> logger)
    {
        _validator = validator;
        _tokenService = tokenService;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public virtual async Task<AuthResult<Unit>> HandleAsync(LogoutCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        // Extract userId from JWT claims (business logic belongs in handler, not controller)
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext?.User?.Identity?.IsAuthenticated != true)
        {
            return AuthResult<Unit>.Unauthorized("User is not authenticated");
        }

        var userIdClaim = httpContext.User.FindFirst(AuthConstants.IdClaimName)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
        {
            return AuthResult<Unit>.Unauthorized("Invalid token - user ID not found");
        }

        var userIdValue = UserId.From(userId);
        var apiContext = string.IsNullOrEmpty(request.ApiContext) ? null : ApiContext.From(request.ApiContext);
        await _tokenService.RevokeRefreshTokenAsync(userIdValue, request.Fingerprint, apiContext);
        _logger.LogInformation("User logged out: {UserId}", userId);
        return AuthResult<Unit>.Ok(Unit.Value);
    }
}

