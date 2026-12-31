using CompanyEnrichment.Domain.DomainObjects;
using CompanyEnrichment.Domain.Enums;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using CompanyEnrichment.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;

namespace CompanyEnrichment.DataAccess.Tests;

public class EnrichmentOrchestratorTests
{
    private readonly Company _company = Company.Create("Acme", CompanyDomain.From("acme.com"));

    [Fact]
    public async Task Enrich_UsesTheLowestPriorityNumberFirst()
    {
        var second = new FakeProvider("Second", 2);
        var first = new FakeProvider("First", 1);

        (await Enrich(second, first)).Should().BeTrue();

        _company.EnrichmentSource.Should().Be("First");
        _company.Status.Should().Be(EnrichmentStatus.Enriched);
        first.ReceivedRequest.Should().Be(("Acme", "acme.com"));
        second.ReceivedRequest.Should().BeNull();
    }

    public static TheoryData<FakeProvider> UnhelpfulProviders => new()
    {
        new FakeProvider("Unavailable", 1) { Available = false },
        new FakeProvider("NoData", 1) { ReturnsData = false },
        new FakeProvider("Throws", 1) { Error = new HttpRequestException("timeout") }
    };

    [Theory]
    [MemberData(nameof(UnhelpfulProviders))]
    public async Task Enrich_FallsBackToTheNextProvider(FakeProvider unhelpful)
    {
        (await Enrich(unhelpful, new FakeProvider("Backup", 2))).Should().BeTrue();

        _company.EnrichmentSource.Should().Be("Backup");
    }

    [Theory]
    [MemberData(nameof(UnhelpfulProviders))]
    public async Task Enrich_WhenEveryProviderFails_MarksTheCompanyFailed(FakeProvider unhelpful)
    {
        (await Enrich(unhelpful)).Should().BeFalse();

        _company.Status.Should().Be(EnrichmentStatus.Failed);
    }

    [Fact]
    public async Task Enrich_WithNoProviders_MarksTheCompanyFailed()
    {
        (await Enrich()).Should().BeFalse();

        _company.Status.Should().Be(EnrichmentStatus.Failed);
    }

    private Task<bool> Enrich(params IEnrichmentProvider[] providers) =>
        new EnrichmentOrchestrator(providers, NullLogger<EnrichmentOrchestrator>.Instance).EnrichAsync(_company);

    public sealed class FakeProvider : IEnrichmentProvider
    {
        public FakeProvider(string name, int priority) => (ProviderName, Priority) = (name, priority);

        public string ProviderName { get; }
        public int Priority { get; }
        public bool Available { get; init; } = true;
        public bool ReturnsData { get; init; } = true;
        public Exception? Error { get; init; }
        public (string Name, string? Domain)? ReceivedRequest { get; private set; }

        public Task<bool> IsAvailableAsync(CancellationToken ct = default) => Task.FromResult(Available);

        public Task<EnrichmentData?> EnrichAsync(string companyName, string? domain, CancellationToken ct = default)
        {
            ReceivedRequest = (companyName, domain);
            if (Error is not null)
                throw Error;

            return Task.FromResult(ReturnsData ? new EnrichmentData { Source = ProviderName } : null);
        }

        public override string ToString() => ProviderName;
    }
}
