using AuthService.Application.Constants;
using AuthService.Application.Models;
using AuthService.Application.Services;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace AuthService.Application.Queries.Handlers;

public class GetCurrentUserQueryHandler
{
    private readonly IValidator<GetCurrentUserQuery> _validator;
    private readonly ITokenService _tokenService;
    private readonly IUserRepository _userRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public GetCurrentUserQueryHandler(
        IValidator<GetCurrentUserQuery> validator,
        ITokenService tokenService,
        IUserRepository userRepository,
        IHttpContextAccessor httpContextAccessor)
    {
        _validator = validator;
        _tokenService = tokenService;
        _userRepository = userRepository;
        _httpContextAccessor = httpContextAccessor;
    }

    public virtual async Task<AuthResult<UserInfo>> HandleAsync(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        // Extract token from Authorization header (business logic belongs in handler, not controller)
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
        {
            return AuthResult<UserInfo>.Unauthorized("HttpContext not available");
        }

        var authHeader = httpContext.Request.Headers.Authorization.FirstOrDefault();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return AuthResult<UserInfo>.Unauthorized("No token provided");
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();
        if (string.IsNullOrEmpty(token))
        {
            return AuthResult<UserInfo>.Unauthorized("No token provided");
        }

        var validationResult = await _tokenService.ValidateTokenAsync(token);
        if (!validationResult.IsValid || validationResult.User == null)
        {
            return AuthResult<UserInfo>.Unauthorized(validationResult.Error ?? AuthConstants.InvalidTokenError);
        }

        var userId = UserId.From(validationResult.User.Id);
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            return AuthResult<UserInfo>.NotFound(AuthConstants.UserNotFoundError);
        }

        var roles = await _userRepository.GetRolesAsync(user, cancellationToken);

        return AuthResult<UserInfo>.Ok(new UserInfo
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = roles,
            IsSuperAuthorizedAccount = user.IsSuperAuthorizedAccount ?? false,
            ConfigurationId = user.ConfigurationId,
            IsParentSiteUser = user.IsParentSiteUser
        });
    }
}

