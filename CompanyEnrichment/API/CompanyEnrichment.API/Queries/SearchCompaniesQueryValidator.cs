using FluentValidation;

namespace CompanyEnrichment.API.Queries;

public class SearchCompaniesQueryValidator : AbstractValidator<SearchCompaniesQuery>
{
    public SearchCompaniesQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("Page must be 1 or more");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100");
        RuleFor(x => x.MinEnrichmentScore).InclusiveBetween(0, 100).WithMessage("MinScore must be between 0 and 100");
        RuleFor(x => x.Status).IsInEnum().WithMessage("Status is not a known enrichment status");
    }
}
