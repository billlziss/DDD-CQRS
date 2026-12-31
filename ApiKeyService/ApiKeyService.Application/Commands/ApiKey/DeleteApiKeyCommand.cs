
namespace ApiKeyService.Application.Commands;

public record DeleteApiKeyCommand(
    int ApiKeyId,
    int UserId
);

