using ZissCorp.Shared.Api;
using ZissCorp.Shared.Gateway.Authentication;
using ZissCorp.Shared.Gateway.Configuration;
using ZissCorp.Shared.Gateway.CorrelationId;
using ZissCorp.Shared.Gateway.Cors;
using ZissCorp.Shared.Api.Errors;
using ZissCorp.Shared.Api.Filters;
using ZissCorp.Shared.Domain;
using ZissCorp.Shared.Infrastructure;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using PropertyService.API.Authorization;
using PropertyService.Application.Commands.Index;
using PropertyService.Application.Commands.Property;
using PropertyService.Application.Queries.Agent;
using PropertyService.Application.Queries.Property;
using PropertyService.Application.Queries.PropertyPrivacyAccess;
using PropertyService.Application.Queries.UserAccess;
using PropertyService.Infrastructure.Context;
using PropertyService.Infrastructure.Extensions;

namespace PropertyService.API.Extensions;

/// <summary>
/// Extension methods for configuring PropertyService API services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds all PropertyService API layer services.
    /// </summary>
    public static IServiceCollection AddPropertyApiLayer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Core infrastructure
        services.AddMemoryCache();
        services.AddCorrelationIdTracking();
        services.AddZissCorpErrorHandling();
        services.AddPropertyServiceDbContext(configuration);
        services.AddPropertyRepositories();
        services.AddPropertyApplicationServices(configuration);
        services.AddAzureSearchIndexService();

        // Domain event dispatcher
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        // Authentication and Authorization
        services.AddZissCorpAuthentication(configuration);
        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole("Admin"));

            var schemes = new List<string> { JwtBearerAuthenticationOptions.DefaultScheme };
            if (!string.IsNullOrEmpty(configuration["Microservices:ApiKeyService:BaseUrl"] ?? configuration["ApiKeyService:BaseUrl"]))
                schemes.Add(ApiKeyAuthenticationOptions.DefaultScheme);

            options.AddPolicy(PropertyPolicies.WriteSearchIndex, policy => policy
                .AddAuthenticationSchemes(schemes.ToArray())
                .RequireAuthenticatedUser()
                .RequireAssertion(context => PropertyPolicies.SearchIndexAccess.IsSatisfiedBy(context.User)));
        });

        // Application services
        services.AddPropertyHandlers();
        services.AddHttpContextAccessor();

        // API infrastructure
        services.AddTransient<ZissCorp.Shared.Api.Health.AuthServiceHealthCheck>();
        services.AddHealthChecks()
            .AddDbContextCheck<PropertyServiceDbContext>("database")
            .AddCheck<ZissCorp.Shared.Api.Health.AuthServiceHealthCheck>(
                "authservice-dependency",
                failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Degraded,
                tags: new[] { "dependencies" });
        services.AddControllers(options => options.Filters.Add<RequestLoggingFilter>())
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });
        services.AddPropertySwagger();
        services.AddGatewayCors(configuration);

        return services;
    }

    /// <summary>
    /// Adds the command and query handlers, which are injected directly into the classes that use them, and their validators.
    /// </summary>
    public static IServiceCollection AddPropertyHandlers(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<AddFavoriteCommand>();

        services.AddTransient<UploadPropertiesIndexCommandHandler>();
        services.AddTransient<UploadUsersIndexCommandHandler>();
        services.AddTransient<AddFavoriteCommandHandler>();
        services.AddTransient<AddPressReleaseHistoryCommandHandler>();
        services.AddTransient<ContactPropertyCommandHandler>();
        services.AddTransient<CreatePropertyCommandHandler>();
        services.AddTransient<DeletePropertyCommandHandler>();
        services.AddTransient<RecordPageViewCommandHandler>();
        services.AddTransient<RemoveFavoriteCommandHandler>();
        services.AddTransient<RequestInquireCommandHandler>();
        services.AddTransient<SharePropertyCommandHandler>();
        services.AddTransient<TourSharingPropertyCommandHandler>();
        services.AddTransient<UpdatePropertyCommandHandler>();
        services.AddTransient<GetAgentByUsernameQueryHandler>();
        services.AddTransient<GetAgentsChildSiteQueryHandler>();
        services.AddTransient<GetAgentsQueryHandler>();
        services.AddTransient<GetFavoritePropertiesQueryHandler>();
        services.AddTransient<GetFeaturedListingsQueryHandler>();
        services.AddTransient<GetPropertyByGuidQueryHandler>();
        services.AddTransient<GetPropertyHighlightsQueryHandler>();
        services.AddTransient<GetPropertyPreviewQueryHandler>();
        services.AddTransient<GetPropertyQueryHandler>();
        services.AddTransient<GetTotalByFilterQueryHandler>();
        services.AddTransient<SearchPropertiesQueryHandler>();
        services.AddTransient<CheckPropertyPrivacyAccessQueryHandler>();
        services.AddTransient<CheckUserPageAccessQueryHandler>();

        return services;
    }

    /// <summary>
    /// Adds Swagger/OpenAPI documentation with JWT Bearer security.
    /// </summary>
    public static IServiceCollection AddPropertySwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "ZissCorp Property Service API",
                Version = "v1",
                Description = "Property and Agent management service for ZissCorp APIs"
            });

            // Resolve conflicting actions (same method/path combination)
            // Prefers the first action when conflicts occur
            options.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }
}

