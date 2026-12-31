using AuthService.Application.Models.Password;

namespace AuthService.Application.Commands.Password;

public record ResendMobileOtpCommand(
    int UserId,
    string MobilePhone,
    string? UserIp,
    string? UserAgent,
    int? SignedInUserId = null);



