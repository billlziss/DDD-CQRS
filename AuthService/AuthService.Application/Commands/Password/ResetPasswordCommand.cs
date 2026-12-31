using AuthService.Application.Models.Password;

namespace AuthService.Application.Commands.Password;

public record ResetPasswordCommand(
    int UserId,
    string Password,
    string ReenterPassword,
    string? ResetToken,
    string? UserIp,
    string? UserAgent);



