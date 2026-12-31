using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;

namespace CompanyEnrichment.API.Commands;

public record EnrichCompanyCommand(Guid CompanyId);
