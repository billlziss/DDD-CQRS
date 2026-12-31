using AuthService.Application.Models.Password;

namespace AuthService.Application.Commands.Password;

public record ChangePasswordCommand(
    string CurrentPassword,
    string NewPassword,
    string ReenterPassword);



