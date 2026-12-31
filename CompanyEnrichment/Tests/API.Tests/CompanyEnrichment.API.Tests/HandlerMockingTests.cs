using CompanyEnrichment.API.Commands;
using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using FluentAssertions;
using Moq;

namespace CompanyEnrichment.API.Tests;

public class HandlerMockingTests
{
    [Fact]
    public async Task CreateCompanyCommandHandler_CanBeMocked()
    {
        var expected = Result<CompanyModel>.Conflict("already exists");
        var handler = HandlerMock.Of<CreateCompanyCommandHandler>();
        handler
            .Setup(x => x.HandleAsync(It.IsAny<CreateCompanyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var result = await handler.Object.HandleAsync(new CreateCompanyCommand("Contoso", null, false), CancellationToken.None);

        result.Should().BeSameAs(expected);
    }
}
