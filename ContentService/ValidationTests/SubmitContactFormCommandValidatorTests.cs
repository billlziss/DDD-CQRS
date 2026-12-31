using ContentService.Application.Commands.ContactForm;

namespace ContentService.Validation.Tests;

public class SubmitContactFormCommandValidatorTests
{
    private readonly SubmitContactFormCommandValidator _validator = new();

    [Fact]
    public void RequiredFieldsOnly_Passes() =>
        _validator.TestValidate(Command()).ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void EmptyCommand_ReportsEveryRequiredField()
    {
        var result = _validator.TestValidate(new SubmitContactFormCommand());

        result.ShouldHaveValidationErrorFor(x => x.FirstName).WithErrorMessage("First name is required");
        result.ShouldHaveValidationErrorFor(x => x.LastName).WithErrorMessage("Last name is required");
        result.ShouldHaveValidationErrorFor(x => x.Email).WithErrorMessage("Email is required");
    }

    [Fact]
    public void InvalidEmail_Fails()
    {
        var command = Command();
        command.Email = "not-an-email";

        _validator.TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.Email).WithErrorMessage("Invalid email address");
    }

    [Fact]
    public void FieldsAtTheirMaximumLength_Pass() =>
        _validator.TestValidate(CommandWithLengths(extra: 0)).ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void FieldsOverTheirMaximumLength_Fail()
    {
        var result = _validator.TestValidate(CommandWithLengths(extra: 1));

        result.ShouldHaveValidationErrorFor(x => x.FirstName);
        result.ShouldHaveValidationErrorFor(x => x.LastName);
        result.ShouldHaveValidationErrorFor(x => x.Email);
        result.ShouldHaveValidationErrorFor(x => x.Phone);
        result.ShouldHaveValidationErrorFor(x => x.Subject);
    }

    private static SubmitContactFormCommand Command() =>
        new() { FirstName = "Ada", LastName = "Lovelace", Email = "ada@example.com" };

    private static SubmitContactFormCommand CommandWithLengths(int extra) => new()
    {
        FirstName = new string('a', 50 + extra),
        LastName = new string('a', 50 + extra),
        Email = "@example.com".PadLeft(100 + extra, 'a'),
        Phone = new string('1', 20 + extra),
        Subject = new string('a', 200 + extra)
    };
}
