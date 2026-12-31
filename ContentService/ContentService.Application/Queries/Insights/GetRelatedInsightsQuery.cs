using ContentService.Application.Models;
using ZissCorp.Shared.Api;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to get related insights by category.
/// </summary>
public class GetRelatedInsightsQuery
{
    public int ConfigurationId { get; set; }
    public string? Category { get; set; }
    public int ExcludeInsightId { get; set; }
}
