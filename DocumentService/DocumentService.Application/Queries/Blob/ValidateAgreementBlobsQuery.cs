using ZissCorp.Shared.Api;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.Services;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Queries.Blob;

/// <summary>
/// Query to validate agreement PDFs exist in blob storage.
/// Corresponds to BlobStorageController.index from datum_child_api.
/// </summary>
public class ValidateAgreementBlobsQuery
{
    public int PageSize { get; set; } = 100;
    public int Page { get; set; } = 1;
}

public class ValidateAgreementBlobsQueryValidator : AbstractValidator<ValidateAgreementBlobsQuery>
{
    public ValidateAgreementBlobsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("Page must be 1 or more");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 1000).WithMessage("PageSize must be between 1 and 1000");
    }
}

public class BlobValidationResult
{
    public int TotalChecked { get; set; }
    public int Missing { get; set; }
    public List<MissingBlobInfo> MissingBlobs { get; set; } = new();
}

public class MissingBlobInfo
{
    public int PropertyId { get; set; }
    public string DocId { get; set; } = string.Empty;
    public DateTime CreatedDateTime { get; set; }
    public int UserId { get; set; }
}

public class ValidateAgreementBlobsQueryHandler
{
    private readonly IValidator<ValidateAgreementBlobsQuery> _validator;
    private readonly IAgreementRepository _agreementRepository;
    private readonly IBlobStorageService _blobStorageService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ValidateAgreementBlobsQueryHandler> _logger;

    public ValidateAgreementBlobsQueryHandler(
        IValidator<ValidateAgreementBlobsQuery> validator,
        IAgreementRepository agreementRepository,
        IBlobStorageService blobStorageService,
        IConfiguration configuration,
        ILogger<ValidateAgreementBlobsQueryHandler> logger)
    {
        _validator = validator;
        _agreementRepository = agreementRepository;
        _blobStorageService = blobStorageService;
        _configuration = configuration;
        _logger = logger;
    }

    public virtual async Task<Result<BlobValidationResult>> HandleAsync(ValidateAgreementBlobsQuery request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var result = new BlobValidationResult();

        // Get agreements with DocIds (signed agreements)
        var agreements = await _agreementRepository.GetSignedAgreementsAsync(
            request.Page,
            request.PageSize,
            ct);

        var containerName = _configuration["AzureStorage:AgreementContainer"] ?? "agreements";

        foreach (var agreement in agreements)
        {
            if (string.IsNullOrEmpty(agreement.DocId))
                continue;

            result.TotalChecked++;

            var blobPath = $"PropertyCASignedDocuments/{agreement.DocId}";
            var exists = await _blobStorageService.ExistsAsync(containerName, blobPath, ct);

            if (!exists)
            {
                result.MissingBlobs.Add(new MissingBlobInfo
                {
                    PropertyId = agreement.PropertyId,
                    DocId = agreement.DocId,
                    CreatedDateTime = agreement.CreatedDateTime,
                    UserId = agreement.UserId
                });
            }
        }

        result.Missing = result.MissingBlobs.Count;

        _logger.LogInformation(
            "Blob validation completed: Total={Total}, Missing={Missing}",
            result.TotalChecked, result.Missing);

        return Result<BlobValidationResult>.Success(result);
    }
}
