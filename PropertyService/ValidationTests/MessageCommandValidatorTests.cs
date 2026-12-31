using PropertyService.Application.Commands.Property;

namespace PropertyService.Validation.Tests;

public class MessageCommandValidatorTests
{
    private readonly ContactPropertyCommandValidator _contactValidator = new();
    private readonly RequestInquireCommandValidator _inquireValidator = new();
    private readonly SharePropertyCommandValidator _shareValidator = new();

    [Theory]
    [InlineData(500, true)]
    [InlineData(501, false)]
    public void Contact_LimitsTheSubjectLength(int length, bool expected) =>
        _contactValidator
            .TestValidate(new ContactPropertyCommand { PropertyId = 1, Subject = new string('a', length), Message = "Hello" })
            .IsValid.Should().Be(expected);

    [Fact]
    public void Contact_EmptyCommand_ReportsEveryRequiredField()
    {
        var result = _contactValidator.TestValidate(new ContactPropertyCommand());

        result.ShouldHaveValidationErrorFor(x => x.PropertyId);
        result.ShouldHaveValidationErrorFor(x => x.Subject);
        result.ShouldHaveValidationErrorFor(x => x.Message);
    }

    [Fact]
    public void Inquire_FieldsAtTheirMaximumLength_Pass() =>
        _inquireValidator.TestValidate(InquiryWithLengths(extra: 0)).ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void Inquire_FieldsOverTheirMaximumLength_Fail()
    {
        var result = _inquireValidator.TestValidate(InquiryWithLengths(extra: 1));

        result.ShouldHaveValidationErrorFor(x => x.FirstName);
        result.ShouldHaveValidationErrorFor(x => x.LastName);
        result.ShouldHaveValidationErrorFor(x => x.Email);
        result.ShouldHaveValidationErrorFor(x => x.WorkPhone);
        result.ShouldHaveValidationErrorFor(x => x.Message);
    }

    [Fact]
    public void Inquire_EmptyCommand_ReportsEveryRequiredField()
    {
        var result = _inquireValidator.TestValidate(new RequestInquireCommand());

        result.ShouldHaveValidationErrorFor(x => x.PropertyId).WithErrorMessage("Property ID is required");
        result.ShouldHaveValidationErrorFor(x => x.FirstName);
        result.ShouldHaveValidationErrorFor(x => x.LastName);
        result.ShouldHaveValidationErrorFor(x => x.Email);
        result.ShouldHaveValidationErrorFor(x => x.WorkPhone);
        result.ShouldHaveValidationErrorFor(x => x.Message);
    }

    [Fact]
    public void Inquire_InvalidEmail_Fails()
    {
        var command = InquiryWithLengths(extra: 0);
        command.Email = "not-an-email";

        _inquireValidator.TestValidate(command).ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("a@example.com")]
    [InlineData("a@example.com, b@example.com")]
    [InlineData("a@example.com\nb@example.com")]
    public void Share_AcceptsOneOrMoreRecipients(string recipients)
    {
        var command = Share();
        command.ShareEmails = recipients;

        _shareValidator.TestValidate(command).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("a@example.com, not-an-email")]
    [InlineData("a@example.com;b@example.com")]
    public void Share_RejectsRecipientsThatAreNotAddresses(string recipients)
    {
        var command = Share();
        command.ShareEmails = recipients;

        _shareValidator.TestValidate(command).Errors.Should()
            .ContainSingle(e => e.PropertyName.StartsWith("ShareEmails") && e.ErrorMessage.EndsWith("is not a valid email address"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" , \n")]
    public void Share_WithoutRecipients_Fails(string? recipients)
    {
        var command = Share();
        command.ShareEmails = recipients!;

        _shareValidator.TestValidate(command)
            .ShouldHaveValidationErrorFor(x => x.ShareEmails).WithErrorMessage("At least one email is required");
    }

    [Fact]
    public void Share_SplitsAndDeduplicatesRecipients() =>
        new SharePropertyCommand { ShareEmails = "a@example.com, b@example.com\r\nc@example.com/a@example.com" }
            .Recipients.Should().Equal("a@example.com", "b@example.com", "c@example.com");

    [Fact]
    public void Share_EmptyCommand_ReportsEveryRequiredField()
    {
        var result = _shareValidator.TestValidate(new SharePropertyCommand());

        result.ShouldHaveValidationErrorFor(x => x.PropertyId);
        result.ShouldHaveValidationErrorFor(x => x.ShareEmails).WithErrorMessage("At least one email is required");
        result.ShouldHaveValidationErrorFor(x => x.YourEmail);
        result.ShouldHaveValidationErrorFor(x => x.YourName);
        result.ShouldHaveValidationErrorFor(x => x.Subject);
        result.ShouldHaveValidationErrorFor(x => x.Message);
    }

    [Theory]
    [InlineData(200, 500, "ada@example.com", true)]
    [InlineData(201, 500, "ada@example.com", false)]
    [InlineData(200, 501, "ada@example.com", false)]
    [InlineData(200, 500, "ada", false)]
    public void Share_ChecksTheSender(int nameLength, int subjectLength, string email, bool expected)
    {
        var command = Share();
        command.YourName = new string('a', nameLength);
        command.Subject = new string('a', subjectLength);
        command.YourEmail = email;

        _shareValidator.TestValidate(command).IsValid.Should().Be(expected);
    }

    private static SharePropertyCommand Share() => new()
    {
        PropertyId = 1, ShareEmails = "a@example.com", YourEmail = "ada@example.com",
        YourName = "Ada", Subject = "A listing", Message = "Have a look"
    };

    private static RequestInquireCommand InquiryWithLengths(int extra) => new()
    {
        PropertyId = 1,
        FirstName = new string('a', 100 + extra),
        LastName = new string('a', 100 + extra),
        Email = "@example.com".PadLeft(255 + extra, 'a'),
        WorkPhone = new string('1', 50 + extra),
        Message = new string('a', 2000 + extra)
    };
}
