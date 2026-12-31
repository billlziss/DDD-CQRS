using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.API.Models;
using FluentValidation;

namespace CompanyEnrichment.API.Queries;

public class SearchCompaniesQueryHandler
{
    private readonly IValidator<SearchCompaniesQuery> _validator;
    private readonly ICompanyReadRepository _readRepository;

    public SearchCompaniesQueryHandler(IValidator<SearchCompaniesQuery> validator, ICompanyReadRepository readRepository)
    {
        _validator = validator;
        _readRepository = readRepository;
    }

    public virtual async Task<PagedResult<CompanySummary>> HandleAsync(SearchCompaniesQuery request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        return await _readRepository.SearchAsync(
            request.SearchTerm,
            request.Industry,
            request.Status,
            request.MinEnrichmentScore,
            request.Page,
            request.PageSize,
            ct);
    }
}
