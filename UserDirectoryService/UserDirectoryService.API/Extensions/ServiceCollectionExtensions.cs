using ZissCorp.Shared.Gateway.Authentication;
using ZissCorp.Shared.Gateway.CorrelationId;
using ZissCorp.Shared.Gateway.Cors;
using Datum.Shared.Api.Errors;
using Microsoft.OpenApi.Models;
using UserDirectoryService.API.Authorization;
using UserDirectoryService.Infrastructure.Context;
using UserDirectoryService.Infrastructure.Extensions;

namespace UserDirectoryService.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUserDirectoryApiLayer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Core infrastructure
        services.AddMemoryCache();
        services.AddCorrelationIdTracking();
        services.AddDatumErrorHandling();
        services.AddUserDirectoryDbContext(configuration);

        services.AddHealthChecks()
            .AddDbContextCheck<UserDirectoryDbContext>("database");

        // Access control
        services.AddDatumAccessPolicies(configuration, DirectoryPolicies.All);

        // Controllers
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });

        // Swagger
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Datum User Directory Service API",
                Version = "v1",
                Description = "Read-only agent directory queries for internal microservice use"
            });
        });

        // CORS
        services.AddGatewayCors(configuration);

        return services;
    }
}
