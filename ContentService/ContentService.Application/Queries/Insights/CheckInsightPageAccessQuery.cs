using ContentService.Application.Models;
using ZissCorp.Shared.Api;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to check user's access to insight pages.
/// </summary>
public class CheckInsightPageAccessQuery
{
    public int ConfigurationId { get; set; }
    public int? UserId { get; set; }
    public string? Email { get; set; }
    public int? IndustryRoleId { get; set; }
    public bool IsRequest { get; set; }
}
