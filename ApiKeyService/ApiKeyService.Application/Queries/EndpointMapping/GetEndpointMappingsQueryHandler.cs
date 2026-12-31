using ApiKeyService.Application.Mappings;
using ApiKeyService.Domain.Interfaces;

namespace ApiKeyService.Application.Queries.Handlers;

public class GetEndpointMappingsQueryHandler
{
    private readonly IEndpointScopeMappingRepository _repository;

    public GetEndpointMappingsQueryHandler(IEndpointScopeMappingRepository repository)
    {
        _repository = repository;
    }

    public virtual async Task<Result<List<EndpointMappingResponseModel>>> HandleAsync(GetEndpointMappingsQuery request, CancellationToken ct)
    {
        var mappings = await _repository.GetActiveAsync(ct);

        var response = mappings.Select(m => m.ToResponse()).ToList();

        return Result<List<EndpointMappingResponseModel>>.Success(response);
    }
}
