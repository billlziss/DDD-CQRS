using ApiKeyService.Application.Mappings;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;

namespace ApiKeyService.Application.Queries.Handlers;

public class GetApiKeysByUserIdQueryHandler
{
    private readonly IApiKeyRepository _repository;

    public GetApiKeysByUserIdQueryHandler(IApiKeyRepository repository)
    {
        _repository = repository;
    }

    public virtual async Task<Result<List<ApiKeyMetadataResponseModel>>> HandleAsync(GetApiKeysByUserIdQuery request, CancellationToken ct)
    {
        var userId = UserId.From(request.UserId);
        var apiKeys = await _repository.GetByUserIdAsync(userId, ct);

        var response = apiKeys.Select(apiKey => apiKey.ToMetadataResponse()).ToList();

        return Result<List<ApiKeyMetadataResponseModel>>.Success(response);
    }
}
