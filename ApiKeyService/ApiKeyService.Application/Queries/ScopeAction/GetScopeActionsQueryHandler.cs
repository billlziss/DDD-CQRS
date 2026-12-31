using ApiKeyService.Application.Mappings;
using ApiKeyService.Application.Models;
using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Application.Queries.ScopeAction;
using ApiKeyService.Domain.Interfaces;

namespace ApiKeyService.Application.Queries.Handlers;

public class GetScopeActionsQueryHandler
{
    private readonly IScopeActionRepository _repository;

    public GetScopeActionsQueryHandler(IScopeActionRepository repository)
    {
        _repository = repository;
    }

    public virtual async Task<Result<List<ScopeActionResponseModel>>> HandleAsync(GetScopeActionsQuery request, CancellationToken ct)
    {
        var actions = request.ActiveOnly
            ? await _repository.GetActiveAsync(ct)
            : await _repository.GetAllAsync(ct);

        var response = actions.Select(a => a.ToResponse()).ToList();

        return Result<List<ScopeActionResponseModel>>.Success(response);
    }
}
