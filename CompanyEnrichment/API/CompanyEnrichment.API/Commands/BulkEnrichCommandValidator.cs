using FluentValidation;

namespace CompanyEnrichment.API.Commands;

public class BulkEnrichCommandValidator : AbstractValidator<BulkEnrichCommand>
{
    // Companies are enriched one at a time within the request, so a longer list would time out.
    private const int MaximumCompanies = 100;

    public BulkEnrichCommandValidator()
    {
        RuleFor(x => x.CompanyIds)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("At least one company ID is required")
            .Must(ids => ids.Count <= MaximumCompanies).WithMessage($"At most {MaximumCompanies} companies can be enriched at a time");
    }
}
