using CompanyEnrichment.Domain.Enums;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.API.Models;

namespace CompanyEnrichment.API.Queries;

public record SearchCompaniesQuery(
    string? SearchTerm,
    string? Industry,
    EnrichmentStatus? Status,
    int? MinEnrichmentScore,
    int Page = 1,
    int PageSize = 20);
