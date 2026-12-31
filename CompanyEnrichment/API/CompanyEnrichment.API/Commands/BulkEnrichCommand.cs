using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using MediatR;

namespace CompanyEnrichment.API.Commands
{
    public record BulkEnrichCommand(IReadOnlyList<Guid> CompanyIds) : IRequest<Result<BulkEnrichResultModel>>;
}
