using CompanyEnrichment.DataAccess.Repositories;
using CompanyEnrichment.Domain.DomainObjects;
using CompanyEnrichment.Domain.Enums;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using FluentAssertions;

namespace CompanyEnrichment.DataAccess.Tests;

public sealed class CompanyReadRepositoryTests : IDisposable
{
    private readonly TestDatabase _database = new();

    public CompanyReadRepositoryTests()
    {
        var enriched = Company.Create("Acme Corp", CompanyDomain.From("acme.com"));
        enriched.ApplyEnrichment(new EnrichmentData { Source = "Fake", Industry = "Technology", Description = "Anvils" });

        Seed(enriched, 3);
        Seed(Company.Create("Globex", CompanyDomain.From("globex.io")), 2);
        Seed(Company.Create("Initech 100%"), 1);
    }

    [Theory]
    [InlineData("ACME", "Acme Corp")]        // name, ignoring case
    [InlineData("globex.i", "Globex")]       // domain only
    [InlineData("100%", "Initech 100%")]     // no domain, and % is not a wildcard
    public async Task Search_ByTerm_MatchesNameOrDomain(string term, string expected)
    {
        var result = await Search(term: term);

        result.TotalCount.Should().Be(1);
        result.Items.Should().ContainSingle().Which.Name.Should().Be(expected);
    }

    [Fact]
    public async Task Search_ByTermWithoutMatch_ReturnsEmptyPage()
    {
        var result = await Search(term: "umbrella");

        result.TotalCount.Should().Be(0);
        result.Items.Should().BeEmpty();
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(30, 2)]  // Globex scores exactly 30, so the limit is inclusive
    [InlineData(31, 1)]
    [InlineData(51, 0)]
    public async Task Search_ByMinimumScore_IsInclusive(int minScore, int expectedCount)
    {
        (await Search(minScore: minScore)).TotalCount.Should().Be(expectedCount);
    }

    [Fact]
    public async Task Search_ByStatusAndIndustry_Filters()
    {
        (await Search(status: EnrichmentStatus.Pending)).TotalCount.Should().Be(2);
        (await Search(industry: "Technology")).Items.Should().ContainSingle().Which.Name.Should().Be("Acme Corp");
    }

    [Fact]
    public async Task Search_CombinesAllFilters()
    {
        var match = await Search("acme", "Technology", EnrichmentStatus.Enriched, 50);
        var noMatch = await Search("globex", "Technology", EnrichmentStatus.Enriched, 50);

        match.Items.Should().ContainSingle().Which.Should().BeEquivalentTo(
            new { Name = "Acme Corp", Domain = "acme.com", Industry = "Technology", EnrichmentScore = 50, Status = "Enriched" });
        noMatch.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task Search_PagesNewestFirst()
    {
        var first = await Search(page: 1, pageSize: 2);
        var second = await Search(page: 2, pageSize: 2);

        first.Items.Select(c => c.Name).Should().Equal("Initech 100%", "Globex");
        first.HasNextPage.Should().BeTrue();
        second.Items.Select(c => c.Name).Should().Equal("Acme Corp");
        second.HasNextPage.Should().BeFalse();
        second.TotalCount.Should().Be(3);
    }

    [Fact]
    public async Task GetStaleCompanies_ReturnsOnlyEnrichedCompaniesPastTheThreshold()
    {
        var stale = Company.Create("Stale Inc");
        stale.ApplyEnrichment(new EnrichmentData { Source = "Fake" });
        Seed(stale, 60, refreshedDaysAgo: 45);

        await using var context = _database.NewContext();
        var result = await new CompanyReadRepository(context).GetStaleCompaniesAsync(staleThresholdDays: 30);

        result.Should().ContainSingle().Which.Name.Should().Be("Stale Inc");
    }

    public void Dispose() => _database.Dispose();

    private void Seed(Company company, int createdDaysAgo, int? refreshedDaysAgo = null)
    {
        using var context = _database.NewContext();
        var entry = context.Add(company);
        entry.Property(c => c.CreatedAt).CurrentValue = DateTime.UtcNow.AddDays(-createdDaysAgo);
        if (refreshedDaysAgo is not null)
            entry.Property(c => c.LastRefreshedAt).CurrentValue = DateTime.UtcNow.AddDays(-refreshedDaysAgo.Value);
        context.SaveChanges();
    }

    private async Task<PagedResult<CompanySummary>> Search(
        string? term = null, string? industry = null, EnrichmentStatus? status = null,
        int? minScore = null, int page = 1, int pageSize = 20)
    {
        await using var context = _database.NewContext();
        return await new CompanyReadRepository(context).SearchAsync(term, industry, status, minScore, page, pageSize);
    }
}
