namespace CompanyEnrichment.API.Models;

public record CompanySummaryModel(
    Guid Id,
    string Name,
    string? Domain,
    string? Industry,
    int EnrichmentScore,
    string Status);
