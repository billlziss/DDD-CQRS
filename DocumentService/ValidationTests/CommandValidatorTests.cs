using DocumentService.Application.Commands.Agreement;
using DocumentService.Application.Commands.Document;
using DocumentService.Application.Commands.PdfExtraction;

namespace DocumentService.Validation.Tests;

public class CommandValidatorTests
{
    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(0, 1, false)]
    [InlineData(1, 0, false)]
    public void RequestDDAccess_NeedsPropertyAndUser(int propertyId, int userId, bool expected) =>
        new RequestDDAccessCommandValidator()
            .TestValidate(new RequestDDAccessCommand { PropertyId = propertyId, UserId = userId })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData(1, 1, 1, true)]
    [InlineData(0, 1, 1, false)]
    [InlineData(1, 0, 1, false)]
    [InlineData(1, 1, 0, false)]
    public void RequestOMAccess_NeedsPropertyDirectoryAndUser(int propertyId, int directoryId, int userId, bool expected) =>
        new RequestOMAccessCommandValidator()
            .TestValidate(new RequestOMAccessCommand { PropertyId = propertyId, DirectoryId = directoryId, UserId = userId })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData(1, 1, 1, true)]
    [InlineData(0, 1, 1, false)]
    [InlineData(1, 0, 1, false)]
    [InlineData(1, 1, 0, false)]
    public void ApproveDDAccess_NeedsUserPropertyAndApprover(int userId, int propertyId, int approvedBy, bool expected) =>
        new ApproveDDAccessCommandValidator()
            .TestValidate(new ApproveDDAccessCommand { UserId = userId, PropertyId = propertyId, ApprovedBy = approvedBy })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(0, 1, false)]
    [InlineData(1, 0, false)]
    public void ApproveOMAccess_NeedsRequestAndApprover(int accessId, int approvedBy, bool expected) =>
        new ApproveOMAccessCommandValidator()
            .TestValidate(new ApproveOMAccessCommand { AccessId = accessId, ApprovedBy = approvedBy })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData("doc-1", true)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void DownloadExistingCA_NeedsADocument(string? docId, bool expected) =>
        new DownloadExistingCACommandValidator()
            .TestValidate(new DownloadExistingCACommand { DocId = docId! }).IsValid.Should().Be(expected);

    [Fact]
    public void SignAgreement_ValidCommand_Passes() =>
        new SignAgreementCommandValidator()
            .TestValidate(new SignAgreementCommand
            {
                PropertyId = 1, UserId = 1, UserName = new string('a', 200), UserEmail = "ada@example.com"
            })
            .ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void SignAgreement_EmptyCommand_ReportsEveryRequiredField()
    {
        var result = new SignAgreementCommandValidator().TestValidate(new SignAgreementCommand());

        result.ShouldHaveValidationErrorFor(x => x.PropertyId);
        result.ShouldHaveValidationErrorFor(x => x.UserId);
        result.ShouldHaveValidationErrorFor(x => x.UserName);
        result.ShouldHaveValidationErrorFor(x => x.UserEmail);
    }

    [Fact]
    public void SignAgreement_LongNameAndBadEmail_Fail()
    {
        var result = new SignAgreementCommandValidator().TestValidate(new SignAgreementCommand
        {
            PropertyId = 1, UserId = 1, UserName = new string('a', 201), UserEmail = "ada"
        });

        result.ShouldHaveValidationErrorFor(x => x.UserName);
        result.ShouldHaveValidationErrorFor(x => x.UserEmail);
    }

    [Theory]
    [InlineData(1, 1, "OM", true)]
    [InlineData(0, 1, "OM", false)]
    [InlineData(1, 0, "OM", false)]
    [InlineData(1, 1, "", false)]
    public void TrackDownload_NeedsPropertyUserAndType(int propertyId, int userId, string documentType, bool expected) =>
        new TrackDocumentDownloadCommandValidator()
            .TestValidate(new TrackDocumentDownloadCommand { PropertyId = propertyId, UserId = userId, DocumentType = documentType })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData("OM", true)]
    [InlineData("DD", true)]
    [InlineData("Public", true)]
    [InlineData("High", true)]
    [InlineData("public", true)]
    [InlineData("Banana", false)]
    [InlineData(null, false)]
    public void TrackDownload_DocumentTypeMustBeKnown(string? documentType, bool expected) =>
        new TrackDocumentDownloadCommandValidator()
            .TestValidate(new TrackDocumentDownloadCommand { PropertyId = 1, UserId = 1, DocumentType = documentType! })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData(255, true)]
    [InlineData(256, false)]
    public void SignAgreement_LimitsTheEmailLength(int length, bool expected) =>
        new SignAgreementCommandValidator()
            .TestValidate(new SignAgreementCommand
            {
                PropertyId = 1, UserId = 1, UserName = "Ada", UserEmail = "@example.com".PadLeft(length, 'a')
            })
            .IsValid.Should().Be(expected);

    [Fact]
    public void ExtractPropertyData_WithAFile_Passes() =>
        new ExtractPropertyDataCommandValidator()
            .TestValidate(new ExtractPropertyDataCommand { PdfStream = new MemoryStream(), FileName = "listing.pdf" })
            .ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void ExtractPropertyData_WithoutAFile_Fails()
    {
        var result = new ExtractPropertyDataCommandValidator().TestValidate(new ExtractPropertyDataCommand());

        result.ShouldHaveValidationErrorFor(x => x.PdfStream).WithErrorMessage("PDF stream is required");
        result.ShouldHaveValidationErrorFor(x => x.FileName);
    }

    [Fact]
    public void ExtractPropertyData_WithANullStream_Fails() =>
        new ExtractPropertyDataCommandValidator()
            .TestValidate(new ExtractPropertyDataCommand { PdfStream = null!, FileName = "listing.pdf" })
            .ShouldHaveValidationErrorFor(x => x.PdfStream);

    [Theory]
    [InlineData(255, true)]
    [InlineData(256, false)]
    public void ExtractPropertyData_LimitsTheFileNameLength(int length, bool expected) =>
        new ExtractPropertyDataCommandValidator()
            .TestValidate(new ExtractPropertyDataCommand { PdfStream = new MemoryStream(), FileName = new string('a', length) })
            .IsValid.Should().Be(expected);
}
