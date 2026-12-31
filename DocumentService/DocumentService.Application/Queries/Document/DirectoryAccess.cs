using DocumentService.Domain.Entities;
using DocumentService.Domain.ValueObjects;

namespace DocumentService.Application.Queries.Document;

internal static class DirectoryAccess
{
    public static bool IsAllowed(DocumentDirectory directory, DocumentOMAccess? omAccess, bool dueDiligenceApproved) =>
        directory.AccessLevel switch
        {
            DocumentAccessLevel.Public => true,
            DocumentAccessLevel.OM => omAccess?.Access == AccessRequestStatus.Approved,
            DocumentAccessLevel.DueDiligence => dueDiligenceApproved,
            _ => false // HighSecurity requires special permission
        };
}
