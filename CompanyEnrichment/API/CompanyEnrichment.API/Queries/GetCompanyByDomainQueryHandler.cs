using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;

namespace CompanyEnrichment.API.Queries;

public class GetCompanyByDomainQueryHandler
{
    private readonly ICompanyRepository _repository;

    public GetCompanyByDomainQueryHandler(ICompanyRepository repository) => _repository = repository;

    public virtual async Task<Result<CompanyModel>> HandleAsync(GetCompanyByDomainQuery request, CancellationToken ct)
    {
        var domain = CompanyDomain.From(request.Domain);
        var company = await _repository.GetByDomainAsync(domain, ct);

        return company is null
            ? Result<CompanyModel>.NotFound($"Company with domain {request.Domain} not found")
            : Result<CompanyModel>.Success(company.ToModel());
    }
}
