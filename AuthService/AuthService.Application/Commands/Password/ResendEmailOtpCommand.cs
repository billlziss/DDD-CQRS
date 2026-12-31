using AuthService.Application.Models.Password;

namespace AuthService.Application.Commands.Password;

public record ResendEmailOtpCommand(
    int UserId,
    string Email,
    string? UserIp,
    string? UserAgent);



