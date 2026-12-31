using MediatR;

namespace ApiKeyService.Application.Commands;

public record RevokeApiKeyCommand(
    int ApiKeyId,
    int UserId,
    string RevokedBy
) : IRequest<Result<Unit>>;

