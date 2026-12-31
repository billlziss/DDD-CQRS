using ContentService.Application.Models;
using ZissCorp.Shared.Api;

namespace ContentService.Application.Commands.Insights;

/// <summary>
/// Command to track insight document download.
/// </summary>
public class TrackInsightDocumentCommand
{
    public int InsightId { get; set; }
    public int? UserId { get; set; }
    public string? UserIP { get; set; }
    public int ConfigurationId { get; set; }
}
