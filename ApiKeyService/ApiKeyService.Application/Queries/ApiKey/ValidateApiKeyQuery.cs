using ApiKeyService.Application.Models;
using MediatR;

namespace ApiKeyService.Application.Queries;

public record ValidateApiKeyQuery(
    string PlaintextKey
) : IRequest<Result<ApiKeyValidationResponseModel>>;

