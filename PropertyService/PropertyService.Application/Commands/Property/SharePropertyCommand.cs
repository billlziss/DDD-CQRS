using ZissCorp.Shared.Api;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.Services;
using PropertyService.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Command to share a property via email.
/// </summary>
public class SharePropertyCommand
{
    public int PropertyId { get; set; }
    public string ShareEmails { get; set; } = string.Empty;
    public string YourEmail { get; set; } = string.Empty;
    public string YourName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? PropertyUrl { get; set; }

    /// <summary>
    /// The addresses in <see cref="ShareEmails"/>, which are separated by commas, slashes or new lines.
    /// </summary>
    public IReadOnlyList<string> Recipients =>
        (ShareEmails ?? string.Empty)
            .Split([',', '/', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct()
            .ToList();
}

/// <summary>
/// Validator for SharePropertyCommand.
/// </summary>
public class SharePropertyCommandValidator : AbstractValidator<SharePropertyCommand>
{
    public SharePropertyCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0);
        RuleFor(x => x.Recipients).NotEmpty().OverridePropertyName(nameof(SharePropertyCommand.ShareEmails))
            .WithMessage("At least one email is required");
        RuleForEach(x => x.Recipients).EmailAddress().OverridePropertyName(nameof(SharePropertyCommand.ShareEmails))
            .WithMessage("'{PropertyValue}' is not a valid email address");
        RuleFor(x => x.YourEmail).NotEmpty().EmailAddress();
        RuleFor(x => x.YourName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Message).NotEmpty();
    }
}

/// <summary>
/// Handler for sharing a property via email.
/// </summary>
public class SharePropertyCommandHandler
{
    private readonly IValidator<SharePropertyCommand> _validator;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IEmailService _emailService;
    private readonly ILogger<SharePropertyCommandHandler> _logger;

    public SharePropertyCommandHandler(
        IValidator<SharePropertyCommand> validator,
        IPropertyRepository propertyRepository,
        IEmailService emailService,
        ILogger<SharePropertyCommandHandler> logger)
    {
        _validator = validator;
        _propertyRepository = propertyRepository;
        _emailService = emailService;
        _logger = logger;
    }

    public virtual async Task<Result<bool>> HandleAsync(SharePropertyCommand request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var propertyId = PropertyId.From(request.PropertyId);
        var property = await _propertyRepository.GetByIdAsync(propertyId, ct);

        if (property == null)
        {
            _logger.LogWarning("Property not found for share: PropertyId={PropertyId}", request.PropertyId);
            return Result<bool>.NotFound("Property not found");
        }

        var recipients = request.Recipients
            .Select(e => new EmailRecipient { Email = e })
            .ToList();

        if (!recipients.Any())
        {
            return Result<bool>.Failure("No valid email addresses provided", ResultErrorType.Validation);
        }

        var subject = $"{property.Name} Shared by {request.YourName}";
        var htmlContent = BuildShareEmailHtml(property.Name, request.YourName, request.Message, request.PropertyUrl);

        var success = await _emailService.SendEmailAsync(
            subject,
            recipients,
            htmlContent,
            replyTo: request.YourEmail,
            fromName: request.YourName,
            ct: ct);

        if (!success)
        {
            _logger.LogWarning("Failed to send share email for PropertyId={PropertyId}", request.PropertyId);
            return Result<bool>.ExternalServiceError("Failed to send email");
        }

        _logger.LogInformation(
            "Property shared via email: PropertyId={PropertyId}, Recipients={Count}",
            request.PropertyId,
            recipients.Count);

        return Result<bool>.Success(true);
    }

    private static string BuildShareEmailHtml(string propertyName, string senderName, string message, string? propertyUrl)
    {
        var linkHtml = !string.IsNullOrWhiteSpace(propertyUrl)
            ? $"<p><a href=\"{propertyUrl}\" style=\"color: #000F9F;\">View Property</a></p>"
            : string.Empty;

        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ border-top: 3px solid #000F9F; padding-top: 20px; }}
        .content {{ padding: 20px 0; }}
        .footer {{ color: #666; font-size: 12px; padding-top: 20px; border-top: 1px solid #eee; }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h2>{propertyName}</h2>
            <p><strong>{senderName}</strong> has shared this property with you.</p>
        </div>
        <div class=""content"">
            <p>{message}</p>
            {linkHtml}
        </div>
        <div class=""footer"">
            <p>This email was sent on behalf of {senderName}.</p>
        </div>
    </div>
</body>
</html>";
    }
}
