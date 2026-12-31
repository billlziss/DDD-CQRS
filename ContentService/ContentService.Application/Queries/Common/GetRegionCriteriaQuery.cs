using ContentService.Application.Models;
using Datum.Shared.Api;

namespace ContentService.Application.Queries.Common;

/// <summary>
/// Query to get acquisition criteria types with subtypes filtered by region.
/// Used for the getStateCityBaseOnPrefferedRegion endpoint.
/// </summary>
public class GetRegionCriteriaQuery
{
    public List<int>? RegionIds { get; set; }
}
