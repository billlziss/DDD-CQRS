using ApiKeyService.API.Controllers;
using ApiKeyService.API.Extensions;
using ApiKeyService.Application;
using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Events;
using ApiKeyService.Domain.ValueObjects;
using ZissCorp.Shared.Domain;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;
using ZissCorp.Shared.Gateway.Authentication;

namespace ApiKeyService.Test.API;

public class ServiceRegistrationTests
{
    private static readonly Type[] ApplicationTypes = typeof(ApplicationAssemblyMarker).Assembly.GetTypes();

    public static TheoryData<Type> Controllers()
    {
        var data = new TheoryData<Type>();
        foreach (var type in typeof(ApiKeysController).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(ControllerBase))))
            data.Add(type);
        return data;
    }

    [Theory]
    [MemberData(nameof(Controllers))]
    public void EveryController_CanBeCreated(Type controller)
    {
        using var services = BuildServices();
        using var scope = services.CreateScope();

        ActivatorUtilities.CreateInstance(scope.ServiceProvider, controller).Should().NotBeNull();
    }

    [Fact]
    public void ApiKeyValidator_CanBeCreated()
    {
        using var services = BuildServices();
        using var scope = services.CreateScope();

        scope.ServiceProvider.GetRequiredService<IApiKeyValidator>().Should().NotBeNull();
    }

    [Fact]
    public void EveryValidator_IsUsedByAHandler()
    {
        var validated = ApplicationTypes
            .SelectMany(t => t.GetInterfaces())
            .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>))
            .Distinct();
        var injected = ApplicationTypes
            .Where(t => t.Name.EndsWith("Handler"))
            .SelectMany(t => t.GetConstructors())
            .SelectMany(c => c.GetParameters())
            .Select(p => p.ParameterType);

        validated.Should().NotBeEmpty().And.BeSubsetOf(injected);
    }

    [Fact]
    public async Task RevokedEvent_ClearsTheValidationCache()
    {
        var cache = new Mock<IApiKeyValidationCache>();
        using var services = BuildServices(s => s.AddSingleton(cache.Object));
        using var scope = services.CreateScope();

        await scope.ServiceProvider.GetRequiredService<IDomainEventDispatcher>()
            .DispatchAsync(new IDomainEvent[] { new ApiKeyRevokedEvent(ApiKeyId.From(7), UserId.From(1), "tester") });

        cache.Verify(x => x.InvalidateByApiKeyId(7), Times.Once);
    }

    private static ServiceProvider BuildServices(Action<IServiceCollection>? configure = null)
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Server=unused;Database=unused",
            ["Authentication:ApiKeySalt"] = "a-test-salt-that-is-long-enough-for-validation",
        });
        builder.Services.AddApiLayer(builder.Configuration);
        configure?.Invoke(builder.Services);
        return builder.Services.BuildServiceProvider();
    }
}
