using Datum.Shared.Api;
using Datum.Shared.Application;
using MediatR;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Query to get total count of properties matching filter criteria.
/// </summary>
public class GetTotalByFilterQuery : PropertySearchCriteria, IRequest<Result<int>>
{
}
