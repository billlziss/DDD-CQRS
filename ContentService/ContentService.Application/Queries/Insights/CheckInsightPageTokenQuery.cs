using ContentService.Application.Models;
using Datum.Shared.Api;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to verify insight page access token.
/// </summary>
public class CheckInsightPageTokenQuery
{
    public string? Token { get; set; }
    public int? CurrentUserId { get; set; }
}
