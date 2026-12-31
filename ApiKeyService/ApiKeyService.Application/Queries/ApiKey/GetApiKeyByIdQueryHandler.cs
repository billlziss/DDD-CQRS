using ApiKeyService.Application.Mappings;
using ApiKeyService.Application.Services;

namespace ApiKeyService.Application.Queries.Handlers;

public class GetApiKeyByIdQueryHandler
{
    private readonly IApiKeyAuthorizationService _authorizationService;

    public GetApiKeyByIdQueryHandler(IApiKeyAuthorizationService authorizationService)
    {
        _authorizationService = authorizationService;
    }

    public virtual async Task<Result<ApiKeyMetadataResponseModel>> HandleAsync(GetApiKeyByIdQuery request, CancellationToken ct)
    {
        var authResult = await _authorizationService.AuthorizeAccessAsync(
            request.ApiKeyId, request.UserId, "view", ct);

        if (!authResult.IsSuccess)
        {
            return Result<ApiKeyMetadataResponseModel>.Failure(authResult.Error!, authResult.ErrorType!.Value);
        }

        var response = authResult.Value!.ToMetadataResponse();
        return Result<ApiKeyMetadataResponseModel>.Success(response);
    }
}
