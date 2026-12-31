using ApiKeyService.Application.Mappings;
using ApiKeyService.Application.Models;
using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Application.Queries.ScopeResource;
using ApiKeyService.Domain.Interfaces;

namespace ApiKeyService.Application.Queries.Handlers;

public class GetScopeResourcesQueryHandler
{
    private readonly IScopeResourceRepository _repository;

    public GetScopeResourcesQueryHandler(IScopeResourceRepository repository)
    {
        _repository = repository;
    }

    public virtual async Task<Result<List<ScopeResourceResponseModel>>> HandleAsync(GetScopeResourcesQuery request, CancellationToken ct)
    {
        var resources = request.ActiveOnly
            ? await _repository.GetActiveAsync(ct)
            : await _repository.GetAllAsync(ct);

        var response = resources.Select(r => r.ToResponse()).ToList();

        return Result<List<ScopeResourceResponseModel>>.Success(response);
    }
}
