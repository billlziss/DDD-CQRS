using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using ZissCorp.Shared.Api;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace ContentService.Application.Commands.ContactForm;

/// <summary>
/// Handler for SubmitContactFormCommand.
/// Performance: Email sending is async/non-blocking to avoid blocking request threads.
/// </summary>
public class SubmitContactFormCommandHandler
{
    private readonly IValidator<SubmitContactFormCommand> _validator;
    private readonly IContactFormSubmissionRepository _contactFormRepository;
    private readonly IEmailNotificationService _emailNotificationService;
    private readonly ILogger<SubmitContactFormCommandHandler> _logger;

    public SubmitContactFormCommandHandler(
        IValidator<SubmitContactFormCommand> validator,
        IContactFormSubmissionRepository contactFormRepository,
        IEmailNotificationService emailNotificationService,
        ILogger<SubmitContactFormCommandHandler> logger)
    {
        _validator = validator;
        _contactFormRepository = contactFormRepository;
        _emailNotificationService = emailNotificationService;
        _logger = logger;
    }

    public virtual async Task<Result<SubmitContactFormResponse>> HandleAsync(SubmitContactFormCommand request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        try
        {
            // Create contact form submission
            var submission = ContactFormSubmission.Create(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Phone,
                request.Subject,
                request.Message,
                request.FilePath,
                request.FileName,
                request.FileMimeType,
                request.IpAddress,
                request.UserAgent,
                request.ConfigurationId);

            var createdSubmission = await _contactFormRepository.AddAsync(submission, ct);

            _logger.LogInformation("Contact form submission saved successfully, submission_id: {SubmissionId}, email: {Email}",
                createdSubmission.Id,
                request.Email.Substring(0, Math.Min(50, request.Email.Length)));

            // Performance: Send email notification asynchronously (non-blocking)
            // This doesn't block the request thread and returns immediately
            _ = _emailNotificationService.SendContactFormNotificationAsync(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Subject,
                request.Message,
                request.FilePath,
                ct);

            return Result<SubmitContactFormResponse>.Success(new SubmitContactFormResponse
            {
                SubmissionId = createdSubmission.Id,
                Message = "A member of our team will be in touch shortly. Thank you for your interest."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Contact form submission error, email: {Email}",
                request.Email.Substring(0, Math.Min(50, request.Email.Length)));

            return Result<SubmitContactFormResponse>.Failure(
                "An error occurred while processing your submission. Please try again later.");
        }
    }
}

