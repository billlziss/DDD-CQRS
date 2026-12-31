using Datum.Shared.Api;
using DocumentService.Domain.Interfaces;
using MediatR;

namespace DocumentService.Application.Queries.Document;

/// <summary>
/// Checks whether a user may open a property's Offering Memorandum or Due Diligence documents.
/// datum_child_api: POST /v1/check-sequrity-role-access
/// </summary>
public class CheckDocumentTypeAccessQuery : IRequest<Result<bool>>
{
    public const string OfferingMemorandum = "Offering Memorandum";
    public const string DueDiligence = "Due Diligence";

    public int UserId { get; set; }
    public int PropertyId { get; set; }
    public string Type { get; set; } = string.Empty;
}

public class CheckDocumentTypeAccessQueryHandler : IRequestHandler<CheckDocumentTypeAccessQuery, Result<bool>>
{
    private readonly IUserPropertyRelationshipRepository _relationshipRepository;

    public CheckDocumentTypeAccessQueryHandler(IUserPropertyRelationshipRepository relationshipRepository)
    {
        _relationshipRepository = relationshipRepository;
    }

    public async Task<Result<bool>> Handle(CheckDocumentTypeAccessQuery request, CancellationToken ct)
    {
        if (request.Type is not (CheckDocumentTypeAccessQuery.OfferingMemorandum or CheckDocumentTypeAccessQuery.DueDiligence))
        {
            return Result<bool>.Failure(
                $"Type must be '{CheckDocumentTypeAccessQuery.OfferingMemorandum}' or '{CheckDocumentTypeAccessQuery.DueDiligence}'");
        }

        var relationship = await _relationshipRepository.GetByUserAndPropertyAsync(request.UserId, request.PropertyId, ct);

        return Result<bool>.Success(relationship != null &&
            (request.Type == CheckDocumentTypeAccessQuery.OfferingMemorandum
                ? relationship.CanAccessOM()
                : relationship.CanAccessDueDiligence()));
    }
}
