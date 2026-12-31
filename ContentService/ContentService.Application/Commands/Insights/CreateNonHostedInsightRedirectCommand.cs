using ContentService.Application.Models;
using ZissCorp.Shared.Api;

namespace ContentService.Application.Commands.Insights;

/// <summary>
/// Command to create non-hosted insight redirect URL and tracking.
/// </summary>
public class CreateNonHostedInsightRedirectCommand
{
    public string? HashId { get; set; }
    public int? UserId { get; set; }
    public string? UserIP { get; set; }
    public int ConfigurationId { get; set; }
}
