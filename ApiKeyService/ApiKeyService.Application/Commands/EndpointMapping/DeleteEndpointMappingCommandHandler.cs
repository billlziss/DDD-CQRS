using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using ZissCorp.Shared.Domain;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Commands.Handlers;

public class DeleteEndpointMappingCommandHandler
{
    private readonly IEndpointScopeMappingRepository _repository;
    private readonly ISaveChanges _saveChanges;
    private readonly ILogger<DeleteEndpointMappingCommandHandler> _logger;

    public DeleteEndpointMappingCommandHandler(
        IEndpointScopeMappingRepository repository,
        ISaveChanges saveChanges,
        ILogger<DeleteEndpointMappingCommandHandler> logger)
    {
        _repository = repository;
        _saveChanges = saveChanges;
        _logger = logger;
    }

    public virtual async Task<Result<Unit>> HandleAsync(DeleteEndpointMappingCommand request, CancellationToken ct)
    {
        var mappingId = EndpointMappingId.From(request.MappingId);
        var mapping = await _repository.GetByIdAsync(mappingId, ct);

        if (mapping == null)
        {
            return Result<Unit>.NotFound($"Endpoint mapping with ID {request.MappingId} does not exist");
        }

        await _repository.DeleteAsync(mapping, ct);
        await _saveChanges.SaveChangesAsync(ct);

        _logger.LogInformation("Endpoint mapping deleted: {MappingId}", request.MappingId);

        return Result<Unit>.Success(Unit.Value);
    }
}
