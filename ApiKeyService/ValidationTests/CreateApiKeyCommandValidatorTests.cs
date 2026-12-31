using ApiKeyService.Application.Commands;
using ApiKeyService.Application.Models.ApiKey;

namespace ApiKeyService.Validation.Tests;

public class CreateApiKeyCommandValidatorTests
{
    private readonly CreateApiKeyCommandValidator _validator = new();

    [Fact]
    public void ValidCommand_Passes() =>
        _validator.TestValidate(Command()).ShouldNotHaveAnyValidationErrors();

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void UserId_MustBePositive(int userId) =>
        _validator.TestValidate(Command() with { UserId = userId })
            .ShouldHaveValidationErrorFor(x => x.UserId)
            .WithErrorMessage("User ID must be greater than zero");

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void CreatedBy_IsRequired(string? createdBy) =>
        _validator.TestValidate(Command() with { CreatedBy = createdBy! })
            .ShouldHaveValidationErrorFor(x => x.CreatedBy)
            .WithErrorMessage("CreatedBy is required");

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Label_IsRequired(string? label) =>
        _validator.TestValidate(Command(label: label))
            .ShouldHaveValidationErrorFor(x => x.Request.Label);

    [Theory]
    [InlineData(100, true)]
    [InlineData(101, false)]
    public void Label_HasMaximumLength(int length, bool expected) =>
        _validator.TestValidate(Command(label: new string('a', length))).IsValid.Should().Be(expected);

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(50, true)]
    [InlineData(51, false)]
    public void Scopes_MustBeBetweenOneAndFifty(int count, bool expected) =>
        _validator.TestValidate(Command(scopes: Enumerable.Range(1, count).Select(i => $"read:resource{i}").ToList()))
            .IsValid.Should().Be(expected);

    [Fact]
    public void Scopes_MissingList_Fails() =>
        _validator.TestValidate(new CreateApiKeyCommand(1, "admin", new ApiKeyCreateRequestModel("Label", null!)))
            .ShouldHaveValidationErrorFor(x => x.Request.Scopes)
            .WithErrorMessage("At least one scope is required");

    [Fact]
    public void ExpiresAt_InThePast_Fails() =>
        _validator.TestValidate(Command(expiresAt: DateTime.UtcNow.AddMinutes(-1)))
            .ShouldHaveValidationErrorFor(x => x.Request.ExpiresAt)
            .WithErrorMessage("ExpiresAt must be in the future");

    [Fact]
    public void ExpiresAt_WithinOneHundredYears_Passes()
    {
        _validator.TestValidate(Command(expiresAt: DateTime.UtcNow.AddMinutes(5))).ShouldNotHaveAnyValidationErrors();
        _validator.TestValidate(Command(expiresAt: DateTime.UtcNow.AddYears(100).AddDays(-1))).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ExpiresAt_BeyondOneHundredYears_FailsWithTheLatestDateAllowed() =>
        _validator.TestValidate(Command(expiresAt: DateTime.UtcNow.AddYears(100).AddDays(1)))
            .ShouldHaveValidationErrorFor(x => x.Request.ExpiresAt)
            .Should().ContainSingle(e => e.ErrorMessage.StartsWith("ExpiresAt cannot be more than 100 years in the future"));

    private static CreateApiKeyCommand Command(
        string? label = "Reporting key", List<string>? scopes = null, DateTime? expiresAt = null) =>
        new(1, "admin", new ApiKeyCreateRequestModel(label!, scopes ?? ["read:properties"], expiresAt));
}
