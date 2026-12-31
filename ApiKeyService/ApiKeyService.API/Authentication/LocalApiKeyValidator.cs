using ApiKeyService.Application.Queries;
using ApiKeyService.Application.Queries.Handlers;
using ZissCorp.Shared.Gateway.Authentication;

namespace ApiKeyService.API.Authentication;

/// <summary>
/// Validates API keys against the local database.
/// Use this implementation in ApiKeyService where API keys are stored locally.
/// </summary>
public class LocalApiKeyValidator : IApiKeyValidator
{
    private readonly ValidateApiKeyQueryHandler _validateApiKey;

    public LocalApiKeyValidator(ValidateApiKeyQueryHandler validateApiKey)
    {
        _validateApiKey = validateApiKey;
    }

    public async Task<ApiKeyValidationResult> ValidateAsync(string apiKey, CancellationToken cancellationToken = default)
    {
        var query = new ValidateApiKeyQuery(apiKey);
        var result = await _validateApiKey.HandleAsync(query, cancellationToken);

        if (!result.IsSuccess || result.Value == null)
        {
            return ApiKeyValidationResult.Failed(result.Error ?? "Invalid API key");
        }

        var validationResult = result.Value;

        if (!validationResult.IsValid)
        {
            return ApiKeyValidationResult.Failed(validationResult.ErrorMessage ?? "Invalid API key");
        }

        return ApiKeyValidationResult.Success(
            validationResult.UserId,
            validationResult.ApiKeyId.ToString(),
            validationResult.Scopes);
    }
}
