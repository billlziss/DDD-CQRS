using CompanyEnrichment.API.Commands;
using CompanyEnrichment.API.Queries;
using CompanyEnrichment.Domain.Enums;
using FluentAssertions;

namespace CompanyEnrichment.API.Tests;

public class RequestValidatorTests
{
    [Theory]
    [InlineData(1, 100, null, true)]
    [InlineData(1, 20, 100, true)]
    [InlineData(0, 20, null, false)]
    [InlineData(1, 0, null, false)]
    [InlineData(1, 101, null, false)]
    [InlineData(1, 20, 101, false)]
    public void Search_ChecksPagingAndScore(int page, int pageSize, int? minScore, bool expected) =>
        new SearchCompaniesQueryValidator()
            .Validate(new SearchCompaniesQuery(null, null, null, minScore, page, pageSize)).IsValid.Should().Be(expected);

    [Fact]
    public void Search_WithUnknownStatus_Fails() =>
        new SearchCompaniesQueryValidator()
            .Validate(new SearchCompaniesQuery(null, null, (EnrichmentStatus)99, null)).IsValid.Should().BeFalse();

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(100, true)]
    [InlineData(101, false)]
    public void BulkEnrich_LimitsTheNumberOfCompanies(int count, bool expected) =>
        new BulkEnrichCommandValidator()
            .Validate(new BulkEnrichCommand(Enumerable.Range(0, count).Select(_ => Guid.NewGuid()).ToList())).IsValid.Should().Be(expected);

    [Fact]
    public void BulkEnrich_WithoutAList_Fails() =>
        new BulkEnrichCommandValidator().Validate(new BulkEnrichCommand(null!)).IsValid.Should().BeFalse();
}
