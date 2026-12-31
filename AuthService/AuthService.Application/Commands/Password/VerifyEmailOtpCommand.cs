using AuthService.Application.Models.Password;

namespace AuthService.Application.Commands.Password;

public record VerifyEmailOtpCommand(
    int UserId,
    string Email,
    string Otp,
    string? UserIp,
    string? UserAgent);



