using DocumentService.Application.Commands.Agreement;
using DocumentService.Application.Queries.Agreement;
using DocumentService.Application.Queries.Blob;
using DocumentService.Application.Queries.Document;
using FluentAssertions;
using Xunit;

namespace DocumentService.Test.Application;

public class RequestValidatorTests
{
    [Theory]
    [InlineData(1, null, null, 1, 20, true)]
    [InlineData(1, "om", "approved", 1, 100, true)]
    [InlineData(0, null, null, 1, 20, false)]
    [InlineData(1, "NDA", null, 1, 20, false)]
    [InlineData(1, null, "Pending", 1, 20, false)]
    [InlineData(1, null, null, 0, 20, false)]
    [InlineData(1, null, null, 1, 101, false)]
    public void AccessRequests(int propertyId, string? type, string? status, int page, int pageSize, bool expected) =>
        new GetAccessRequestsQueryValidator().Validate(new GetAccessRequestsQuery
        {
            PropertyId = propertyId, AccessType = type, Status = status, Page = page, PageSize = pageSize
        }).IsValid.Should().Be(expected);

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(-1, false)]
    public void Downloads_DateRangeMustNotBeReversed(int daysAfterFrom, bool expected)
    {
        var from = new DateTime(2026, 1, 10);

        new GetDocumentDownloadsQueryValidator()
            .Validate(new GetDocumentDownloadsQuery { FromDate = from, ToDate = from.AddDays(daysAfterFrom) })
            .IsValid.Should().Be(expected);
    }

    [Fact]
    public void Downloads_WithoutFilters_AreValid() =>
        new GetDocumentDownloadsQueryValidator().Validate(new GetDocumentDownloadsQuery()).IsValid.Should().BeTrue();

    [Fact]
    public void MissingIdentifiers_Fail()
    {
        new DownloadExistingCACommandValidator().Validate(new DownloadExistingCACommand()).IsValid.Should().BeFalse();
        new GetAgreementQueryValidator().Validate(new GetAgreementQuery()).IsValid.Should().BeFalse();
        new CheckNdaStatusQueryValidator().Validate(new CheckNdaStatusQuery()).IsValid.Should().BeFalse();
        new GetUserAccessStatusQueryValidator().Validate(new GetUserAccessStatusQuery()).IsValid.Should().BeFalse();
        new GetDocumentVaultStructureQueryValidator().Validate(new GetDocumentVaultStructureQuery()).IsValid.Should().BeFalse();
        new ValidateAgreementBlobsQueryValidator().Validate(new ValidateAgreementBlobsQuery { PageSize = 5000 }).IsValid.Should().BeFalse();
    }
}
