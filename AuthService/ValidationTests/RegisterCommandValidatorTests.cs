using AuthService.Application.Commands;
using AuthService.Application.Validators;

namespace AuthService.Validation.Tests;

public class RegisterCommandValidatorTests
{
    private readonly RegisterCommandValidator _validator = new();

    [Theory]
    [InlineData("user@example.com", true)]
    [InlineData("not-an-email", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Email_MustBeAnAddress(string? email, bool expected) =>
        _validator.TestValidate(new RegisterCommand { Email = email!, Password = "12345678" }).IsValid.Should().Be(expected);

    [Theory]
    [InlineData("12345678", true)]
    [InlineData("1234567", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Password_NeedsEightCharacters(string? password, bool expected) =>
        _validator.TestValidate(new RegisterCommand { Email = "user@example.com", Password = password! }).IsValid.Should().Be(expected);

    [Theory]
    [InlineData(255, 50, 50, true)]
    [InlineData(256, 50, 50, false)]
    [InlineData(255, 51, 50, false)]
    [InlineData(255, 50, 51, false)]
    public void EmailAndNames_HaveMaximumLengths(int email, int firstName, int lastName, bool expected) =>
        _validator.TestValidate(new RegisterCommand
        {
            Email = "@example.com".PadLeft(email, 'a'), Password = "12345678",
            FirstName = new string('a', firstName), LastName = new string('a', lastName)
        }).IsValid.Should().Be(expected);

    [Fact]
    public void EmptyCommand_ReportsEveryRequiredField()
    {
        var result = _validator.TestValidate(new RegisterCommand());

        result.ShouldHaveValidationErrorFor(x => x.Email).WithErrorMessage("Email is required.");
        result.ShouldHaveValidationErrorFor(x => x.Password).WithErrorMessage("Password is required.");
    }
}
