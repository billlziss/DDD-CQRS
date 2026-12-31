using ZissCorp.Shared.Gateway.Authentication;

namespace CompanyEnrichment.API.Authorization
{
    public static class CompanyPolicies
    {
        public const string Read = "ReadCompanies";
        public const string Write = "WriteCompanies";

        public static readonly ZissCorpAccessPolicy[] All =
        [
            new(Read, "read:companies"),
            new(Write, "write:companies", "Admin")
        ];
    }
}
