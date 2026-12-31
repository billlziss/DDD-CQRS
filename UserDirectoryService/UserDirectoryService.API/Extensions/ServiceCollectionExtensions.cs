using ZissCorp.Shared.Gateway.Authentication;
using ZissCorp.Shared.Gateway.CorrelationId;
using ZissCorp.Shared.Gateway.Cors;
using ZissCorp.Shared.Api.Errors;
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
        services.AddZissCorpErrorHandling();
        services.AddUserDirectoryDbContext(configuration);

        services.AddHealthChecks()
            .AddDbContextCheck<UserDirectoryDbContext>("database");

        // Access control
        services.AddZissCorpAccessPolicies(configuration, DirectoryPolicies.All);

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
                Title = "ZissCorp User Directory Service API",
                Version = "v1",
                Description = "Read-only agent directory queries for internal microservice use"
            });
        });

        // CORS
        services.AddGatewayCors(configuration);

        return services;
    }
}
