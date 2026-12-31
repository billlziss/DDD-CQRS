using ZissCorp.Shared.Api;

namespace ContentService.Application.Commands.Insights;

/// <summary>
/// Command to track insight page view.
/// </summary>
public class TrackInsightPageViewCommand
{
    public int InsightId { get; set; }
    public int? UserId { get; set; }
    public string? UserIP { get; set; }
    public string? Device { get; set; }
    public int ConfigurationId { get; set; }
    public int? HostedConfigurationId { get; set; }
    public bool IsNonHosted { get; set; }
}
