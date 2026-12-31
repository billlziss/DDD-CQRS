using ZissCorp.Shared.Gateway.Authentication;

namespace PropertyService.API.Authorization;

public static class PropertyPolicies
{
    public const string WriteSearchIndex = "WriteSearchIndex";

    public static readonly DatumAccessPolicy SearchIndexAccess = new(WriteSearchIndex, "write:searchindex", "Admin");
}
