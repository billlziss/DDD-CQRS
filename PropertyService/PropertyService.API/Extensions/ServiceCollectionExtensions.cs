using Datum.Shared.Api;
using Datum.Shared.Api.Authentication;
using Datum.Shared.Api.Configuration;
using Datum.Shared.Api.CorrelationId;
using Datum.Shared.Api.Errors;
using Datum.Shared.Api.Filters;
using Datum.Shared.Domain;
using Datum.Shared.Infrastructure;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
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
        services.AddDatumErrorHandling();
        services.AddPropertyServiceDbContext(configuration);
        services.AddPropertyRepositories();
        services.AddPropertyApplicationServices(configuration);
        services.AddAzureSearchIndexService();

        // Domain event dispatcher
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        // Authentication and Authorization
        services.AddDatumAuthentication(configuration);
        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole("Admin"));
        });

        // Application services
        services.AddPropertyHandlers();
        services.AddHttpContextAccessor();

        // API infrastructure
        services.AddTransient<Datum.Shared.Api.Health.AuthServiceHealthCheck>();
        services.AddHealthChecks()
            .AddDbContextCheck<PropertyServiceDbContext>("database")
            .AddCheck<Datum.Shared.Api.Health.AuthServiceHealthCheck>(
                "authservice-dependency",
                failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Degraded,
                tags: new[] { "dependencies" });
        services.AddControllers(options => options.Filters.Add<RequestLoggingFilter>())
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });
        services.AddPropertySwagger();
        services.AddPropertyCors(configuration);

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
                Title = "Datum Property Service API",
                Version = "v1",
                Description = "Property and Agent management service for Datum APIs"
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

    /// <summary>
    /// Adds CORS policy for Datum APIs.
    /// </summary>
    public static IServiceCollection AddPropertyCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowDatumApis", policy =>
            {
                var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
                if (allowedOrigins != null && allowedOrigins.Length > 0)
                {
                    policy.WithOrigins(allowedOrigins)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                }
            });
        });

        return services;
    }
}

