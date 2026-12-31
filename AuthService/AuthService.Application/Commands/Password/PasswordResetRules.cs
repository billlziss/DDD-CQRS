using System.Security.Cryptography;
using System.Text;

namespace AuthService.Application.Commands.Password;

internal static class PasswordResetRules
{
    public const int MaxAttempts = 3;
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(30);

    public static string NewOneTimePassword() => RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

    public static string NewResetToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    /// <summary>
    /// Compares in constant time, so that response times reveal nothing about the expected value.
    /// </summary>
    public static bool Matches(string? expected, string? actual) =>
        !string.IsNullOrEmpty(expected)
        && !string.IsNullOrEmpty(actual)
        && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(actual));
}
