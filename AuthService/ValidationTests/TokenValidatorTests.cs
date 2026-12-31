using AuthService.Application.Commands;
using AuthService.Application.Queries;
using AuthService.Application.Validators;

namespace AuthService.Validation.Tests;

public class TokenValidatorTests
{
    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("child", true)]
    [InlineData("admin", false)]
    public void Logout_ApiContextIsOptionalButMustBeKnown(string? apiContext, bool expected) =>
        new LogoutCommandValidator().TestValidate(new LogoutCommand { ApiContext = apiContext }).IsValid.Should().Be(expected);

    [Fact]
    public void Refresh_WithBothTokens_Passes() =>
        new RefreshTokenCommandValidator()
            .TestValidate(new RefreshTokenCommand { RefreshToken = "refresh", AccessToken = "access" })
            .ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void Refresh_WithoutTokens_ReportsBoth()
    {
        var result = new RefreshTokenCommandValidator().TestValidate(new RefreshTokenCommand());

        result.ShouldHaveValidationErrorFor(x => x.RefreshToken).WithErrorMessage("RefreshToken is required");
        result.ShouldHaveValidationErrorFor(x => x.AccessToken).WithErrorMessage("AccessToken is required");
    }

    [Theory]
    [InlineData("access", true)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void ValidateToken_RequiresTheToken(string? token, bool expected) =>
        new ValidateTokenQueryValidator().TestValidate(new ValidateTokenQuery { AccessToken = token! }).IsValid.Should().Be(expected);

    [Fact]
    public void GetCurrentUser_HasNothingToValidate() =>
        new GetCurrentUserQueryValidator().TestValidate(new GetCurrentUserQuery()).ShouldNotHaveAnyValidationErrors();
}
