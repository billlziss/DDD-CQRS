using System.Text.Json;
using CompanyEnrichment.API.Middleware;
using CompanyEnrichment.Domain.Exceptions;
using CompanyEnrichment.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using ZissCorp.Shared.Gateway.CorrelationId;

namespace CompanyEnrichment.API.Tests;

public class ExceptionHandlingMiddlewareTests
{
    public static TheoryData<Exception, int> Exceptions => new()
    {
        { new FluentValidation.ValidationException("bad"), 400 },
        { new DomainValidationException("bad"), 400 },
        { new CompanyNotFoundException(CompanyId.Create()), 404 },
        { new DuplicateCompanyException("acme.com"), 409 },
        { new InvalidOperationException("internal detail"), 500 }
    };

    [Theory]
    [MemberData(nameof(Exceptions))]
    public async Task Errors_keep_their_status_code_and_have_the_correlation_id(Exception exception, int statusCode)
    {
        var context = new DefaultHttpContext { Response = { Body = new MemoryStream() } };
        var middleware = new CorrelationIdMiddleware(
            new ExceptionHandlingMiddleware(_ => throw exception, NullLogger<ExceptionHandlingMiddleware>.Instance).InvokeAsync,
            NullLogger<CorrelationIdMiddleware>.Instance);
        context.Request.Headers["X-Correlation-ID"] = "test-id";

        await middleware.InvokeAsync(context, new CorrelationIdProvider());

        context.Response.StatusCode.Should().Be(statusCode);
        context.Response.Body.Position = 0;
        var body = await JsonSerializer.DeserializeAsync<JsonElement>(context.Response.Body);
        body.GetProperty("correlationId").GetString().Should().Be("test-id");
        body.GetProperty("error").GetString().Should().NotBe("internal detail");
    }
}
