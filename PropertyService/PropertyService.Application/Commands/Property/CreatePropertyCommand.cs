using ZissCorp.Shared.Api;
using PropertyService.Application.Models;
using FluentValidation;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Command to create a new property.
/// </summary>
public class CreatePropertyCommand
{
    public string Name { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? MetaDescription { get; set; }
    public int CreatedBy { get; set; }
    public int? ConfigurationId { get; set; }
}

/// <summary>
/// Validator for CreatePropertyCommand.
/// </summary>
public class CreatePropertyCommandValidator : AbstractValidator<CreatePropertyCommand>
{
    public CreatePropertyCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Property name is required")
            .MaximumLength(200).WithMessage("Property name cannot exceed 200 characters");

        RuleFor(x => x.CreatedBy)
            .GreaterThan(0).WithMessage("CreatedBy must be a valid user ID");

        RuleFor(x => x.Title).MaximumLength(500);
        RuleFor(x => x.MetaDescription).MaximumLength(500);
    }
}
