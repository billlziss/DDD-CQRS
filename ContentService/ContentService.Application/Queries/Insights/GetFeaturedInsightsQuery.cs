using ContentService.Application.Models;
using Datum.Shared.Api;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to get featured insights for a configuration.
/// </summary>
public class GetFeaturedInsightsQuery
{
    public int ConfigurationId { get; set; }
}
