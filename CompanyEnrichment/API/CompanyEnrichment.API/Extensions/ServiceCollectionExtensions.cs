using CompanyEnrichment.API.Commands;
using CompanyEnrichment.API.Queries;
using FluentValidation;

namespace CompanyEnrichment.API.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the command and query handlers, which are injected directly into the classes that use them, and their validators.
    /// </summary>
    public static IServiceCollection AddCompanyHandlers(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateCompanyCommandValidator>();

        services.AddTransient<CreateCompanyCommandHandler>();
        services.AddTransient<EnrichCompanyCommandHandler>();
        services.AddTransient<RefreshEnrichmentCommandHandler>();
        services.AddTransient<BulkEnrichCommandHandler>();
        services.AddTransient<GetCompanyByIdQueryHandler>();
        services.AddTransient<GetCompanyByDomainQueryHandler>();
        services.AddTransient<SearchCompaniesQueryHandler>();

        return services;
    }
}
