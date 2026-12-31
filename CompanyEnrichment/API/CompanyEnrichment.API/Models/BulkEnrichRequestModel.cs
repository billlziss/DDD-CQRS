using System.ComponentModel.DataAnnotations;

namespace CompanyEnrichment.API.Models
{
    public record BulkEnrichRequest
    {
        [Required, MinLength(1), MaxLength(100)]
        public IReadOnlyList<Guid> CompanyIds { get; init; } = Array.Empty<Guid>();
    }
}
