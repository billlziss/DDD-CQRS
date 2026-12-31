using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using MediatR;

namespace CompanyEnrichment.API.Queries
{
    public record GetCompanyByIdQuery(Guid CompanyId) : IRequest<Result<CompanyModel>>;


}
