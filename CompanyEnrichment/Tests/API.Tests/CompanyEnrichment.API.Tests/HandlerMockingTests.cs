using CompanyEnrichment.API.Commands;
using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.Domain.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace CompanyEnrichment.API.Tests;

public class HandlerMockingTests
{
    [Fact]
    public async Task CreateCompanyCommandHandler_CanBeMocked()
    {
        var expected = Result<CompanyModel>.Conflict("already exists");
        var handler = new Mock<CreateCompanyCommandHandler>(
            Mock.Of<ICompanyRepository>(),
            Mock.Of<IEnrichmentOrchestrator>(),
            Mock.Of<ILogger<CreateCompanyCommandHandler>>());
        handler
            .Setup(x => x.Handle(It.IsAny<CreateCompanyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var result = await handler.Object.Handle(new CreateCompanyCommand("Contoso", null, false), CancellationToken.None);

        result.Should().BeSameAs(expected);
    }
}
