using ZissCorp.Shared.Api;
using ZissCorp.Shared.Application;
using FluentValidation;
using PropertyService.Application.Models;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Query to get a property by GUID.
/// </summary>
public class GetPropertyByGuidQuery
{
    public string Guid { get; set; } = string.Empty;
}

public class GetPropertyByGuidQueryValidator : AbstractValidator<GetPropertyByGuidQuery>
{
    public GetPropertyByGuidQueryValidator()
    {
        RuleFor(x => x.Guid).NotEmpty().WithMessage("Guid is required");
    }
}

