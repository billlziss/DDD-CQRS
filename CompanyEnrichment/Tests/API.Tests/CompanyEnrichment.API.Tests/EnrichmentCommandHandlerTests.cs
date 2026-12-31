using CompanyEnrichment.API.Commands;
using CompanyEnrichment.API.Common;
using CompanyEnrichment.Domain.DomainObjects;
using CompanyEnrichment.Domain.Enums;
using CompanyEnrichment.Domain.Events;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace CompanyEnrichment.API.Tests;

public class EnrichmentCommandHandlerTests
{
    private readonly Mock<ICompanyRepository> _repository = new();
    private readonly Mock<IEnrichmentOrchestrator> _orchestrator = new();

    private EnrichCompanyCommandHandler EnrichHandler =>
        new(_repository.Object, _orchestrator.Object, Mock.Of<ILogger<EnrichCompanyCommandHandler>>());

    private RefreshEnrichmentCommandHandler RefreshHandler => new(_repository.Object, _orchestrator.Object);

    private BulkEnrichCommandHandler BulkHandler => new(new BulkEnrichCommandValidator(), _repository.Object, _orchestrator.Object);

    [Fact]
    public async Task Enrich_WhenProviderReturnsData_SavesAndReportsSuccess()
    {
        var company = Stored(TestCompanies.Pending());
        OrchestratorReturns(c => TestCompanies.Enrich(c, "Fake"));

        var result = await EnrichHandler.HandleAsync(new EnrichCompanyCommand(company.Id.Value), CancellationToken.None);

        result.Value!.Success.Should().BeTrue();
        result.Value.Source.Should().Be("Fake");
        result.Value.EnrichmentScore.Should().Be(40); // name 15 + domain 15 + industry 10
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task Enrich_WhenNoProviderReturnsData_SavesFailedStatus()
    {
        var company = Stored(TestCompanies.Pending());
        OrchestratorReturns(TestCompanies.Fail);

        var result = await EnrichHandler.HandleAsync(new EnrichCompanyCommand(company.Id.Value), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Success.Should().BeFalse();
        result.Value.ErrorMessage.Should().NotBeNullOrEmpty();
        company.Status.Should().Be(EnrichmentStatus.Failed);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task Enrich_WhenCompanyMissing_ReturnsNotFound()
    {
        var result = await EnrichHandler.HandleAsync(new EnrichCompanyCommand(Guid.NewGuid()), CancellationToken.None);

        result.ErrorType.Should().Be(ResultErrorType.NotFound);
        VerifySaved(Times.Never());
    }

    [Fact]
    public async Task Refresh_WhenEnriched_RequestsRefreshThenAppliesNewData()
    {
        var company = Stored(TestCompanies.Enriched());
        OrchestratorReturns(c =>
        {
            c.Status.Should().Be(EnrichmentStatus.RefreshPending);
            return TestCompanies.Enrich(c, "Refreshed");
        });

        var result = await RefreshHandler.HandleAsync(new RefreshEnrichmentCommand(company.Id.Value), CancellationToken.None);

        result.Value!.Success.Should().BeTrue();
        result.Value.Source.Should().Be("Refreshed");
        company.Status.Should().Be(EnrichmentStatus.Enriched);
        company.DomainEvents.Should().ContainSingle(e => e is EnrichmentRefreshRequestedEvent);
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task Refresh_WhenProvidersFail_KeepsTheOldData()
    {
        var company = Stored(TestCompanies.Enriched());
        OrchestratorReturns(TestCompanies.Fail);

        var result = await RefreshHandler.HandleAsync(new RefreshEnrichmentCommand(company.Id.Value), CancellationToken.None);

        result.Value!.Success.Should().BeFalse();
        company.Status.Should().Be(EnrichmentStatus.Failed);
        company.Industry.Should().Be("Technology");
        VerifySaved(Times.Once());
    }

    [Fact]
    public async Task Refresh_WhenNeverEnriched_ReturnsConflict()
    {
        var company = Stored(TestCompanies.Pending());

        var result = await RefreshHandler.HandleAsync(new RefreshEnrichmentCommand(company.Id.Value), CancellationToken.None);

        result.ErrorType.Should().Be(ResultErrorType.Conflict);
        company.Status.Should().Be(EnrichmentStatus.Pending);
        VerifySaved(Times.Never());
    }

    [Fact]
    public async Task Refresh_WhenCompanyMissing_ReturnsNotFound()
    {
        var result = await RefreshHandler.HandleAsync(new RefreshEnrichmentCommand(Guid.NewGuid()), CancellationToken.None);

        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }

    [Fact]
    public async Task Bulk_ReportsEachCompanyInRequestOrder()
    {
        var good = TestCompanies.Pending("Good", "good.com");
        var bad = TestCompanies.Pending("Bad", "bad.com");
        var missing = Guid.NewGuid();
        StoredMany(bad, good);
        OrchestratorReturns(c => c == good ? TestCompanies.Enrich(c, "Fake") : TestCompanies.Fail(c));

        var result = await BulkHandler.HandleAsync(
            new BulkEnrichCommand(new[] { good.Id.Value, missing, bad.Id.Value }), CancellationToken.None);

        result.Value!.TotalRequested.Should().Be(3);
        result.Value.Succeeded.Should().Be(1);
        result.Value.Failed.Should().Be(2);
        result.Value.Results.Select(r => r.CompanyId).Should().Equal(good.Id.Value, missing, bad.Id.Value);
        result.Value.Results[1].ErrorMessage.Should().Contain("not found");
        VerifySaved(Times.Exactly(2));
    }

    [Fact]
    public async Task Bulk_EnrichesDuplicateIdsOnce()
    {
        var company = TestCompanies.Pending();
        StoredMany(company);
        OrchestratorReturns(c => TestCompanies.Enrich(c, "Fake"));

        var result = await BulkHandler.HandleAsync(
            new BulkEnrichCommand(new[] { company.Id.Value, company.Id.Value }), CancellationToken.None);

        result.Value!.TotalRequested.Should().Be(1);
        _orchestrator.Verify(x => x.EnrichAsync(company, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Bulk_TreatsEmptyIdAsNotFound()
    {
        StoredMany();

        var result = await BulkHandler.HandleAsync(new BulkEnrichCommand(new[] { Guid.Empty }), CancellationToken.None);

        result.Value!.Failed.Should().Be(1);
    }

    private Company Stored(Company company)
    {
        _repository.Setup(x => x.GetByIdAsync(company.Id, It.IsAny<CancellationToken>())).ReturnsAsync(company);
        return company;
    }

    private void StoredMany(params Company[] companies) =>
        _repository
            .Setup(x => x.GetByIdsAsync(It.IsAny<IEnumerable<CompanyId>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(companies);

    private void OrchestratorReturns(Func<Company, bool> enrich) =>
        _orchestrator
            .Setup(x => x.EnrichAsync(It.IsAny<Company>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Company c, CancellationToken _) => enrich(c));

    private void VerifySaved(Times times) =>
        _repository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), times);
}
