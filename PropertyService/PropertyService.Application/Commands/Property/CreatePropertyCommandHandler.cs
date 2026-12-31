using ZissCorp.Shared.Api;
using PropertyService.Application.Models;
using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Handler for creating a new property.
/// </summary>
public class CreatePropertyCommandHandler
{
    private readonly IValidator<CreatePropertyCommand> _validator;
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<CreatePropertyCommandHandler> _logger;

    public CreatePropertyCommandHandler(
        IValidator<CreatePropertyCommand> validator,
        IPropertyRepository propertyRepository,
        ILogger<CreatePropertyCommandHandler> logger)
    {
        _validator = validator;
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public virtual async Task<Result<PropertyResponseModel>> HandleAsync(CreatePropertyCommand request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var property = Domain.Entities.Property.Create(
            request.Name,
            request.CreatedBy,
            request.ConfigurationId);

        if (!string.IsNullOrWhiteSpace(request.Title) || !string.IsNullOrWhiteSpace(request.MetaDescription))
        {
            property.UpdateBasicInfo(
                title: request.Title,
                metaDescription: request.MetaDescription,
                updatedBy: request.CreatedBy);
        }

        await _propertyRepository.AddAsync(property, ct);

        _logger.LogInformation("Property created: Id={PropertyId}, Name={Name}",
            property.Id.Value, property.Name);

        var response = new PropertyResponseModel
        {
            Id = property.Id.Value,
            Name = property.Name,
            Title = property.Title,
            MetaDescription = property.MetaDescription,
            ConfigurationId = property.ConfigurationId,
            CreatedAt = property.CreatedAt
        };

        return Result<PropertyResponseModel>.Success(response);
    }
}
