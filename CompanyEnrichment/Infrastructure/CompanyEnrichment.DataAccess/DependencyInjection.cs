using CompanyEnrichment.DataAccess;
using CompanyEnrichment.DataAccess.Repositories;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyEnrichment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
        }

        services.AddDbContext<CompanyEnrichmentDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<ICompanyReadRepository, CompanyReadRepository>();
        services.AddScoped<IEnrichmentOrchestrator, EnrichmentOrchestrator>();

        return services;
    }
}
