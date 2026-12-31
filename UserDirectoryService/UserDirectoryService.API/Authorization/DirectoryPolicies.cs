using ZissCorp.Shared.Gateway.Authentication;

namespace UserDirectoryService.API.Authorization;

public static class DirectoryPolicies
{
    public const string Read = "ReadDirectory";

    public static readonly ZissCorpAccessPolicy[] All = [new(Read, "read:users", "Admin")];
}
