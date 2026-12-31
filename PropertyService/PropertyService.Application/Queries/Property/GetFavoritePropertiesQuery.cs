using Datum.Shared.Api;
using Datum.Shared.Application;
using FluentValidation;
using MediatR;
using PropertyService.Application.Models;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Query to get user's favorite properties.
/// </summary>
public class GetFavoritePropertiesQuery : IRequest<Result<PagedResult<PropertyResponseModel>>>
{
    public int UserId { get; set; }
    public int? ConfigurationId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class GetFavoritePropertiesQueryValidator : AbstractValidator<GetFavoritePropertiesQuery>
{
    public GetFavoritePropertiesQueryValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("UserId must be greater than 0");
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1).WithMessage("PageNumber must be 1 or more");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100");
    }
}

