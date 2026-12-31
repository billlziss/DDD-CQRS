using Datum.Shared.Api.Authentication;
using Datum.Shared.Api.CorrelationId;
using Datum.Shared.Api.Errors;
using Datum.Shared.Api.Filters;
using Datum.Shared.Domain;
using Datum.Shared.Infrastructure;
using DocumentService.Application.Commands.Agreement;
using DocumentService.Application.Commands.Document;
using DocumentService.Application.Commands.Maintenance;
using DocumentService.Application.Commands.PdfExtraction;
using DocumentService.Application.Queries.Agreement;
using DocumentService.Application.Queries.Blob;
using DocumentService.Application.Queries.Document;
using DocumentService.Infrastructure.Context;
using DocumentService.Infrastructure.Extensions;
using FluentValidation;
using Microsoft.OpenApi.Models;

namespace DocumentService.API.Extensions;

/// <summary>
/// Extension methods for configuring DocumentService API services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds all DocumentService API layer services.
    /// </summary>
    public static IServiceCollection AddDocumentApiLayer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Core infrastructure
        services.AddMemoryCache();
        services.AddCorrelationIdTracking();
        services.AddDatumErrorHandling();
        services.AddDocumentServiceDbContext(configuration);
        services.AddDocumentRepositories();
        services.AddDocumentServices(configuration);

        // Domain event dispatcher
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        // Authentication and Authorization via AuthService /validate endpoint
        services.AddDatumAuthentication(configuration);
        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole("Admin"));
        });

        // Application services
        services.AddDocumentHandlers();
        services.AddHttpContextAccessor();

        // API infrastructure
        services.AddHealthChecks()
            .AddDbContextCheck<DocumentServiceDbContext>("database");
        services.AddControllers(options => options.Filters.Add<RequestLoggingFilter>())
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });
        services.AddDocumentSwagger();
        services.AddDocumentCors(configuration);

        return services;
    }

    /// <summary>
    /// Adds the command and query handlers, which are injected directly into the classes that use them, and their validators.
    /// </summary>
    public static IServiceCollection AddDocumentHandlers(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<SignAgreementCommand>();

        services.AddTransient<ApproveDDAccessCommandHandler>();
        services.AddTransient<ApproveOMAccessCommandHandler>();
        services.AddTransient<DownloadExistingCACommandHandler>();
        services.AddTransient<RequestDDAccessCommandHandler>();
        services.AddTransient<RequestOMAccessCommandHandler>();
        services.AddTransient<SignAgreementCommandHandler>();
        services.AddTransient<GenerateZipWithDocumentsCommandHandler>();
        services.AddTransient<RemoveZipFileCommandHandler>();
        services.AddTransient<TrackDocumentDownloadCommandHandler>();
        services.AddTransient<CleanupTempFilesCommandHandler>();
        services.AddTransient<ExtractPropertyDataCommandHandler>();
        services.AddTransient<GetAccessRequestsQueryHandler>();
        services.AddTransient<GetAgreementQueryHandler>();
        services.AddTransient<ValidateAgreementBlobsQueryHandler>();
        services.AddTransient<CheckDocumentTypeAccessQueryHandler>();
        services.AddTransient<CheckNdaStatusQueryHandler>();
        services.AddTransient<GetDocumentDownloadsQueryHandler>();
        services.AddTransient<GetDocumentVaultStructureQueryHandler>();
        services.AddTransient<GetUserAccessStatusQueryHandler>();

        return services;
    }

    /// <summary>
    /// Adds Swagger/OpenAPI documentation with JWT Bearer security.
    /// </summary>
    public static IServiceCollection AddDocumentSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Datum Document Service API",
                Version = "v1",
                Description = "Document vault and agreement management service for Datum APIs"
            });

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
    public static IServiceCollection AddDocumentCors(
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
