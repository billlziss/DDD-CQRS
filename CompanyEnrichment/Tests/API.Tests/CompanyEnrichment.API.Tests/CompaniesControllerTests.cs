using CompanyEnrichment.API.Commands;
using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Controllers;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.API.Queries;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CompanyEnrichment.API.Tests;

public class CompaniesControllerTests
{
    private readonly Mock<RefreshEnrichmentCommandHandler> _refresh = HandlerMock.Of<RefreshEnrichmentCommandHandler>();

    [Theory]
    [InlineData(ResultErrorType.NotFound, typeof(NotFoundObjectResult))]
    [InlineData(ResultErrorType.Conflict, typeof(ConflictObjectResult))]
    public async Task Refresh_MapsFailuresToStatusCodes(ResultErrorType errorType, Type expected)
    {
        _refresh
            .Setup(x => x.HandleAsync(It.IsAny<RefreshEnrichmentCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<EnrichmentResultModel>.Failure("nope", errorType));

        var controller = new CompaniesController(
            HandlerMock.Of<GetCompanyByIdQueryHandler>().Object,
            HandlerMock.Of<GetCompanyByDomainQueryHandler>().Object,
            HandlerMock.Of<SearchCompaniesQueryHandler>().Object,
            HandlerMock.Of<CreateCompanyCommandHandler>().Object,
            HandlerMock.Of<EnrichCompanyCommandHandler>().Object,
            _refresh.Object,
            HandlerMock.Of<BulkEnrichCommandHandler>().Object);

        var response = await controller.Refresh(Guid.NewGuid(), CancellationToken.None);

        response.Should().BeOfType(expected);
    }
}
