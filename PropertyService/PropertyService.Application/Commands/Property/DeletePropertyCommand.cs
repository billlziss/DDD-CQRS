using ZissCorp.Shared.Api;
using FluentValidation;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Command to delete (soft delete) a property.
/// </summary>
public class DeletePropertyCommand
{
    public int PropertyId { get; set; }
}

/// <summary>
/// Validator for DeletePropertyCommand.
/// </summary>
public class DeletePropertyCommandValidator : AbstractValidator<DeletePropertyCommand>
{
    public DeletePropertyCommandValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0).WithMessage("PropertyId must be a valid property ID");
    }
}

/// <summary>
/// Handler for deleting a property.
/// </summary>
public class DeletePropertyCommandHandler
{
    private readonly IValidator<DeletePropertyCommand> _validator;
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<DeletePropertyCommandHandler> _logger;

    public DeletePropertyCommandHandler(
        IValidator<DeletePropertyCommand> validator,
        IPropertyRepository propertyRepository,
        ILogger<DeletePropertyCommandHandler> logger)
    {
        _validator = validator;
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public virtual async Task<Result<bool>> HandleAsync(DeletePropertyCommand request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var propertyId = PropertyId.From(request.PropertyId);
        var property = await _propertyRepository.GetByIdAsync(propertyId, ct);

        if (property == null)
        {
            _logger.LogWarning("Property not found for delete: PropertyId={PropertyId}", request.PropertyId);
            return Result<bool>.NotFound("Property not found");
        }

        await _propertyRepository.DeleteAsync(property, ct);

        _logger.LogInformation("Property deleted: Id={PropertyId}", property.Id.Value);

        return Result<bool>.Success(true);
    }
}
