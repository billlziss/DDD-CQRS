using AuthService.Application.Models;
using AuthService.Application.Services;
using FluentValidation;

namespace AuthService.Application.Commands.Handlers;

public class RefreshTokenCommandHandler
{
    private readonly IValidator<RefreshTokenCommand> _validator;
    private readonly ITokenService _tokenService;

    public RefreshTokenCommandHandler(IValidator<RefreshTokenCommand> validator, ITokenService tokenService)
    {
        _validator = validator;
        _tokenService = tokenService;
    }

    public virtual async Task<AuthResult<TokenCreatedResult>> HandleAsync(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        return await _tokenService.RefreshTokensAsync(request.RefreshToken, request.AccessToken, request.Fingerprint);
    }
}

