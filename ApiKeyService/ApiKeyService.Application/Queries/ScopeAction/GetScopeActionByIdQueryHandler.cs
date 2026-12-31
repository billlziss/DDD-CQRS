using ApiKeyService.Application.Mappings;
using ApiKeyService.Application.Models;
using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Application.Queries.ScopeAction;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;

namespace ApiKeyService.Application.Queries.Handlers;

public class GetScopeActionByIdQueryHandler
{
    private readonly IScopeActionRepository _repository;

    public GetScopeActionByIdQueryHandler(IScopeActionRepository repository)
    {
        _repository = repository;
    }

    public virtual async Task<Result<ScopeActionResponseModel>> HandleAsync(GetScopeActionByIdQuery request, CancellationToken ct)
    {
        var action = await _repository.GetByIdAsync(ScopeActionId.From(request.Id), ct);

        if (action == null)
        {
            return Result<ScopeActionResponseModel>.NotFound(
                $"Scope action with ID {request.Id} not found");
        }

        var response = action.ToResponse();

        return Result<ScopeActionResponseModel>.Success(response);
    }
}
