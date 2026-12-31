using ZissCorp.Shared.Api;
using DocumentService.Application.Commands.Document;
using DocumentService.Application.Queries.Document;
using DocumentService.Domain.Entities;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace DocumentService.Test.Application;

public class DocumentVaultEndpointTests
{
    private readonly Mock<IBlobStorageService> _blobs = new();
    private readonly Mock<IUserPropertyRelationshipRepository> _relationships = new();

    [Theory]
    [InlineData(false, false, "Offering Memorandum", false)]
    [InlineData(true, false, "Offering Memorandum", true)]
    [InlineData(true, false, "Due Diligence", false)]
    [InlineData(false, true, "Due Diligence", false)]
    [InlineData(true, true, "Due Diligence", true)]
    public async Task Access_DependsOnNdaAndApproval(bool nda, bool approved, string type, bool expected)
    {
        var relationship = UserPropertyRelationship.Create(1, 2);
        if (nda) relationship.SignNda("doc", null, null);
        if (approved) relationship.ApproveDueDiligence();
        _relationships.Setup(r => r.GetByUserAndPropertyAsync(1, 2, It.IsAny<CancellationToken>())).ReturnsAsync(relationship);

        (await CheckAsync(type)).Value.Should().Be(expected);
    }

    [Fact]
    public async Task Access_WithoutRelationship_IsDenied()
    {
        (await CheckAsync("Offering Memorandum")).Value.Should().BeFalse();
    }

    [Fact]
    public async Task Access_ForUnknownType_IsBadRequest()
    {
        (await CheckAsync("High")).ErrorType.Should().Be(ResultErrorType.Validation);
    }

    [Theory]
    [InlineData("temp-zips/office/documents.zip")]
    [InlineData("/temp-zips/my%20office/documents.zip")]
    public async Task RemoveZip_DeletesTemporaryZip(string path)
    {
        _blobs.Setup(b => b.DeleteAsync("documents", It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        (await RemoveAsync(path)).IsSuccess.Should().BeTrue();

        _blobs.Verify(b => b.DeleteAsync("documents", Uri.UnescapeDataString(path).TrimStart('/'), It.IsAny<CancellationToken>()));
    }

    [Theory]
    [InlineData("vault/contract.pdf")]
    [InlineData("vault/archive.zip")]
    [InlineData("temp-zips/contract.pdf")]
    [InlineData("temp-zips/../vault/archive.zip")]
    [InlineData("temp-zips/%2e%2e/vault/archive.zip")]
    public async Task RemoveZip_NeverDeletesOtherFiles(string path)
    {
        (await RemoveAsync(path)).ErrorType.Should().Be(ResultErrorType.Validation);

        _blobs.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RemoveZip_WhenMissing_IsNotFound()
    {
        (await RemoveAsync("temp-zips/a.zip")).ErrorType.Should().Be(ResultErrorType.NotFound);
    }

    private Task<Result<bool>> CheckAsync(string type) =>
        new CheckDocumentTypeAccessQueryHandler(_relationships.Object)
            .HandleAsync(new CheckDocumentTypeAccessQuery { UserId = 1, PropertyId = 2, Type = type }, CancellationToken.None);

    private Task<Result<bool>> RemoveAsync(string path) =>
        new RemoveZipFileCommandHandler(_blobs.Object, new ConfigurationBuilder().Build())
            .HandleAsync(new RemoveZipFileCommand { BlobPath = path }, CancellationToken.None);
}
