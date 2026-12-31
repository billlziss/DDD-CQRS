using ZissCorp.Shared.Api;

namespace ContentService.Application.Commands.Newsletter;

/// <summary>
/// Command to subscribe to newsletter.
/// </summary>
public class SubscribeNewsletterCommand
{
    public string Email { get; set; } = string.Empty;
    public int? UserId { get; set; }
    public string? RequestIp { get; set; }
}

/// <summary>
/// Response model for newsletter subscription.
/// </summary>
public class SubscribeNewsletterResponse
{
    public int Id { get; set; }
    public string Message { get; set; } = "Thank you for subscribing!";
}

