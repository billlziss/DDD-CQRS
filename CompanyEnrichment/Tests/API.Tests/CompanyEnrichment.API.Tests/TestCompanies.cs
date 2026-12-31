using CompanyEnrichment.Domain.DomainObjects;
using CompanyEnrichment.Domain.ValueObjects;

namespace CompanyEnrichment.API.Tests;

internal static class TestCompanies
{
    public static Company Pending(string name = "Acme Corp", string domain = "acme.com") =>
        Company.Create(name, CompanyDomain.From(domain));

    public static Company Enriched(string name = "Acme Corp", string domain = "acme.com")
    {
        var company = Pending(name, domain);
        Enrich(company, "Original");
        company.ClearDomainEvents();
        return company;
    }

    public static bool Enrich(Company company, string source)
    {
        company.ApplyEnrichment(new EnrichmentData { Source = source, Industry = "Technology" });
        return true;
    }

    public static bool Fail(Company company)
    {
        company.MarkEnrichmentFailed("No provider returned data");
        return false;
    }
}
