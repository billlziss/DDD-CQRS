using AuthService.Application.Commands;
using AuthService.Domain.ValueObjects;
using FluentValidation;

namespace AuthService.Application.Validators;

/// <summary>
/// Validator for LoginCommand.
/// Uses domain value objects for validation to avoid duplication while providing early feedback.
/// </summary>
public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");

        // Nothing here checks a social provider's token, so the flag proves nothing about the caller.
        RuleFor(x => x.IsSocialLogin)
            .Equal(false).WithMessage("Social sign-in is not supported");

        // Use domain value object validation (defense in depth - domain layer also validates)
        RuleFor(x => x.ApiContext)
            .Must(ApiContext.IsValid)
            .WithMessage("ApiContext must be 'parent', 'child', or 'dashboard'");

        // Use domain value object validation logic (ConfigurationId.From validates > 0)
        RuleFor(x => x.ConfigurationId)
            .Must(id => !id.HasValue || id.Value > 0)
            .WithMessage("ConfigurationId must be greater than 0")
            .When(x => x.ConfigurationId.HasValue);
    }
}

