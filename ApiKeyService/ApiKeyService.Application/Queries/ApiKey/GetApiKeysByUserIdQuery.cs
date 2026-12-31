using ApiKeyService.Application.Models;
using MediatR;

namespace ApiKeyService.Application.Queries;

public record GetApiKeysByUserIdQuery(
    int UserId
) : IRequest<Result<List<ApiKeyMetadataResponseModel>>>;

