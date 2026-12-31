using AuthService.API.Controllers;
using AuthService.API.Extensions;
using AuthService.Application.Commands.Handlers;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AuthService.Tests.API;

public class ServiceRegistrationTests
{
    public static TheoryData<Type> Controllers()
    {
        var data = new TheoryData<Type>();
        foreach (var type in typeof(AuthController).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(ControllerBase))))
            data.Add(type);
        return data;
    }

    [Theory]
    [MemberData(nameof(Controllers))]
    public void EveryController_CanBeCreated(Type controller)
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Server=unused;Database=unused",
            ["Jwt:Key"] = new string('k', 32),
            ["Jwt:Issuer"] = "unused",
            ["Jwt:Audience"] = "unused"
        });
        builder.Services.AddAuthApiLayer(builder.Configuration);
        using var services = builder.Services.BuildServiceProvider();
        using var scope = services.CreateScope();

        ActivatorUtilities.CreateInstance(scope.ServiceProvider, controller).Should().NotBeNull();
    }

    [Fact]
    public void EveryValidator_IsUsedByAHandler()
    {
        var types = typeof(LoginCommandHandler).Assembly.GetTypes();
        var validated = types
            .Where(t => t.BaseType is { IsGenericType: true } b && b.GetGenericTypeDefinition() == typeof(AbstractValidator<>))
            .Select(t => typeof(IValidator<>).MakeGenericType(t.BaseType!.GetGenericArguments()))
            .Distinct();
        var injected = types
            .Where(t => t.Name.EndsWith("Handler"))
            .SelectMany(t => t.GetConstructors())
            .SelectMany(c => c.GetParameters())
            .Select(p => p.ParameterType);

        validated.Should().NotBeEmpty().And.BeSubsetOf(injected);
    }
}
