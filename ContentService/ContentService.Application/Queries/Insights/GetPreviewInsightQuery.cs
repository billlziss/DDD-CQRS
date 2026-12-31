using ContentService.Application.Models;
using ZissCorp.Shared.Api;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to get insight preview (draft status).
/// </summary>
public class GetPreviewInsightQuery
{
    public string? HashId { get; set; }
    public int ConfigurationId { get; set; }
}
