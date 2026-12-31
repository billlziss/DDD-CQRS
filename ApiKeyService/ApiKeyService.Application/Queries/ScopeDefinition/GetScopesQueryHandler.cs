using ApiKeyService.Application.Mappings;
using ApiKeyService.Domain.Interfaces;

namespace ApiKeyService.Application.Queries.Handlers;

public class GetScopesQueryHandler
{
    private readonly IScopeDefinitionRepository _repository;

    public GetScopesQueryHandler(IScopeDefinitionRepository repository)
    {
        _repository = repository;
    }

    public virtual async Task<Result<List<ScopeDefinitionResponseModel>>> HandleAsync(GetScopesQuery request, CancellationToken ct)
    {
        var scopes = await _repository.GetActiveAsync(ct);

        var response = scopes.Select(s => s.ToResponse()).ToList();

        return Result<List<ScopeDefinitionResponseModel>>.Success(response);
    }
}
