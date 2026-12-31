using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;

namespace CompanyEnrichment.API.Queries
{
    public class GetCompanyByIdQueryHandler
    {
        private readonly ICompanyRepository _repository;

        public GetCompanyByIdQueryHandler(ICompanyRepository repository) => _repository = repository;

        public virtual async Task<Result<CompanyModel>> HandleAsync(GetCompanyByIdQuery request, CancellationToken ct)
        {
            var companyId = CompanyId.From(request.CompanyId);
            var company = await _repository.GetByIdAsync(companyId, ct);

            return company is null
                ? Result<CompanyModel>.NotFound($"Company {request.CompanyId} not found")
                : Result<CompanyModel>.Success(company.ToModel());
        }
    }
}
