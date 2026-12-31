using CompanyEnrichment.API.Commands;
using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Controllers;
using CompanyEnrichment.API.Models;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CompanyEnrichment.API.Tests;

public class CompaniesControllerTests
{
    private readonly Mock<IMediator> _mediator = new();

    [Theory]
    [InlineData(ResultErrorType.NotFound, typeof(NotFoundObjectResult))]
    [InlineData(ResultErrorType.Conflict, typeof(ConflictObjectResult))]
    public async Task Refresh_MapsFailuresToStatusCodes(ResultErrorType errorType, Type expected)
    {
        _mediator
            .Setup(x => x.Send(It.IsAny<RefreshEnrichmentCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<EnrichmentResultModel>.Failure("nope", errorType));

        var response = await new CompaniesController(_mediator.Object).Refresh(Guid.NewGuid(), CancellationToken.None);

        response.Should().BeOfType(expected);
    }

    [Fact]
    public void EveryRequestHasExactlyOneHandler()
    {
        var types = typeof(CompaniesController).Assembly.GetTypes();
        var requests = types
            .Where(t => !t.IsAbstract)
            .SelectMany(t => t.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequest<>))
                .Select(i => typeof(IRequestHandler<,>).MakeGenericType(t, i.GetGenericArguments()[0])))
            .ToList();

        requests.Should().NotBeEmpty();
        requests.Should().OnlyContain(handler => types.Count(t => !t.IsAbstract && handler.IsAssignableFrom(t)) == 1);
    }
}
