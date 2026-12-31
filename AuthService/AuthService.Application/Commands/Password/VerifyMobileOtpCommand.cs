using AuthService.Application.Models.Password;
using MediatR;

namespace AuthService.Application.Commands.Password;

public record VerifyMobileOtpCommand(
    int UserId,
    string Otp,
    string? UserIp,
    string? UserAgent,
    string? Fingerprint) : IRequest<PasswordResponse>;



