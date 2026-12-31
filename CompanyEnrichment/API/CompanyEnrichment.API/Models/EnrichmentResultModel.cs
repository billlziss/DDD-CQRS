namespace CompanyEnrichment.API.Models
{
    public record EnrichmentResultModel(
        Guid CompanyId, bool Success, int EnrichmentScore, string? Source, string? ErrorMessage);
}
                                                                                                                                                                                                                                                      