using CompanyEnrichment.DataAccess.Repositories;
using CompanyEnrichment.Domain.DomainObjects;
using CompanyEnrichment.Domain.Enums;
using CompanyEnrichment.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace CompanyEnrichment.DataAccess.Tests;

public sealed class CompanyRepositoryTests : IDisposable
{
    private readonly TestDatabase _database = new();

    [Fact]
    public async Task EnrichedCompany_RoundTripsAllValueObjects()
    {
        var company = NewCompany("Acme", "acme.com");
        company.ApplyEnrichment(new EnrichmentData
        {
            Source = "Fake",
            Industry = "Technology",
            AnnualRevenue = Money.From(1250000.50m, "eur"),
            Address = new Address { Street = "1 Main St", City = "Oslo", Country = "Norway" },
            SocialProfiles = new SocialProfiles { LinkedIn = "linkedin.com/acme" }
        });
        await Save(company);

        var loaded = await Load(company.Id);

        loaded!.Domain.Should().Be(company.Domain);
        loaded.Status.Should().Be(EnrichmentStatus.Enriched);
        loaded.EnrichmentScore.Should().Be(company.EnrichmentScore);
        loaded.AnnualRevenue.Should().Be(Money.From(1250000.50m, "EUR"));
        loaded.Address.City.Should().Be("Oslo");
        loaded.SocialProfiles.LinkedIn.Should().Be("linkedin.com/acme");
        loaded.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public async Task PendingCompany_LoadsWithEmptyValueObjects()
    {
        var company = NewCompany("Acme");
        await Save(company);

        var loaded = await Load(company.Id);

        loaded!.Domain.Should().BeNull();
        loaded.AnnualRevenue.Should().BeNull();
        loaded.Address.IsEmpty.Should().BeTrue();
        loaded.SocialProfiles.Should().Be(SocialProfiles.Empty);
    }

    [Fact]
    public async Task GetById_WhenMissing_ReturnsNull()
    {
        (await Load(CompanyId.Create())).Should().BeNull();
    }

    [Fact]
    public async Task DomainLookups_FindOnlyTheMatchingCompany()
    {
        var acme = NewCompany("Acme", "acme.com");
        await Save(acme, NewCompany("Other", "other.com"), NewCompany("No domain"));

        await using var context = _database.NewContext();
        var repository = new CompanyRepository(context);

        (await repository.GetByDomainAsync(CompanyDomain.From("ACME.com")))!.Id.Should().Be(acme.Id);
        (await repository.ExistsAsync(CompanyDomain.From("acme.com"))).Should().BeTrue();
        (await repository.ExistsAsync(CompanyDomain.From("missing.com"))).Should().BeFalse();
    }

    [Fact]
    public async Task GetByIds_ReturnsOnlyExistingCompanies()
    {
        var first = NewCompany("First");
        var second = NewCompany("Second");
        await Save(first, second, NewCompany("Third"));

        await using var context = _database.NewContext();
        var found = await new CompanyRepository(context)
            .GetByIdsAsync(new[] { first.Id, second.Id, CompanyId.Create() });

        found.Select(c => c.Id).Should().BeEquivalentTo(new[] { first.Id, second.Id });
    }

    [Fact]
    public async Task Save_WithDuplicateDomain_IsRejected()
    {
        await Save(NewCompany("Acme", "acme.com"));

        var act = () => Save(NewCompany("Copycat", "acme.com"));

        await act.Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public async Task Save_WithoutDomain_AllowsMany()
    {
        await Save(NewCompany("One"), NewCompany("Two"));

        await using var context = _database.NewContext();
        (await context.Companies.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task Refresh_OverwritesPreviouslyStoredEnrichment()
    {
        var company = NewCompany("Acme", "acme.com");
        company.ApplyEnrichment(new EnrichmentData { Source = "Old", Address = new Address { City = "Oslo" } });
        await Save(company);

        await using (var context = _database.NewContext())
        {
            var repository = new CompanyRepository(context);
            var tracked = await repository.GetByIdAsync(company.Id);
            tracked!.RequestRefresh();
            tracked.ApplyEnrichment(new EnrichmentData { Source = "New", Address = new Address { City = "Rome" } });
            await repository.SaveChangesAsync();
        }

        var loaded = await Load(company.Id);
        loaded!.EnrichmentSource.Should().Be("New");
        loaded.Address.City.Should().Be("Rome");
    }

    public void Dispose() => _database.Dispose();

    private static Company NewCompany(string name, string? domain = null) =>
        Company.Create(name, domain is null ? null : CompanyDomain.From(domain));

    private async Task Save(params Company[] companies)
    {
        await using var context = _database.NewContext();
        var repository = new CompanyRepository(context);
        foreach (var company in companies)
            await repository.AddAsync(company);
        await repository.SaveChangesAsync();
    }

    private async Task<Company?> Load(CompanyId id)
    {
        await using var context = _database.NewContext();
        return await new CompanyRepository(context).GetByIdAsync(id);
    }
}
