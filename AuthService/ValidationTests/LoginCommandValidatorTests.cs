using AuthService.Application.Commands;
using AuthService.Application.Validators;

namespace AuthService.Validation.Tests;

public class LoginCommandValidatorTests
{
    private readonly LoginCommandValidator _validator = new();

    [Fact]
    public void ValidCommand_Passes() =>
        _validator.TestValidate(Command()).ShouldNotHaveAnyValidationErrors();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("@example.com")]
    [InlineData("user@")]
    public void Email_MustBeAnAddress(string? email)
    {
        var command = Command();
        command.Email = email!;

        _validator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData(256, true)]
    [InlineData(257, false)]
    public void Email_HasMaximumLength(int length, bool expected)
    {
        var command = Command();
        command.Email = "@example.com".PadLeft(length, 'a');

        _validator.TestValidate(command).IsValid.Should().Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Password_IsRequired(string? password)
    {
        var command = Command();
        command.Password = password!;

        _validator.TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.Password).WithErrorMessage("Password is required");
    }

    [Fact]
    public void SocialLogin_IsRejected()
    {
        var command = Command();
        command.IsSocialLogin = true;

        _validator.TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.IsSocialLogin).WithErrorMessage("Social sign-in is not supported");
    }

    [Theory]
    [InlineData("parent", true)]
    [InlineData("child", true)]
    [InlineData("dashboard", true)]
    [InlineData(" Parent ", true)]
    [InlineData("admin", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void ApiContext_MustBeKnown(string? apiContext, bool expected)
    {
        var command = Command();
        command.ApiContext = apiContext!;

        _validator.TestValidate(command).IsValid.Should().Be(expected);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    public void ConfigurationId_IsOptionalButPositive(int? configurationId, bool expected)
    {
        var command = Command();
        command.ConfigurationId = configurationId;

        _validator.TestValidate(command).IsValid.Should().Be(expected);
    }

    private static LoginCommand Command() => new() { Email = "user@example.com", Password = "secret" };
}
