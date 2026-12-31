using ContentService.Application.Models;
using Datum.Shared.Api;
using FluentValidation;
using MediatR;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to get paginated insight listing.
/// </summary>
public class GetInsightListingQuery : IRequest<Result<InsightListingResponseModel>>
{
    public int ConfigurationId { get; set; }
    public string? Category { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
}

public class GetInsightListingQueryValidator : AbstractValidator<GetInsightListingQuery>
{
    public GetInsightListingQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("Page must be 1 or more");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100");
    }
}
