using ZissCorp.Shared.Api;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.Services;
using FluentValidation;
using Microsoft.Extensions.Configuration;

namespace DocumentService.Application.Queries.Agreement;

/// <summary>
/// Query to get agreement/NDA details for a user and property.
/// </summary>
public class GetAgreementQuery
{
    public int UserId { get; set; }
    public int PropertyId { get; set; }
    public bool IncludePdfUrl { get; set; } = true;
}

public class GetAgreementQueryValidator : AbstractValidator<GetAgreementQuery>
{
    public GetAgreementQueryValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0).WithMessage("PropertyId must be greater than 0");
    }
}

public class AgreementDetailsResponse
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int PropertyId { get; set; }
    public string? DocId { get; set; }
    public string? PdfFileName { get; set; }
    public string? PdfUrl { get; set; }
    public string? IpAddress { get; set; }
    public string? UserEmail { get; set; }
    public DateTime SignedAt { get; set; }
}

public class GetAgreementQueryHandler
{
    private readonly IValidator<GetAgreementQuery> _validator;
    private readonly IAgreementRepository _agreementRepository;
    private readonly IBlobStorageService _blobStorageService;
    private readonly IConfiguration _configuration;

    public GetAgreementQueryHandler(
        IValidator<GetAgreementQuery> validator,
        IAgreementRepository agreementRepository,
        IBlobStorageService blobStorageService,
        IConfiguration configuration)
    {
        _validator = validator;
        _agreementRepository = agreementRepository;
        _blobStorageService = blobStorageService;
        _configuration = configuration;
    }

    public virtual async Task<Result<AgreementDetailsResponse>> HandleAsync(GetAgreementQuery request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var agreement = await _agreementRepository.GetByUserAndPropertyAsync(
            request.UserId, request.PropertyId, ct);

        if (agreement == null)
        {
            return Result<AgreementDetailsResponse>.NotFound("Agreement not found");
        }

        var response = new AgreementDetailsResponse
        {
            Id = agreement.Id.Value,
            UserId = agreement.UserId,
            PropertyId = agreement.PropertyId,
            DocId = agreement.DocId,
            PdfFileName = agreement.PdfFileName,
            IpAddress = agreement.IpAddress,
            UserEmail = agreement.UserEmail,
            SignedAt = agreement.CreatedAt
        };

        // Generate SAS URL for PDF download
        if (request.IncludePdfUrl && !string.IsNullOrEmpty(agreement.DocId) && !string.IsNullOrEmpty(agreement.PdfFileName))
        {
            var containerName = _configuration["AzureStorage:AgreementContainer"] ?? "agreements";
            var blobPath = $"PropertyCASignedDocuments/{agreement.DocId}/{agreement.PdfFileName}";
            response.PdfUrl = await _blobStorageService.GetSasUrlAsync(
                containerName,
                blobPath,
                TimeSpan.FromHours(1),
                ct);
        }

        return Result<AgreementDetailsResponse>.Success(response);
    }
}
