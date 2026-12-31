using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using FluentValidation;

namespace CompanyEnrichment.API.Commands;

public record CreateCompanyCommand(
    string Name, string? Domain, bool EnrichImmediately = true);
