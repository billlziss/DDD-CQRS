using ZissCorp.Shared.Api;
using DocumentService.Domain.Interfaces;
using FluentValidation;

namespace DocumentService.Application.Queries.Document;

/// <summary>
/// Query to check if a user has signed the NDA for a property.
/// </summary>
public class CheckNdaStatusQuery
{
    public int UserId { get; set; }
    public int PropertyId { get; set; }
}

public class CheckNdaStatusQueryValidator : AbstractValidator<CheckNdaStatusQuery>
{
    public CheckNdaStatusQueryValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0).WithMessage("PropertyId must be greater than 0");
    }
}

public class NdaStatusResponse
{
    public bool IsSigned { get; set; }
    public string? DocId { get; set; }
    public string? PdfFileName { get; set; }
    public DateTime? SignedDate { get; set; }
    public string? SignedIpAddress { get; set; }
}

public class CheckNdaStatusQueryHandler
{
    private readonly IValidator<CheckNdaStatusQuery> _validator;
    private readonly IAgreementRepository _agreementRepository;
    private readonly IUserPropertyRelationshipRepository _relationshipRepository;

    public CheckNdaStatusQueryHandler(
        IValidator<CheckNdaStatusQuery> validator,
        IAgreementRepository agreementRepository,
        IUserPropertyRelationshipRepository relationshipRepository)
    {
        _validator = validator;
        _agreementRepository = agreementRepository;
        _relationshipRepository = relationshipRepository;
    }

    public virtual async Task<Result<NdaStatusResponse>> HandleAsync(CheckNdaStatusQuery request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var agreement = await _agreementRepository.GetByUserAndPropertyAsync(
            request.UserId, request.PropertyId, ct);

        if (agreement != null)
        {
            return Result<NdaStatusResponse>.Success(new NdaStatusResponse
            {
                IsSigned = true,
                DocId = agreement.DocId,
                PdfFileName = agreement.PdfFileName,
                SignedDate = agreement.CreatedAt,
                SignedIpAddress = agreement.IpAddress
            });
        }

        // Also check the relationship table
        var relationship = await _relationshipRepository.GetByUserAndPropertyAsync(
            request.UserId, request.PropertyId, ct);

        if (relationship != null && relationship.NdaSigned)
        {
            return Result<NdaStatusResponse>.Success(new NdaStatusResponse
            {
                IsSigned = true,
                DocId = relationship.NdaDocId,
                PdfFileName = relationship.NdaPdfFileName,
                SignedDate = relationship.NdaSignedDate,
                SignedIpAddress = relationship.IpAddress
            });
        }

        return Result<NdaStatusResponse>.Success(new NdaStatusResponse
        {
            IsSigned = false
        });
    }
}
