using ApiKeyService.Application.Queries;

namespace ApiKeyService.Validation.Tests;

public class KeyCheckQueryValidatorTests
{
    private readonly ValidateRequestQueryValidator _requestValidator = new();

    [Theory]
    [InlineData("key", true)]
    [InlineData("", false)]
    [InlineData("  ", false)]
    [InlineData(null, false)]
    public void ValidateApiKey_RequiresTheKey(string? key, bool expected) =>
        new ValidateApiKeyQueryValidator().TestValidate(new ValidateApiKeyQuery(key!)).IsValid.Should().Be(expected);

    [Theory]
    [InlineData("GET")]
    [InlineData("POST")]
    [InlineData("PUT")]
    [InlineData("PATCH")]
    [InlineData("DELETE")]
    [InlineData("HEAD")]
    [InlineData("OPTIONS")]
    [InlineData("TRACE")]
    [InlineData("get")]
    public void ValidateRequest_AcceptsStandardMethods(string method) =>
        _requestValidator.TestValidate(new ValidateRequestQuery("key", method, "/api/v1/properties"))
            .ShouldNotHaveAnyValidationErrors();

    [Theory]
    [InlineData("CONNECT")]
    [InlineData("FETCH")]
    [InlineData("GET ")]
    [InlineData("")]
    [InlineData(null)]
    public void ValidateRequest_RejectsOtherMethods(string? method) =>
        _requestValidator.TestValidate(new ValidateRequestQuery("key", method!, "/api/v1/properties"))
            .ShouldHaveValidationErrorFor(x => x.HttpMethod);

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void ValidateRequest_RequiresKeyAndRoute(string? value)
    {
        var result = _requestValidator.TestValidate(new ValidateRequestQuery(value!, "GET", value!));

        result.ShouldHaveValidationErrorFor(x => x.ApiKey).WithErrorMessage("API key is required.");
        result.ShouldHaveValidationErrorFor(x => x.Route).WithErrorMessage("Route is required.");
    }

    [Theory]
    [InlineData(2048, true)]
    [InlineData(2049, false)]
    public void ValidateRequest_LimitsTheRouteLength(int length, bool expected) =>
        _requestValidator.TestValidate(new ValidateRequestQuery("key", "GET", new string('a', length)))
            .IsValid.Should().Be(expected);
}
