using ZissCorp.Shared.Api;
using PropertyService.Domain.Interfaces;

namespace PropertyService.Application.Commands.Index;

/// <summary>
/// Command to upload properties to Azure AI Search index.
/// Corresponds to PropertyIndexController.upload from datum_child_api.
/// </summary>
public class UploadPropertiesIndexCommand
{
    public int ConfigurationId { get; set; } = 31; // Default for now
}
