using AuthService.Application.Models.Password;

namespace AuthService.Application.Commands.Password;

public record ResendOneTimePasswordCommand(int UserId);



