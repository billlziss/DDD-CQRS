using Datum.Shared.Api;
using DocumentService.Application.Queries.Document;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.Services;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DocumentService.Application.Commands.Document;

/// <summary>
/// Command to generate a zip file containing multiple documents.
/// datum_child_api: POST /v1/generate-zip-with-documents
/// </summary>
public class GenerateZipWithDocumentsCommand : IRequest<Result<GenerateZipWithDocumentsResponse>>
{
    public string PropertyUrlSlug { get; set; } = string.Empty;
    public List<string> FilePaths { get; set; } = new();
    public int UserId { get; set; }
}

public class GenerateZipWithDocumentsResponse
{
    public string ZipUrl { get; set; } = string.Empty;
    public string ZipFileName { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
}

public class GenerateZipWithDocumentsCommandHandler : IRequestHandler<GenerateZipWithDocumentsCommand, Result<GenerateZipWithDocumentsResponse>>
{
    private readonly IDirectoryFileRepository _fileRepository;
    private readonly IDirectoryRepository _directoryRepository;
    private readonly IDocumentOMAccessRepository _omAccessRepository;
    private readonly IUserPropertyRelationshipRepository _relationshipRepository;
    private readonly IBlobStorageService _blobStorageService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GenerateZipWithDocumentsCommandHandler> _logger;

    public GenerateZipWithDocumentsCommandHandler(
        IDirectoryFileRepository fileRepository,
        IDirectoryRepository directoryRepository,
        IDocumentOMAccessRepository omAccessRepository,
        IUserPropertyRelationshipRepository relationshipRepository,
        IBlobStorageService blobStorageService,
        IConfiguration configuration,
        ILogger<GenerateZipWithDocumentsCommandHandler> logger)
    {
        _fileRepository = fileRepository;
        _directoryRepository = directoryRepository;
        _omAccessRepository = omAccessRepository;
        _relationshipRepository = relationshipRepository;
        _blobStorageService = blobStorageService;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result<GenerateZipWithDocumentsResponse>> Handle(GenerateZipWithDocumentsCommand request, CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrEmpty(request.PropertyUrlSlug))
            {
                return Result<GenerateZipWithDocumentsResponse>.Failure("Property URL slug is required");
            }

            if (request.FilePaths == null || !request.FilePaths.Any())
            {
                return Result<GenerateZipWithDocumentsResponse>.Failure("At least one file path is required");
            }

            // The slug becomes part of the zip file's path
            if (!request.PropertyUrlSlug.All(ch => char.IsAsciiLetterOrDigit(ch) || ch is '-' or '_'))
            {
                return Result<GenerateZipWithDocumentsResponse>.Failure("Property URL slug is invalid");
            }

            var blobPaths = await GetAllowedBlobPathsAsync(request, ct);
            if (blobPaths == null)
            {
                _logger.LogWarning("Zip refused: UserId={UserId} asked for a document they may not open", request.UserId);
                return Result<GenerateZipWithDocumentsResponse>.Forbidden("You don't have access to one or more of these documents");
            }

            // Get container name from configuration
            var containerName = _configuration["AzureStorage:DocumentContainer"]
                ?? _configuration["AzureStorage:ContainerName"]
                ?? _configuration["BlobStorage:DocumentContainer"]
                ?? "documents";

            _logger.LogInformation("Generating zip file: PropertyUrlSlug={PropertyUrlSlug}, FileCount={FileCount}, UserId={UserId}",
                request.PropertyUrlSlug, request.FilePaths.Count, request.UserId);

            // Create zip file from blob paths
            var zipStream = await _blobStorageService.CreateZipAsync(
                containerName,
                blobPaths,
                ct);

            // Generate unique zip filename
            var zipFileName = $"documents_{request.PropertyUrlSlug}_{DateTime.UtcNow:yyyyMMddHHmmss}.zip";
            var zipBlobPath = $"temp-zips/{request.PropertyUrlSlug}/{zipFileName}";

            // Upload zip to blob storage
            await _blobStorageService.UploadAsync(
                containerName,
                zipBlobPath,
                zipStream,
                "application/zip",
                ct);

            // Generate SAS URL for download (valid for 24 hours)
            var sasUrl = await _blobStorageService.GetSasUrlAsync(
                containerName,
                zipBlobPath,
                TimeSpan.FromHours(24),
                ct);

            _logger.LogInformation("Zip file generated successfully: PropertyUrlSlug={PropertyUrlSlug}, ZipFileName={ZipFileName}, UserId={UserId}",
                request.PropertyUrlSlug, zipFileName, request.UserId);

            return Result<GenerateZipWithDocumentsResponse>.Success(new GenerateZipWithDocumentsResponse
            {
                ZipUrl = sasUrl,
                ZipFileName = zipFileName,
                IsSuccess = true
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating zip file: PropertyUrlSlug={PropertyUrlSlug}, UserId={UserId}",
                request.PropertyUrlSlug, request.UserId);
            return Result<GenerateZipWithDocumentsResponse>.Failure(
                "An error occurred while generating the zip file. Please try again later.");
        }
    }

    /// <summary>
    /// Returns the stored paths of the requested files, or null when any of them is unknown or closed to the user.
    /// </summary>
    private async Task<List<string>?> GetAllowedBlobPathsAsync(GenerateZipWithDocumentsCommand request, CancellationToken ct)
    {
        var requestedPaths = request.FilePaths.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var files = (await _fileRepository.GetByBlobPathsAsync(requestedPaths, ct)).ToList();

        if (requestedPaths.Any(path => !files.Any(f => string.Equals(f.BlobPath, path, StringComparison.OrdinalIgnoreCase))))
        {
            return null;
        }

        var directoryIds = files.Select(f => f.DirectoryId).Distinct().ToList();
        var omAccess = (await _omAccessRepository.GetByUserAndDirectoriesAsync(request.UserId, directoryIds, ct)).ToList();

        foreach (var directoryId in directoryIds)
        {
            var directory = await _directoryRepository.GetByIdAsync(directoryId, ct);
            if (directory == null || directory.IsDeleted)
            {
                return null;
            }

            var relationship = await _relationshipRepository.GetByUserAndPropertyAsync(request.UserId, directory.PropertyId, ct);
            if (!DirectoryAccess.IsAllowed(
                    directory, omAccess.FirstOrDefault(a => a.DirectoryId == directoryId), relationship?.DdApproved ?? false))
            {
                return null;
            }
        }

        return files.Select(f => f.BlobPath!).Distinct().ToList();
    }
}
