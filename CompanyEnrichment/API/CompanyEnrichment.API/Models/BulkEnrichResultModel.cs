namespace CompanyEnrichment.API.Models
{
    public record BulkEnrichResultModel(
        int TotalRequested, int Succeeded, int Failed, IReadOnlyList<EnrichmentResultModel> Results);
}
