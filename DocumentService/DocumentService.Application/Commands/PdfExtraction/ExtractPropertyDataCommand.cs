using ZissCorp.Shared.Api;
using DocumentService.Domain.Services;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Commands.PdfExtraction;

/// <summary>
/// Command to extract property data from a PDF using AI.
/// Corresponds to PdfAiScrapController.store2 from datum_child_api.
/// </summary>
public class ExtractPropertyDataCommand
{
    public Stream PdfStream { get; set; } = Stream.Null;
    public string FileName { get; set; } = string.Empty;
}

public class ExtractPropertyDataCommandValidator : AbstractValidator<ExtractPropertyDataCommand>
{
    public ExtractPropertyDataCommandValidator()
    {
        RuleFor(x => x.PdfStream).Must(s => s != null && s != Stream.Null).WithMessage("PDF stream is required");
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
    }
}

public class ExtractPropertyDataCommandHandler
{
    private readonly IValidator<ExtractPropertyDataCommand> _validator;
    private readonly IPdfAiExtractionService _extractionService;
    private readonly ILogger<ExtractPropertyDataCommandHandler> _logger;

    public ExtractPropertyDataCommandHandler(
        IValidator<ExtractPropertyDataCommand> validator,
        IPdfAiExtractionService extractionService,
        ILogger<ExtractPropertyDataCommandHandler> logger)
    {
        _validator = validator;
        _extractionService = extractionService;
        _logger = logger;
    }

    public virtual async Task<Result<PropertyExtractedData>> HandleAsync(ExtractPropertyDataCommand request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        _logger.LogInformation("Extracting property data from PDF: {FileName}", request.FileName);

        var result = await _extractionService.ExtractPropertyDataAsync(request.PdfStream, ct);

        if (!result.Success)
        {
            _logger.LogWarning("PDF extraction failed: {Error}", result.ErrorMessage);
            return Result<PropertyExtractedData>.Failure(result.ErrorMessage ?? "Extraction failed");
        }

        _logger.LogInformation("Property data extracted successfully from PDF: {FileName}", request.FileName);
        return Result<PropertyExtractedData>.Success(result.Data!);
    }
}
