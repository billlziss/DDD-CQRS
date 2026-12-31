using ApiKeyService.Application.Services;
using FluentValidation;

namespace ApiKeyService.Application.Queries.Handlers;

public class ValidateApiKeyQueryHandler
{
    private readonly IValidator<ValidateApiKeyQuery> _validator;
    private readonly IApiKeyValidationService _validationService;

    public ValidateApiKeyQueryHandler(IValidator<ValidateApiKeyQuery> validator, IApiKeyValidationService validationService)
    {
        _validator = validator;
        _validationService = validationService;
    }

    public virtual async Task<Result<ApiKeyValidationResponseModel>> HandleAsync(ValidateApiKeyQuery request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var result = await _validationService.ValidateAsync(request.PlaintextKey, ct);

        if (!result.IsSuccess)
        {
            return Result<ApiKeyValidationResponseModel>.Failure(result.Error!, result.ErrorType ?? ResultErrorType.Validation);
        }

        var validation = result.Value!;
        return Result<ApiKeyValidationResponseModel>.Success(new ApiKeyValidationResponseModel(
            IsValid: validation.IsValid,
            UserId: validation.UserId,
            ApiKeyId: validation.ApiKeyId,
            Scopes: validation.Scopes ?? new List<string>(),
            ErrorMessage: null
        ));
    }
}
