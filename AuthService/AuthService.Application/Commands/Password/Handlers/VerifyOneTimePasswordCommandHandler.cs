using AuthService.Application.Models.Password;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Commands.Password.Handlers;

public class VerifyOneTimePasswordCommandHandler : IRequestHandler<VerifyOneTimePasswordCommand, PasswordResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetRepository _passwordResetRepository;
    private readonly ILogger<VerifyOneTimePasswordCommandHandler> _logger;

    public VerifyOneTimePasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordResetRepository passwordResetRepository,
        ILogger<VerifyOneTimePasswordCommandHandler> logger)
    {
        _userRepository = userRepository;
        _passwordResetRepository = passwordResetRepository;
        _logger = logger;
    }

    public async Task<PasswordResponse> Handle(VerifyOneTimePasswordCommand request, CancellationToken ct)
    {
        if (request.UserId <= 0 || string.IsNullOrWhiteSpace(request.OneTimePassword))
        {
            return PasswordResponse.Fail("Validation error", 422);
        }

        var user = await _userRepository.GetByIdAsync(UserId.From(request.UserId), ct);
        var passwordReset = await _passwordResetRepository.GetByUserIdAsync(request.UserId, ct);
        if (user == null || passwordReset == null)
        {
            return PasswordResponse.Fail("We can't find a user with that user id.", 404);
        }

        var now = DateTime.UtcNow;
        var validUntil = passwordReset.OneTimePasswordExpiryDate.Add(PasswordResetRules.Lifetime);
        if (now > validUntil)
        {
            passwordReset.Attempt = 0;
            passwordReset.ResendAttempts = 0;
            passwordReset.UpdatedDate = now;
            await _passwordResetRepository.UpsertAsync(passwordReset, ct);
        }

        if (passwordReset.Attempt >= PasswordResetRules.MaxAttempts)
        {
            return Locked();
        }

        if (!PasswordResetRules.Matches(passwordReset.OneTimePassword, request.OneTimePassword))
        {
            passwordReset.Attempt += 1;
            passwordReset.UpdatedDate = now;
            await _passwordResetRepository.UpsertAsync(passwordReset, ct);

            if (passwordReset.Attempt >= PasswordResetRules.MaxAttempts)
            {
                return Locked();
            }

            return new PasswordResponse
            {
                Status = "failed",
                Message = "One-Time Password is incorrect.",
                HttpStatusCode = 404,
                Errors = Array.Empty<string>(),
                Data = Array.Empty<string>(),
                RemoveResend = false
            };
        }

        if (now > validUntil)
        {
            return new PasswordResponse
            {
                Status = "failed",
                Message = "One-Time Password has expired.",
                HttpStatusCode = 404,
                Errors = Array.Empty<string>(),
                Data = Array.Empty<string>(),
                RemoveResend = false
            };
        }

        // reset-password requires this token, which proves that the caller knew the one-time password
        passwordReset.Token = PasswordResetRules.NewResetToken();
        passwordReset.Attempt = 0;
        passwordReset.UpdatedDate = now;
        await _passwordResetRepository.UpsertAsync(passwordReset, ct);

        return new PasswordResponse
        {
            Status = "success",
            Message = "Authentication successfully",
            Errors = Array.Empty<string>(),
            Data = new { Id = user.Id, reset_token = passwordReset.Token }
        };
    }

    private static PasswordResponse Locked() => new()
    {
        Status = "failed",
        Message = "Your account has been temporarily locked, please try again after 30 minutes.",
        HttpStatusCode = 404,
        RemoveResend = true
    };
}



