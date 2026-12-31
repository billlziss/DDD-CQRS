using ZissCorp.Shared.Api;
using DocumentService.Application.Commands.Document;
using DocumentService.Domain.Entities;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.Services;
using DocumentService.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace DocumentService.Test.Application.Commands;

public class GenerateZipAccessTests
{
    private const int UserId = 1;
    private const int PropertyId = 2;
    private const string Path = "vault/report.pdf";
    private static readonly DirectoryId Directory = DirectoryId.From(3);

    private readonly Mock<IDirectoryFileRepository> _files = new();
    private readonly Mock<IDirectoryRepository> _directories = new();
    private readonly Mock<IDocumentOMAccessRepository> _omAccess = new();
    private readonly Mock<IUserPropertyRelationshipRepository> _relationships = new();
    private readonly Mock<IBlobStorageService> _blobs = new();

    public GenerateZipAccessTests()
    {
        _files.Setup(r => r.GetByBlobPathsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { DirectoryFile.Create(Directory, PropertyId, "report.pdf", blobPath: Path) });
        _omAccess.Setup(r => r.GetByUserAndDirectoriesAsync(UserId, It.IsAny<IEnumerable<DirectoryId>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<DocumentOMAccess>());
        _blobs.Setup(b => b.CreateZipAsync(It.IsAny<string>(), It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MemoryStream());
    }

    [Theory]
    [InlineData(DocumentAccessLevel.Public, true)]
    [InlineData(DocumentAccessLevel.OM, false)]
    [InlineData(DocumentAccessLevel.DueDiligence, false)]
    [InlineData(DocumentAccessLevel.HighSecurity, false)]
    public async Task WithoutApproval_OnlyPublicDocumentsAreZipped(DocumentAccessLevel level, bool allowed)
    {
        SetLevel(level);

        await ShouldBeAllowed(allowed, Path);
    }

    [Fact]
    public async Task WithApproval_OmAndDueDiligenceDocumentsAreZipped()
    {
        var om = DocumentOMAccess.Create(Directory, UserId);
        om.Approve();
        _omAccess.Setup(r => r.GetByUserAndDirectoriesAsync(UserId, It.IsAny<IEnumerable<DirectoryId>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { om });
        var relationship = UserPropertyRelationship.Create(UserId, PropertyId);
        relationship.ApproveDueDiligence();
        _relationships.Setup(r => r.GetByUserAndPropertyAsync(UserId, PropertyId, It.IsAny<CancellationToken>())).ReturnsAsync(relationship);

        SetLevel(DocumentAccessLevel.OM);
        await ShouldBeAllowed(true, Path);
        SetLevel(DocumentAccessLevel.DueDiligence);
        await ShouldBeAllowed(true, Path);
    }

    [Fact]
    public async Task OneUnknownFile_RefusesTheWholeZip()
    {
        SetLevel(DocumentAccessLevel.Public);

        await ShouldBeAllowed(false, Path, "PropertyCASignedDocuments/someone-else.pdf");
    }

    [Fact]
    public async Task SlugThatLeavesTheFolder_IsBadRequest()
    {
        (await HandleAsync("../vault", Path)).ErrorType.Should().Be(ResultErrorType.Validation);
    }

    private void SetLevel(DocumentAccessLevel level) =>
        _directories.Setup(r => r.GetByIdAsync(Directory, It.IsAny<CancellationToken>()))
            .ReturnsAsync(DocumentDirectory.Create(PropertyId, "Reports", accessLevel: level));

    private async Task ShouldBeAllowed(bool allowed, params string[] paths)
    {
        _blobs.Invocations.Clear();

        var result = await HandleAsync("office", paths);

        result.IsSuccess.Should().Be(allowed);
        if (!allowed)
        {
            result.ErrorType.Should().Be(ResultErrorType.Forbidden);
            _blobs.VerifyNoOtherCalls();
        }
    }

    private Task<Result<GenerateZipWithDocumentsResponse>> HandleAsync(string slug, params string[] paths) =>
        new GenerateZipWithDocumentsCommandHandler(
                _files.Object, _directories.Object, _omAccess.Object, _relationships.Object, _blobs.Object,
                new ConfigurationBuilder().Build(), NullLogger<GenerateZipWithDocumentsCommandHandler>.Instance)
            .HandleAsync(new GenerateZipWithDocumentsCommand { UserId = UserId, PropertyUrlSlug = slug, FilePaths = paths.ToList() }, CancellationToken.None);
}
