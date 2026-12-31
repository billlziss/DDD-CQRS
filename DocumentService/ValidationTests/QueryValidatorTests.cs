using DocumentService.Application.Queries.Agreement;
using DocumentService.Application.Queries.Blob;
using DocumentService.Application.Queries.Document;

namespace DocumentService.Validation.Tests;

public class QueryValidatorTests
{
    [Theory]
    [InlineData(1, null, null, 1, 20, true)]
    [InlineData(1, "om", "approved", 1, 100, true)]
    [InlineData(1, "DD", "Rejected", 1, 1, true)]
    [InlineData(0, null, null, 1, 20, false)]
    [InlineData(1, "NDA", null, 1, 20, false)]
    [InlineData(1, null, "Pending", 1, 20, false)]
    [InlineData(1, null, null, 0, 20, false)]
    [InlineData(1, null, null, 1, 0, false)]
    [InlineData(1, null, null, 1, 101, false)]
    public void AccessRequests(int propertyId, string? type, string? status, int page, int pageSize, bool expected) =>
        new GetAccessRequestsQueryValidator().TestValidate(new GetAccessRequestsQuery
        {
            PropertyId = propertyId, AccessType = type, Status = status, Page = page, PageSize = pageSize
        }).IsValid.Should().Be(expected);

    [Theory]
    [InlineData(null, null, 1, 20, true)]
    [InlineData(1, 1, 1, 100, true)]
    [InlineData(0, null, 1, 20, false)]
    [InlineData(null, 0, 1, 20, false)]
    [InlineData(null, null, 0, 20, false)]
    [InlineData(null, null, 1, 0, false)]
    [InlineData(null, null, 1, 101, false)]
    public void Downloads(int? propertyId, int? userId, int page, int pageSize, bool expected) =>
        new GetDocumentDownloadsQueryValidator().TestValidate(new GetDocumentDownloadsQuery
        {
            PropertyId = propertyId, UserId = userId, Page = page, PageSize = pageSize
        }).IsValid.Should().Be(expected);

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(-1, false)]
    public void Downloads_DateRangeMustNotBeReversed(int daysAfterFrom, bool expected)
    {
        var from = new DateTime(2026, 1, 10);

        new GetDocumentDownloadsQueryValidator()
            .TestValidate(new GetDocumentDownloadsQuery { FromDate = from, ToDate = from.AddDays(daysAfterFrom) })
            .IsValid.Should().Be(expected);
    }

    [Fact]
    public void Downloads_WithOneEndOfTheDateRange_Passes()
    {
        var date = new DateTime(2026, 1, 10);

        new GetDocumentDownloadsQueryValidator()
            .TestValidate(new GetDocumentDownloadsQuery { FromDate = date }).ShouldNotHaveAnyValidationErrors();
        new GetDocumentDownloadsQueryValidator()
            .TestValidate(new GetDocumentDownloadsQuery { ToDate = date }).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    public void PropertyId_MustBePositive(int propertyId, bool expected)
    {
        new GetAgreementQueryValidator()
            .TestValidate(new GetAgreementQuery { PropertyId = propertyId }).IsValid.Should().Be(expected);
        new CheckNdaStatusQueryValidator()
            .TestValidate(new CheckNdaStatusQuery { PropertyId = propertyId }).IsValid.Should().Be(expected);
        new GetDocumentVaultStructureQueryValidator()
            .TestValidate(new GetDocumentVaultStructureQuery { PropertyId = propertyId }).IsValid.Should().Be(expected);
        new GetUserAccessStatusQueryValidator()
            .TestValidate(new GetUserAccessStatusQuery { PropertyId = propertyId }).IsValid.Should().Be(expected);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData(1, true)]
    [InlineData(0, false)]
    public void UserAccessStatus_DirectoryIsOptionalButPositive(int? directoryId, bool expected) =>
        new GetUserAccessStatusQueryValidator()
            .TestValidate(new GetUserAccessStatusQuery { PropertyId = 1, DirectoryId = directoryId })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData(1, 1000, true)]
    [InlineData(0, 100, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 1001, false)]
    public void AgreementBlobs_PagingMustBeInRange(int page, int pageSize, bool expected) =>
        new ValidateAgreementBlobsQueryValidator()
            .TestValidate(new ValidateAgreementBlobsQuery { Page = page, PageSize = pageSize }).IsValid.Should().Be(expected);
}
