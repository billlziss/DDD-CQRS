using System.Text.Json;
using AuthService.Application.Commands;
using AuthService.Application.Commands.Password;
using AuthService.Application.Commands.Password.Handlers;
using AuthService.Application.Models;
using AuthService.Application.Models.Password;
using AuthService.Application.Services;
using AuthService.Application.Validators;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace AuthService.Test.Application.Commands;

public class SignInBypassTests
{
    private const int UserId = 7;
    private const string Email = "person@example.com";
    private const string Mobile = "+1 555-010-0001";

    private readonly User _user = User.Create(Email);
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IUserVerificationRepository> _verifications = new();
    private readonly Mock<IUserContactMappingRepository> _mappings = new();
    private readonly Mock<IOtpRepository> _otps = new();
    private readonly Mock<IUserAddressDetailsRepository> _addresses = new();
    private readonly Mock<INotificationSender> _sender = new();
    private readonly Mock<ITokenService> _tokens = new();
    private UserOtpCheck? _otp;
    private UserAddressDetails? _address = new() { UserId = UserId, MobilePhone = Mobile };

    public SignInBypassTests()
    {
        _user.Id = UserId;
        _user.PasswordHash = "secret-hash";
        _users.Setup(r => r.GetByIdWithContactMappingAsync(It.IsAny<UserId>(), It.IsAny<CancellationToken>())).ReturnsAsync(_user);
        _users.Setup(r => r.GetRolesAsync(_user, It.IsAny<CancellationToken>())).ReturnsAsync(new List<string> { "User" });
        _verifications.Setup(r => r.GetOrCreateAsync(UserId, It.IsAny<int?>(), It.IsAny<CancellationToken>())).ReturnsAsync(new UserVerification());
        _addresses.Setup(r => r.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(() => _address);
        _otps.Setup(r => r.GetUserMobileOtpAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(() => _otp);
        _otps.Setup(r => r.UpsertUserMobileOtpAsync(It.IsAny<UserOtpCheck>(), It.IsAny<CancellationToken>()))
            .Callback<UserOtpCheck, CancellationToken>((otp, _) => _otp = otp);
        _tokens.Setup(t => t.GenerateTokensAsync(
                It.IsAny<User>(), It.IsAny<IList<string>>(), It.IsAny<string?>(), It.IsAny<ApiContext>(), It.IsAny<AuthToken?>()))
            .ReturnsAsync(new TokenCreatedResult());
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("password", true)]
    [InlineData("", false)]
    public void Login_WithSocialFlagOrNoPassword_IsInvalid(string password, bool isSocialLogin)
    {
        var command = new LoginCommand { Email = Email, Password = password, ApiContext = "parent", IsSocialLogin = isSocialLogin };

        new LoginCommandValidator().Validate(command).IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData(null)]
    [InlineData(99)]
    public async Task MobileCode_ToAnotherNumber_IsRefusedUnlessSignedInAsThatUser(int? signedInUserId)
    {
        var result = await SendAsync("+1 555-010-9999", signedInUserId);

        result.HttpStatusCode.Should().Be(403);
        _otp.Should().BeNull();
        _address!.MobilePhone.Should().Be(Mobile);
        _sender.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task MobileCode_WithNoNumberOnFile_NeedsSignIn()
    {
        _address = null;

        (await SendAsync(Mobile, null)).HttpStatusCode.Should().Be(403);
        (await SendAsync(Mobile, UserId)).Status.Should().Be("success");
    }

    [Fact]
    public async Task MobileCode_ToNumberOnFile_SignsInOnceWithoutPasswordHash()
    {
        (await SendAsync("+15550100001", null)).Status.Should().Be("success");
        var code = _otp!.Otp;

        var result = await VerifyAsync(code);

        result.Status.Should().Be("success");
        JsonSerializer.Serialize(result.Data).Should().Contain(Email).And.NotContain("secret-hash");
        (await VerifyAsync(code)).Status.Should().Be("failed");
    }

    [Fact]
    public async Task ThreeWrongMobileCodes_LockTheRightOneAndNewCodes()
    {
        await SendAsync(Mobile, null);
        for (var i = 0; i < 3; i++)
            await VerifyAsync("wrong");

        (await VerifyAsync(_otp!.Otp)).Status.Should().Be("failed");
        (await SendAsync(Mobile, null)).Status.Should().Be("failed");
    }

    [Fact]
    public async Task EmailCode_ForAnotherAddress_IsRefused()
    {
        var handler = new VerifyEmailOtpCommandHandler(
            _users.Object, _verifications.Object, _mappings.Object, _otps.Object, NullLogger<VerifyEmailOtpCommandHandler>.Instance);

        var result = await handler.HandleAsync(new VerifyEmailOtpCommand(UserId, "other@example.com", "123456", null, null), CancellationToken.None);

        result.HttpStatusCode.Should().Be(422);
        _otps.VerifyNoOtherCalls();
    }

    private Task<PasswordResponse> SendAsync(string mobile, int? signedInUserId) =>
        new ResendMobileOtpCommandHandler(
                _users.Object, _otps.Object, _addresses.Object, Mock.Of<ITenantResolutionService>(), _sender.Object,
                NullLogger<ResendMobileOtpCommandHandler>.Instance)
            .HandleAsync(new ResendMobileOtpCommand(UserId, mobile, null, null, signedInUserId), CancellationToken.None);

    private Task<PasswordResponse> VerifyAsync(string code) =>
        new VerifyMobileOtpCommandHandler(
                _users.Object, _verifications.Object, _mappings.Object, _otps.Object, _tokens.Object,
                NullLogger<VerifyMobileOtpCommandHandler>.Instance)
            .HandleAsync(new VerifyMobileOtpCommand(UserId, code, null, null, null), CancellationToken.None);
}
