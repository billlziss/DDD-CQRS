using CompanyEnrichment.API.Commands;
using CompanyEnrichment.API.Queries;
using CompanyEnrichment.Domain.Enums;

namespace CompanyEnrichment.Validation.Tests;

public class RequestValidatorTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(500, true)]
    [InlineData(0, false)]
    [InlineData(501, false)]
    public void Create_ChecksTheNameLength(int length, bool expected) =>
        new CreateCompanyCommandValidator()
            .TestValidate(new CreateCompanyCommand(new string('a', length), null)).IsValid.Should().Be(expected);

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("example.com", true)]
    [InlineData("https://www.example.com/about", true)]
    [InlineData("example", false)]
    [InlineData(" ", false)]
    public void Create_DomainIsOptionalButNeedsADot(string? domain, bool expected) =>
        new CreateCompanyCommandValidator()
            .TestValidate(new CreateCompanyCommand("Example", domain)).IsValid.Should().Be(expected);

    [Theory]
    [InlineData(255, true)]
    [InlineData(256, false)]
    public void Create_LimitsTheDomainLength(int length, bool expected) =>
        new CreateCompanyCommandValidator()
            .TestValidate(new CreateCompanyCommand("Example", ".com".PadLeft(length, 'a'))).IsValid.Should().Be(expected);

    [Theory]
    [InlineData(1, 100, null, true)]
    [InlineData(1, 20, 0, true)]
    [InlineData(1, 20, 100, true)]
    [InlineData(0, 20, null, false)]
    [InlineData(1, 0, null, false)]
    [InlineData(1, 101, null, false)]
    [InlineData(1, 20, -1, false)]
    [InlineData(1, 20, 101, false)]
    public void Search_ChecksPagingAndScore(int page, int pageSize, int? minScore, bool expected) =>
        new SearchCompaniesQueryValidator()
            .TestValidate(new SearchCompaniesQuery(null, null, null, minScore, page, pageSize)).IsValid.Should().Be(expected);

    [Fact]
    public void Search_WithUnknownStatus_Fails() =>
        new SearchCompaniesQueryValidator()
            .TestValidate(new SearchCompaniesQuery(null, null, (EnrichmentStatus)99, null))
            .ShouldHaveValidationErrorFor(x => x.Status);

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(100, true)]
    [InlineData(101, false)]
    public void BulkEnrich_LimitsTheNumberOfCompanies(int count, bool expected) =>
        new BulkEnrichCommandValidator()
            .TestValidate(new BulkEnrichCommand(Enumerable.Range(0, count).Select(_ => Guid.NewGuid()).ToList()))
            .IsValid.Should().Be(expected);

    [Fact]
    public void BulkEnrich_WithoutAList_Fails() =>
        new BulkEnrichCommandValidator().TestValidate(new BulkEnrichCommand(null!))
            .ShouldHaveValidationErrorFor(x => x.CompanyIds);
}
