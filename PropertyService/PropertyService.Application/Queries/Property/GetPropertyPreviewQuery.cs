using Datum.Shared.Api;
using FluentValidation;
using MediatR;
using PropertyService.Application.Models;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Query to get a property preview (limited data for preview purposes).
/// </summary>
public class GetPropertyPreviewQuery : IRequest<Result<PropertyResponseModel>>
{
    public int? PropertyId { get; set; }
    public string? HashId { get; set; }
}

public class GetPropertyPreviewQueryValidator : AbstractValidator<GetPropertyPreviewQuery>
{
    public GetPropertyPreviewQueryValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0).WithMessage("PropertyId must be greater than 0");
        RuleFor(x => x.HashId).NotEmpty().When(x => !x.PropertyId.HasValue).WithMessage("PropertyId or HashId is required");
    }
}

