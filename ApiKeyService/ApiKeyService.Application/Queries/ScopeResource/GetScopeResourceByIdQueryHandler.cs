using ApiKeyService.Application.Mappings;
using ApiKeyService.Application.Models;
using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Application.Queries.ScopeResource;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;

namespace ApiKeyService.Application.Queries.Handlers;

public class GetScopeResourceByIdQueryHandler
{
    private readonly IScopeResourceRepository _repository;

    public GetScopeResourceByIdQueryHandler(IScopeResourceRepository repository)
    {
        _repository = repository;
    }

    public virtual async Task<Result<ScopeResourceResponseModel>> HandleAsync(GetScopeResourceByIdQuery request, CancellationToken ct)
    {
        var resource = await _repository.GetByIdAsync(ScopeResourceId.From(request.Id), ct);

        if (resource == null)
        {
            return Result<ScopeResourceResponseModel>.NotFound(
                $"Scope resource with ID {request.Id} not found");
        }

        var response = resource.ToResponse();

        return Result<ScopeResourceResponseModel>.Success(response);
    }
}
