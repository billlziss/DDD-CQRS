namespace CompanyEnrichment.API.Models
{
    public record AddressModel(
        string? Street, string? City, string? State, string? PostalCode, string? Country);
}
