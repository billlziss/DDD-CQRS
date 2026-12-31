using ApiKeyService.Application.Models;
using MediatR;

namespace ApiKeyService.Application.Queries;

public record ValidateRequestQuery(
    string ApiKey,
    string HttpMethod,
    string Route
) : IRequest<Result<AuthValidationResponseModel>>;

