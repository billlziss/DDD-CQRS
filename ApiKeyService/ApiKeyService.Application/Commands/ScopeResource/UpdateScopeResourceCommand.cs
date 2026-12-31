using MediatR;

namespace ApiKeyService.Application.Commands.ScopeResource;

/// <summary>
/// Command to update a scope resource.
/// Returns Unit per CQRS - use GetScopeResources query for updated data.
/// </summary>
public record UpdateScopeResourceCommand(
    int Id,
    string Name,
    string? Description,
    int DisplayOrder
) : IRequest<Result<Unit>>;
