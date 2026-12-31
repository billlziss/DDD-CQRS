using DocumentService.API.Controllers;
using DocumentService.API.Extensions;
using DocumentService.Application.Commands.Agreement;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DocumentService.Tests.API;

public class ServiceRegistrationTests
{
    public static TheoryData<Type> Controllers()
    {
        var data = new TheoryData<Type>();
        foreach (var type in typeof(DocumentVaultController).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(ControllerBase))))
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
            ["Microservices:AuthService:BaseUrl"] = "http://unused",
            ["OpenAI:ApiKey"] = "unused"
        });
        builder.Services.AddDocumentApiLayer(builder.Configuration);
        using var services = builder.Services.BuildServiceProvider();
        using var scope = services.CreateScope();

        ActivatorUtilities.CreateInstance(scope.ServiceProvider, controller).Should().NotBeNull();
    }

    [Fact]
    public void EveryValidator_IsUsedByAHandler()
    {
        var types = typeof(SignAgreementCommandHandler).Assembly.GetTypes();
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
