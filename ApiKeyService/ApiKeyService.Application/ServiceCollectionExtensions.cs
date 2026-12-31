using ApiKeyService.Application.Commands.Handlers;
using ApiKeyService.Application.Events;
using ApiKeyService.Application.Queries.Handlers;
using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Events;
using ApiKeyService.Domain.Interfaces;
using ZissCorp.Shared.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace ApiKeyService.Application;

/// <summary>
/// Marker class for Application assembly. Used for validator registration.
/// </summary>
public class ApplicationAssemblyMarker { }

/// <summary>
/// Extension methods for registering Application layer services.
///
/// This extension method registers all Application layer services with the dependency injection container.
/// Services registered here:
/// - IEndpointScopeMappingService: Service for retrieving required scopes for API endpoints (with caching)
/// - IScopeValidationService: Service for validating scope definitions
/// - Command, query and domain event handlers
///
/// Dependencies:
/// - Requires Domain layer interfaces
/// - Infrastructure services (IApiKeyRepository, etc.) must be registered via AddInfrastructure() first
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Application layer services to the service collection.
    ///
    /// Prerequisites:
    /// - Infrastructure services must be registered via AddInfrastructure() before calling this method
    /// - Domain interfaces are automatically available when Domain project is referenced
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Application services - Transient since they don't need to share state across requests
        services.AddTransient<IApiKeyAuthorizationService, ApiKeyAuthorizationService>();
        services.AddTransient<IApiKeyValidationService, ApiKeyValidationService>();
        services.AddTransient<IEndpointScopeMappingService, EndpointScopeMappingService>();
        services.AddTransient<IScopeValidationService, Services.ScopeValidationService>();

        // Command and query handlers, injected directly into the classes that use them
        services.AddTransient<CreateApiKeyCommandHandler>();
        services.AddTransient<DeleteApiKeyCommandHandler>();
        services.AddTransient<RevokeApiKeyCommandHandler>();
        services.AddTransient<RotateApiKeyCommandHandler>();
        services.AddTransient<CreateEndpointMappingCommandHandler>();
        services.AddTransient<DeleteEndpointMappingCommandHandler>();
        services.AddTransient<UpdateEndpointMappingCommandHandler>();
        services.AddTransient<CreateScopeActionCommandHandler>();
        services.AddTransient<UpdateScopeActionCommandHandler>();
        services.AddTransient<CreateScopeDefinitionCommandHandler>();
        services.AddTransient<CreateScopeResourceCommandHandler>();
        services.AddTransient<UpdateScopeResourceCommandHandler>();
        services.AddTransient<GetApiKeyByIdQueryHandler>();
        services.AddTransient<GetApiKeysByUserIdQueryHandler>();
        services.AddTransient<ValidateApiKeyQueryHandler>();
        services.AddTransient<ValidateRequestQueryHandler>();
        services.AddTransient<GetEndpointMappingsQueryHandler>();
        services.AddTransient<GetScopeActionByIdQueryHandler>();
        services.AddTransient<GetScopeActionsQueryHandler>();
        services.AddTransient<GetScopesQueryHandler>();
        services.AddTransient<GetScopeResourceByIdQueryHandler>();
        services.AddTransient<GetScopeResourcesQueryHandler>();

        // Domain event handlers
        services.AddTransient<IDomainEventHandler<ApiKeyCreatedEvent>, ApiKeyCreatedEventHandler>();
        services.AddTransient<IDomainEventHandler<ApiKeyRevokedEvent>, ApiKeyRevokedEventHandler>();
        services.AddTransient<IDomainEventHandler<ApiKeyRotatedEvent>, ApiKeyRotatedEventHandler>();

        return services;
    }
}

