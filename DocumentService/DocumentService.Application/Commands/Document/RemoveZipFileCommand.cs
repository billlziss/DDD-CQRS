using Datum.Shared.Api;
using DocumentService.Domain.Services;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace DocumentService.Application.Commands.Document;

/// <summary>
/// Deletes a temporary zip file made by <see cref="GenerateZipWithDocumentsCommand"/>.
/// datum_child_api: POST /v1/zip-file-removed
/// </summary>
public class RemoveZipFileCommand : IRequest<Result<bool>>
{
    public string BlobPath { get; set; } = string.Empty;
}

public class RemoveZipFileCommandHandler : IRequestHandler<RemoveZipFileCommand, Result<bool>>
{
    private const string TemporaryZipFolder = "temp-zips/";

    private readonly IBlobStorageService _blobStorageService;
    private readonly IConfiguration _configuration;

    public RemoveZipFileCommandHandler(IBlobStorageService blobStorageService, IConfiguration configuration)
    {
        _blobStorageService = blobStorageService;
        _configuration = configuration;
    }

    public async Task<Result<bool>> Handle(RemoveZipFileCommand request, CancellationToken ct)
    {
        // The same container holds the real documents, so only temporary zip files may be deleted.
        var path = Uri.UnescapeDataString(request.BlobPath).TrimStart('/');
        if (!path.StartsWith(TemporaryZipFolder, StringComparison.Ordinal)
            || !path.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)
            || path.Split('/', '\\').Contains(".."))
        {
            return Result<bool>.Failure("Only temporary zip files can be removed");
        }

        var containerName = _configuration["AzureStorage:DocumentContainer"]
            ?? _configuration["AzureStorage:ContainerName"]
            ?? _configuration["BlobStorage:DocumentContainer"]
            ?? "documents";

        return await _blobStorageService.DeleteAsync(containerName, path, ct)
            ? Result<bool>.Success(true)
            : Result<bool>.NotFound("Zip file not found");
    }
}
