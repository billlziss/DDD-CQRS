using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Queries;
using CompanyEnrichment.Domain.DomainObjects;
using CompanyEnrichment.Domain.Enums;
using CompanyEnrichment.Domain.Exceptions;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace CompanyEnrichment.API.Tests;

public class LookupAndSearchQueryHandlerTests
{
    private readonly Mock<ICompanyRepository> _repository = new();

    [Fact]
    public async Task GetById_WhenFound_ReturnsMappedCompany()
    {
        var company = TestCompanies.Enriched();
        _repository.Setup(x => x.GetByIdAsync(company.Id, It.IsAny<CancellationToken>())).ReturnsAsync(company);

        var result = await new GetCompanyByIdQueryHandler(_repository.Object)
            .HandleAsync(new GetCompanyByIdQuery(company.Id.Value), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(company.Id.Value);
        result.Value.Domain.Should().Be("acme.com");
        result.Value.Industry.Should().Be("Technology");
        result.Value.Status.Should().Be("Enriched");
        result.Value.Address.Should().BeNull();
    }

    [Fact]
    public async Task GetById_WhenMissing_ReturnsNotFound()
    {
        var result = await new GetCompanyByIdQueryHandler(_repository.Object)
            .HandleAsync(new GetCompanyByIdQuery(Guid.NewGuid()), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }

    [Fact]
    public async Task GetByDomain_NormalizesDomainBeforeLookup()
    {
        var company = TestCompanies.Pending();
        _repository.Setup(x => x.GetByDomainAsync(CompanyDomain.From("acme.com"), It.IsAny<CancellationToken>()))
            .ReturnsAsync(company);

        var result = await new GetCompanyByDomainQueryHandler(_repository.Object)
            .HandleAsync(new GetCompanyByDomainQuery("https://www.ACME.com/about"), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(company.Id.Value);
    }

    [Fact]
    public async Task GetByDomain_WhenMissing_ReturnsNotFound()
    {
        var result = await new GetCompanyByDomainQueryHandler(_repository.Object)
            .HandleAsync(new GetCompanyByDomainQuery("missing.com"), CancellationToken.None);

        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }

    [Fact]
    public async Task GetByDomain_WithInvalidDomain_Throws()
    {
        var act = () => new GetCompanyByDomainQueryHandler(_repository.Object)
            .HandleAsync(new GetCompanyByDomainQuery("not-a-domain"), CancellationToken.None);

        await act.Should().ThrowAsync<DomainValidationException>();
    }

    [Fact]
    public async Task Search_PassesEveryFilterToTheReadRepository()
    {
        var expected = new PagedResult<CompanySummary>(
            new[] { new CompanySummary(Guid.NewGuid(), "Acme", "acme.com", "Technology", 60, "Enriched") }, 11, 2, 10);
        var readRepository = new Mock<ICompanyReadRepository>();
        readRepository
            .Setup(x => x.SearchAsync("acme", "Technology", EnrichmentStatus.Enriched, 50, 2, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var result = await new SearchCompaniesQueryHandler(new SearchCompaniesQueryValidator(), readRepository.Object).HandleAsync(
            new SearchCompaniesQuery("acme", "Technology", EnrichmentStatus.Enriched, 50, 2, 10), CancellationToken.None);

        result.Should().BeSameAs(expected);
    }
}
