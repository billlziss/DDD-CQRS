using AuthService.Application.Models.Password;

namespace AuthService.Application.Commands.Password;

public record VerifyOneTimePasswordCommand(int UserId, string OneTimePassword);



