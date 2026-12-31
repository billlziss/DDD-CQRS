using System.Text.Json;
using AuthService.Application.Commands.Password;
using AuthService.Application.Commands.Password.Handlers;
using AuthService.Application.Models;
using AuthService.Application.Models.Password;
using AuthService.Application.Services;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace AuthService.Test.Application.Commands;

public class PasswordResetTests
{
    private const int UserId = 7;
    private const string Email = "person@example.com";

    private readonly User _user = User.Create(Email);
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordResetRepository> _resets = new();
    private readonly Mock<IPasswordService> _passwords = new();
    private readonly Mock<ITokenService> _tokens = new();
    private PasswordReset? _reset;

    public PasswordResetTests()
    {
        _user.Id = UserId;
        _users.Setup(r => r.GetByIdAsync(It.IsAny<UserId>(), It.IsAny<CancellationToken>())).ReturnsAsync(_user);
        _users.Setup(r => r.GetByIdWithContactMappingAsync(It.IsAny<UserId>(), It.IsAny<CancellationToken>())).ReturnsAsync(_user);
        _users.Setup(r => r.GetByEmailWithContactMappingAsync(Email, It.IsAny<CancellationToken>())).ReturnsAsync(_user);
        _users.Setup(r => r.GetRolesAsync(_user, It.IsAny<CancellationToken>())).ReturnsAsync(new List<string> { "User" });
        _resets.Setup(r => r.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(() => _reset);
        _resets.Setup(r => r.UpsertAsync(It.IsAny<PasswordReset>(), It.IsAny<CancellationToken>()))
            .Callback<PasswordReset, CancellationToken>((reset, _) => _reset = reset);
        _passwords.Setup(p => p.HashPassword(_user, It.IsAny<string>())).Returns("new-hash");
        _tokens.Setup(t => t.GenerateTokensAsync(
                It.IsAny<User>(), It.IsAny<IList<string>>(), It.IsAny<string?>(), It.IsAny<ApiContext>(), It.IsAny<AuthToken?>()))
            .ReturnsAsync(new TokenCreatedResult());
    }

    [Fact]
    public async Task Reset_WithoutVerifyingTheOneTimePassword_IsRefused()
    {
        await ForgotAsync();

        var result = await ResetAsync("guess");

        result.HttpStatusCode.Should().Be(401);
        _users.Verify(r => r.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Reset_WithTokenFromVerify_ChangesPasswordOnce()
    {
        await ForgotAsync();
        var token = TokenOf(await VerifyAsync(_reset!.OneTimePassword));

        (await ResetAsync(token)).Status.Should().Be("success");
        (await ResetAsync(token)).HttpStatusCode.Should().Be(401);

        _user.PasswordHash.Should().Be("new-hash");
    }

    [Fact]
    public async Task NewOneTimePassword_CancelsEarlierToken()
    {
        await ForgotAsync();
        var token = TokenOf(await VerifyAsync(_reset!.OneTimePassword));
        await ForgotAsync();

        (await ResetAsync(token)).HttpStatusCode.Should().Be(401);
    }

    [Fact]
    public async Task ThreeWrongGuesses_LockEvenTheRightOneAndNewRequests()
    {
        await ForgotAsync();
        for (var i = 0; i < 3; i++)
            await VerifyAsync("wrong");

        (await VerifyAsync(_reset!.OneTimePassword)).Status.Should().Be("failed");
        (await ForgotAsync()).Status.Should().Be("failed");
        (await ResendAsync()).Status.Should().Be("failed");
    }

    [Fact]
    public async Task AskingForNewOneTimePasswords_DoesNotResetTheGuessCount()
    {
        await ForgotAsync();
        await VerifyAsync("wrong");
        await ForgotAsync();
        await VerifyAsync("wrong");
        await ResendAsync();
        await VerifyAsync("wrong");

        (await VerifyAsync(_reset!.OneTimePassword)).Status.Should().Be("failed");
    }

    [Fact]
    public async Task Resend_DoesNotReturnTheEmailAddress()
    {
        var first = await ResendAsync();
        var second = await ResendAsync();

        first.Status.Should().Be("success");
        second.Status.Should().Be("success");
        JsonSerializer.Serialize(new[] { first, second }).Should().NotContain(Email);
    }

    [Fact]
    public async Task Lock_EndsAfter30Minutes()
    {
        await ForgotAsync();
        for (var i = 0; i < 3; i++)
            await VerifyAsync("wrong");
        _reset!.OneTimePasswordExpiryDate = DateTime.UtcNow.AddMinutes(-31);

        (await ForgotAsync()).Status.Should().Be("success");
        (await VerifyAsync(_reset.OneTimePassword)).Status.Should().Be("success");
    }

    [Fact]
    public async Task ChangePassword_DoesNotReturnThePasswordHash()
    {
        var context = new DefaultHttpContext();
        context.User = new(new System.Security.Claims.ClaimsIdentity(new[]
        {
            new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, UserId.ToString())
        }));
        _passwords.Setup(p => p.VerifyPasswordAsync(_user, "old", It.IsAny<CancellationToken>()))
            .ReturnsAsync(PasswordVerificationResult.Success());

        var result = await new ChangePasswordCommandHandler(
                _users.Object, _passwords.Object, new HttpContextAccessor { HttpContext = context },
                NullLogger<ChangePasswordCommandHandler>.Instance)
            .HandleAsync(new ChangePasswordCommand("old", "new", "new"), CancellationToken.None);

        result.Status.Should().Be("success");
        JsonSerializer.Serialize(result.Data).Should().NotContain("new-hash");
    }

    private Task<PasswordResponse> ForgotAsync() =>
        new ForgotPasswordCommandHandler(
                _users.Object, _resets.Object, Mock.Of<ITenantResolutionService>(), new HttpContextAccessor(),
                Mock.Of<INotificationSender>(), NullLogger<ForgotPasswordCommandHandler>.Instance)
            .HandleAsync(new ForgotPasswordCommand(Email), CancellationToken.None);

    private Task<PasswordResponse> ResendAsync() =>
        new ResendOneTimePasswordCommandHandler(
                _users.Object, _resets.Object, Mock.Of<ITenantResolutionService>(), new HttpContextAccessor(),
                Mock.Of<INotificationSender>(), NullLogger<ResendOneTimePasswordCommandHandler>.Instance)
            .HandleAsync(new ResendOneTimePasswordCommand(UserId), CancellationToken.None);

    private Task<PasswordResponse> VerifyAsync(string oneTimePassword) =>
        new VerifyOneTimePasswordCommandHandler(
                _users.Object, _resets.Object, NullLogger<VerifyOneTimePasswordCommandHandler>.Instance)
            .HandleAsync(new VerifyOneTimePasswordCommand(UserId, oneTimePassword), CancellationToken.None);

    private Task<PasswordResponse> ResetAsync(string? token) =>
        new ResetPasswordCommandHandler(
                _users.Object, Mock.Of<IUserVerificationRepository>(), Mock.Of<IUserContactMappingRepository>(),
                _resets.Object, _passwords.Object, _tokens.Object, NullLogger<ResetPasswordCommandHandler>.Instance)
            .HandleAsync(new ResetPasswordCommand(UserId, "new", "new", token, null, null), CancellationToken.None);

    private static string TokenOf(PasswordResponse response) =>
        JsonSerializer.SerializeToElement(response.Data).GetProperty("reset_token").GetString()!;
}
