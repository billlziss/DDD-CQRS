using FluentValidation;
using PropertyService.Application.Models;
using ZissCorp.Shared.Api;

namespace PropertyService.Application.Queries.Agent;

/// <summary>
/// Query to get an agent by username.
/// </summary>
public class GetAgentByUsernameQuery
{
    public string Username { get; set; } = string.Empty;
    public int ConfigurationId { get; set; }
}

public class GetAgentByUsernameQueryValidator : AbstractValidator<GetAgentByUsernameQuery>
{
    public GetAgentByUsernameQueryValidator()
    {
        RuleFor(x => x.Username).NotEmpty().WithMessage("Username is required");
    }
}

