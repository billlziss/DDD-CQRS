using ZissCorp.Shared.Api;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to get available insight categories.
/// </summary>
public class GetInsightCategoriesQuery
{
    public int ConfigurationId { get; set; }
}
