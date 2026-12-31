using MediatR;

namespace ApiKeyService.Application.Commands;

public record DeleteEndpointMappingCommand(
    int MappingId
) : IRequest<Result<Unit>>;

