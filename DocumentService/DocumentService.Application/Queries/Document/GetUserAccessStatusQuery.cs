using ZissCorp.Shared.Api;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.ValueObjects;
using FluentValidation;

namespace DocumentService.Application.Queries.Document;

/// <summary>
/// Query to get a user's access status for a property.
/// </summary>
public class GetUserAccessStatusQuery
{
    public int UserId { get; set; }
    public int PropertyId { get; set; }
    public int? DirectoryId { get; set; }
}

public class GetUserAccessStatusQueryValidator : AbstractValidator<GetUserAccessStatusQuery>
{
    public GetUserAccessStatusQueryValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0).WithMessage("PropertyId must be greater than 0");
        RuleFor(x => x.DirectoryId).GreaterThan(0).WithMessage("DirectoryId must be greater than 0");
    }
}

public class UserPropertyAccessStatus
{
    public int UserId { get; set; }
    public int PropertyId { get; set; }
    public bool NdaSigned { get; set; }
    public DateTime? NdaSignedDate { get; set; }
    public string? NdaDocId { get; set; }
    public bool DdApproved { get; set; }
    public DateTime? DdApprovedDate { get; set; }
    public string DdRequestStatus { get; set; } = "None";
    public DateTime? DdRequestedDate { get; set; }
    public DirectoryAccessStatus? DirectoryAccess { get; set; }
}

public class DirectoryAccessStatus
{
    public int DirectoryId { get; set; }
    public string AccessLevel { get; set; } = string.Empty;
    public bool HasAccess { get; set; }
    public string OmAccessStatus { get; set; } = "None";
    public DateTime? OmRequestedDate { get; set; }
    public DateTime? OmApprovedDate { get; set; }
}

public class GetUserAccessStatusQueryHandler
{
    private readonly IValidator<GetUserAccessStatusQuery> _validator;
    private readonly IUserPropertyRelationshipRepository _relationshipRepository;
    private readonly IDocumentOMAccessRepository _omAccessRepository;
    private readonly IDirectoryRepository _directoryRepository;

    public GetUserAccessStatusQueryHandler(
        IValidator<GetUserAccessStatusQuery> validator,
        IUserPropertyRelationshipRepository relationshipRepository,
        IDocumentOMAccessRepository omAccessRepository,
        IDirectoryRepository directoryRepository)
    {
        _validator = validator;
        _relationshipRepository = relationshipRepository;
        _omAccessRepository = omAccessRepository;
        _directoryRepository = directoryRepository;
    }

    public virtual async Task<Result<UserPropertyAccessStatus>> HandleAsync(
        GetUserAccessStatusQuery request,
        CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var relationship = await _relationshipRepository.GetByUserAndPropertyAsync(
            request.UserId, request.PropertyId, ct);

        var status = new UserPropertyAccessStatus
        {
            UserId = request.UserId,
            PropertyId = request.PropertyId,
            NdaSigned = relationship?.NdaSigned ?? false,
            NdaSignedDate = relationship?.NdaSignedDate,
            NdaDocId = relationship?.NdaDocId,
            DdApproved = relationship?.DdApproved ?? false,
            DdApprovedDate = relationship?.DdApprovedDate,
            DdRequestStatus = relationship?.DueDiligenceRequestStatus.ToString() ?? "None",
            DdRequestedDate = relationship?.DdRequestedDate
        };

        // If specific directory requested, get its access status
        if (request.DirectoryId.HasValue)
        {
            var directoryId = DirectoryId.From(request.DirectoryId.Value);
            var directory = await _directoryRepository.GetByIdAsync(directoryId, ct);

            if (directory != null)
            {
                var directoryAccess = new DirectoryAccessStatus
                {
                    DirectoryId = request.DirectoryId.Value,
                    AccessLevel = directory.AccessLevel.ToString()
                };

                // Determine access based on directory access level
                switch (directory.AccessLevel)
                {
                    case DocumentAccessLevel.Public:
                        directoryAccess.HasAccess = true;
                        break;

                    case DocumentAccessLevel.OM:
                        var omAccess = await _omAccessRepository.GetByUserAndDirectoryAsync(
                            request.UserId, directoryId, ct);
                        if (omAccess != null)
                        {
                            directoryAccess.HasAccess = omAccess.Access == AccessRequestStatus.Approved;
                            directoryAccess.OmAccessStatus = omAccess.Access.ToString();
                            directoryAccess.OmRequestedDate = omAccess.CreatedAt;
                            if (omAccess.Access == AccessRequestStatus.Approved)
                            {
                                directoryAccess.OmApprovedDate = omAccess.ModifiedAt;
                            }
                        }
                        break;

                    case DocumentAccessLevel.DueDiligence:
                        directoryAccess.HasAccess = status.DdApproved;
                        break;

                    case DocumentAccessLevel.HighSecurity:
                        directoryAccess.HasAccess = false; // Requires special handling
                        break;
                }

                status.DirectoryAccess = directoryAccess;
            }
        }

        return Result<UserPropertyAccessStatus>.Success(status);
    }
}
