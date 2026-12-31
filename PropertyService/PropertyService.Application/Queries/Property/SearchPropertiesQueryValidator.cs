using FluentValidation;

namespace PropertyService.Application.Queries.Property;

public class SearchPropertiesQueryValidator : AbstractValidator<SearchPropertiesQuery>
{
    public SearchPropertiesQueryValidator()
    {
        // No upper limit on the page size, because property-new asks for every property.
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1).WithMessage("PageNumber must be 1 or more");
        RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1).WithMessage("PageSize must be 1 or more");
    }
}
