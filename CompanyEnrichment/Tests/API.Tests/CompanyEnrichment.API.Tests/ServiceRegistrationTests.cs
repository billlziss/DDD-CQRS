using CompanyEnrichment.API.Commands;
using CompanyEnrichment.API.Controllers;
using CompanyEnrichment.API.Extensions;
using CompanyEnrichment.Infrastructure;
using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CompanyEnrichment.API.Tests;

public class ServiceRegistrationTests
{
    [Fact]
    public void CompaniesController_CanBeCreated()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:DefaultConnection"] = "Server=unused;Database=unused" })
            .Build();
        using var services = new ServiceCollection()
            .AddLogging()
            .AddCompanyHandlers()
            .AddInfrastructure(configuration)
            .BuildServiceProvider();
        using var scope = services.CreateScope();

        ActivatorUtilities.CreateInstance<CompaniesController>(scope.ServiceProvider).Should().NotBeNull();
    }

    [Fact]
    public void EveryValidator_IsUsedByAHandler()
    {
        var types = typeof(CreateCompanyCommandHandler).Assembly.GetTypes();
        var validated = types
            .Where(t => t.BaseType is { IsGenericType: true } b && b.GetGenericTypeDefinition() == typeof(AbstractValidator<>))
            .Select(t => typeof(IValidator<>).MakeGenericType(t.BaseType!.GetGenericArguments()));
        var injected = types
            .Where(t => t.Name.EndsWith("Handler"))
            .SelectMany(t => t.GetConstructors())
            .SelectMany(c => c.GetParameters())
            .Select(p => p.ParameterType);

        validated.Should().NotBeEmpty().And.BeSubsetOf(injected);
    }
}
