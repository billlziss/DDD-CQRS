using System.Security.Cryptography;
using AuthService.Domain.Entities;

namespace AuthService.Application.Commands.Password;

internal static class MobileOtpRules
{
    private const int MaxAttempts = 3;
    private static readonly TimeSpan LockDuration = TimeSpan.FromHours(1);

    public static string NewCode() => RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

    public static bool IsLocked(UserOtpCheck record, DateTime now) =>
        record.VerificationAttempts >= MaxAttempts
        && now < (record.UpdatedDate ?? record.OtpLastSent ?? now).Add(LockDuration);
}
