using FluentValidation;
using PropertyService.Application.Models.PropertyPrivacyAccess;
using ZissCorp.Shared.Api;

namespace PropertyService.Application.Queries.PropertyPrivacyAccess;

/// <summary>
/// Query to check user's access to property based on privacy level.
/// Implements logic from PdpPrivacyLevelController.checkUserPageAccessData.
/// </summary>
public class CheckPropertyPrivacyAccessQuery
{
    public int? UserId { get; set; }
    public string? Email { get; set; }
    public int? IndustryRoleId { get; set; }
    public int PropertyId { get; set; }
    public int ConfigurationId { get; set; }
    public bool IsRequest { get; set; }
    public string? UserIp { get; set; }
}

public class CheckPropertyPrivacyAccessQueryValidator : AbstractValidator<CheckPropertyPrivacyAccessQuery>
{
    public CheckPropertyPrivacyAccessQueryValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0).WithMessage("PropertyId must be greater than 0");
        RuleFor(x => x.ConfigurationId).GreaterThan(0).WithMessage("ConfigurationId must be greater than 0");
    }
}
