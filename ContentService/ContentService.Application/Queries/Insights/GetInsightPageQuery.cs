using ContentService.Application.Models;
using ZissCorp.Shared.Api;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to get a single insight page.
/// </summary>
public class GetInsightPageQuery
{
    public int ConfigurationId { get; set; }
    public string? InsightId { get; set; }
    public bool IsInsightView { get; set; }
    public string? Device { get; set; }
    public string? UserIP { get; set; }
    public int? UserId { get; set; }
}
