# Class diagrams:  DocumentService

Made from the C# code on main.

## Agreements and access requests

CQRS.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class AgreementController {
        <<Controller>>
    }
    class SignAgreementCommandHandler {
        <<Command handler>>
        -IValidator~SignAgreementCommand~ validator
        +HandleAsync(SignAgreementCommand) SignAgreementResult
    }
    class GetAgreementQueryHandler {
        <<Query handler>>
        -IValidator~GetAgreementQuery~ validator
        +HandleAsync(GetAgreementQuery) AgreementDetailsResponse
    }
    class RequestOMAccessCommandHandler {
        <<Command handler>>
        -IValidator~RequestOMAccessCommand~ validator
        +HandleAsync(RequestOMAccessCommand) bool
    }
    class ApproveOMAccessCommandHandler {
        <<Command handler>>
        -IValidator~ApproveOMAccessCommand~ validator
        +HandleAsync(ApproveOMAccessCommand) bool
    }
    class RequestDDAccessCommandHandler {
        <<Command handler>>
        -IValidator~RequestDDAccessCommand~ validator
        +HandleAsync(RequestDDAccessCommand) bool
    }
    class ApproveDDAccessCommandHandler {
        <<Command handler>>
        -IValidator~ApproveDDAccessCommand~ validator
        +HandleAsync(ApproveDDAccessCommand) bool
    }
    class GetAccessRequestsQueryHandler {
        <<Query handler>>
        -IValidator~GetAccessRequestsQuery~ validator
        +HandleAsync(GetAccessRequestsQuery) AccessRequestsResponse
    }
    class ValidateAgreementBlobsQueryHandler {
        <<Query handler>>
        -IValidator~ValidateAgreementBlobsQuery~ validator
        +HandleAsync(ValidateAgreementBlobsQuery) BlobValidationResult
    }
    class DownloadExistingCACommandHandler {
        <<Command handler>>
        -IValidator~DownloadExistingCACommand~ validator
        +HandleAsync(DownloadExistingCACommand) DownloadExistingCAResponse
    }
    class IAgreementRepository {
        <<interface>>
        +GetByIdAsync(AgreementId) Agreement
        +GetByUserAndPropertyAsync(int, int) Agreement
        +GetByDocIdAsync(string) Agreement
        +GetByDocIdAndUserIdAsync(string, int) Agreement
        +GetByUserIdAsync(int) Agreement[]
        +GetByPropertyIdAsync(int) Agreement[]
        +HasUserSignedAsync(int, int) bool
        +GetSignedAgreementsAsync(int, int) Agreement[]
        +AddAsync(Agreement) void
    }
    class IUserPropertyRelationshipRepository {
        <<interface>>
        +GetByIdAsync(UserPropertyRelationshipId) UserPropertyRelationship
        +GetByUserAndPropertyAsync(int, int) UserPropertyRelationship
        +GetByUserIdAsync(int) UserPropertyRelationship[]
        +GetByPropertyIdAsync(int) UserPropertyRelationship[]
        +GetPendingDDRequestsAsync(int) UserPropertyRelationship[]
        +HasUserSignedNdaAsync(int, int) bool
        +HasUserDDAccessAsync(int, int) bool
        +AddAsync(UserPropertyRelationship) void
        +UpdateAsync(UserPropertyRelationship) void
        +GetOrCreateAsync(int, int, int) UserPropertyRelationship
    }
    class IBlobStorageService {
        <<interface>>
        +UploadAsync(string, string, Stream, string) string
        +DownloadAsync(string, string) Stream
        +GetSasUrlAsync(string, string, TimeSpan) string
        +DeleteAsync(string, string) bool
        +ExistsAsync(string, string) bool
        +ListBlobsAsync(string, string) BlobInfo[]
        +CreateZipAsync(string, string[]) Stream
    }
    class IDocumentOMAccessRepository {
        <<interface>>
        +GetByIdAsync(DocumentOMAccessId) DocumentOMAccess
        +GetByUserAndDirectoryAsync(int, DirectoryId) DocumentOMAccess
        +GetByUserIdAsync(int) DocumentOMAccess[]
        +GetByDirectoryIdAsync(DirectoryId) DocumentOMAccess[]
        +GetByUserAndDirectoriesAsync(int, DirectoryId[]) DocumentOMAccess[]
        +GetByDirectoryIdsAsync(DirectoryId[]) Dictionary
        +GetPendingRequestsAsync(DirectoryId) DocumentOMAccess[]
        +AddAsync(DocumentOMAccess) void
        +UpdateAsync(DocumentOMAccess) void
        +AddHistoryAsync(DocumentOMAccessHistory) void
    }
    class IDirectoryRepository {
        <<interface>>
        +GetByIdAsync(DirectoryId) DocumentDirectory
        +GetByPropertyIdAsync(int) DocumentDirectory[]
        +GetByPropertyIdAndAccessLevelAsync(int, DocumentAccessLevel) DocumentDirectory[]
        +GetChildrenAsync(DirectoryId) DocumentDirectory[]
        +AddAsync(DocumentDirectory) void
        +UpdateAsync(DocumentDirectory) void
        +DeleteAsync(DocumentDirectory) void
    }
    class AgreementRepository {
        <<Repository>>
    }
    class UserPropertyRelationshipRepository {
        <<Repository>>
    }
    class AzureBlobStorageService {
        <<Service>>
    }
    class DocumentOMAccessRepository {
        <<Repository>>
    }
    class DirectoryRepository {
        <<Repository>>
    }
    class DocumentServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    AgreementController --> SignAgreementCommandHandler
    AgreementController --> GetAgreementQueryHandler
    AgreementController --> RequestOMAccessCommandHandler
    AgreementController --> ApproveOMAccessCommandHandler
    AgreementController --> RequestDDAccessCommandHandler
    AgreementController --> ApproveDDAccessCommandHandler
    AgreementController --> GetAccessRequestsQueryHandler
    AgreementController --> ValidateAgreementBlobsQueryHandler
    AgreementController --> DownloadExistingCACommandHandler
    SignAgreementCommandHandler --> IAgreementRepository
    SignAgreementCommandHandler --> IUserPropertyRelationshipRepository
    SignAgreementCommandHandler --> IBlobStorageService
    GetAgreementQueryHandler --> IAgreementRepository
    GetAgreementQueryHandler --> IBlobStorageService
    RequestOMAccessCommandHandler --> IDocumentOMAccessRepository
    ApproveOMAccessCommandHandler --> IDocumentOMAccessRepository
    RequestDDAccessCommandHandler --> IUserPropertyRelationshipRepository
    ApproveDDAccessCommandHandler --> IUserPropertyRelationshipRepository
    GetAccessRequestsQueryHandler --> IDocumentOMAccessRepository
    GetAccessRequestsQueryHandler --> IUserPropertyRelationshipRepository
    GetAccessRequestsQueryHandler --> IDirectoryRepository
    ValidateAgreementBlobsQueryHandler --> IAgreementRepository
    ValidateAgreementBlobsQueryHandler --> IBlobStorageService
    DownloadExistingCACommandHandler --> IAgreementRepository
    DownloadExistingCACommandHandler --> IBlobStorageService
    IAgreementRepository <|.. AgreementRepository
    IUserPropertyRelationshipRepository <|.. UserPropertyRelationshipRepository
    IBlobStorageService <|.. AzureBlobStorageService
    IDocumentOMAccessRepository <|.. DocumentOMAccessRepository
    IDirectoryRepository <|.. DirectoryRepository
    AgreementRepository --> DocumentServiceDbContext
    UserPropertyRelationshipRepository --> DocumentServiceDbContext
    DocumentOMAccessRepository --> DocumentServiceDbContext
    DirectoryRepository --> DocumentServiceDbContext
    style AgreementController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style SignAgreementCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style GetAgreementQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style RequestOMAccessCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ApproveOMAccessCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RequestDDAccessCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ApproveDDAccessCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style GetAccessRequestsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style ValidateAgreementBlobsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style DownloadExistingCACommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style IAgreementRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IUserPropertyRelationshipRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IBlobStorageService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IDocumentOMAccessRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IDirectoryRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style AgreementRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style UserPropertyRelationshipRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AzureBlobStorageService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style DocumentOMAccessRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style DirectoryRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style DocumentServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```

## Document vault

CQRS.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class DocumentVaultController {
        <<Controller>>
    }
    class GetDocumentVaultStructureQueryHandler {
        <<Query handler>>
        -IValidator~GetDocumentVaultStructureQuery~ validator
        +HandleAsync(GetDocumentVaultStructureQuery) DocumentVaultResponse
    }
    class GetUserAccessStatusQueryHandler {
        <<Query handler>>
        -IValidator~GetUserAccessStatusQuery~ validator
        +HandleAsync(GetUserAccessStatusQuery) UserPropertyAccessStatus
    }
    class CheckNdaStatusQueryHandler {
        <<Query handler>>
        -IValidator~CheckNdaStatusQuery~ validator
        +HandleAsync(CheckNdaStatusQuery) NdaStatusResponse
    }
    class TrackDocumentDownloadCommandHandler {
        <<Command handler>>
        -IValidator~TrackDocumentDownloadCommand~ validator
        +HandleAsync(TrackDocumentDownloadCommand) bool
    }
    class GetDocumentDownloadsQueryHandler {
        <<Query handler>>
        -IValidator~GetDocumentDownloadsQuery~ validator
        +HandleAsync(GetDocumentDownloadsQuery) PagedResult~DocumentDownloadDto~
    }
    class GenerateZipWithDocumentsCommandHandler {
        <<Command handler>>
        +HandleAsync(GenerateZipWithDocumentsCommand) GenerateZipWithDocumentsResponse
    }
    class CheckDocumentTypeAccessQueryHandler {
        <<Query handler>>
        +HandleAsync(CheckDocumentTypeAccessQuery) bool
    }
    class RemoveZipFileCommandHandler {
        <<Command handler>>
        +HandleAsync(RemoveZipFileCommand) bool
    }
    class IDirectoryRepository {
        <<interface>>
        +GetByIdAsync(DirectoryId) DocumentDirectory
        +GetByPropertyIdAsync(int) DocumentDirectory[]
        +GetByPropertyIdAndAccessLevelAsync(int, DocumentAccessLevel) DocumentDirectory[]
        +GetChildrenAsync(DirectoryId) DocumentDirectory[]
        +AddAsync(DocumentDirectory) void
        +UpdateAsync(DocumentDirectory) void
        +DeleteAsync(DocumentDirectory) void
    }
    class IDirectoryFileRepository {
        <<interface>>
        +GetByIdAsync(DirectoryFileId) DirectoryFile
        +GetByDirectoryIdAsync(DirectoryId) DirectoryFile[]
        +GetByPropertyIdAsync(int) DirectoryFile[]
        +GetByIdsAsync(int[]) DirectoryFile[]
        +GetByBlobPathsAsync(string[]) DirectoryFile[]
        +GetByDirectoryIdsAsync(DirectoryId[]) Dictionary
        +AddAsync(DirectoryFile) void
        +UpdateAsync(DirectoryFile) void
        +DeleteAsync(DirectoryFile) void
    }
    class IUserPropertyRelationshipRepository {
        <<interface>>
        +GetByIdAsync(UserPropertyRelationshipId) UserPropertyRelationship
        +GetByUserAndPropertyAsync(int, int) UserPropertyRelationship
        +GetByUserIdAsync(int) UserPropertyRelationship[]
        +GetByPropertyIdAsync(int) UserPropertyRelationship[]
        +GetPendingDDRequestsAsync(int) UserPropertyRelationship[]
        +HasUserSignedNdaAsync(int, int) bool
        +HasUserDDAccessAsync(int, int) bool
        +AddAsync(UserPropertyRelationship) void
        +UpdateAsync(UserPropertyRelationship) void
        +GetOrCreateAsync(int, int, int) UserPropertyRelationship
    }
    class IDocumentOMAccessRepository {
        <<interface>>
        +GetByIdAsync(DocumentOMAccessId) DocumentOMAccess
        +GetByUserAndDirectoryAsync(int, DirectoryId) DocumentOMAccess
        +GetByUserIdAsync(int) DocumentOMAccess[]
        +GetByDirectoryIdAsync(DirectoryId) DocumentOMAccess[]
        +GetByUserAndDirectoriesAsync(int, DirectoryId[]) DocumentOMAccess[]
        +GetByDirectoryIdsAsync(DirectoryId[]) Dictionary
        +GetPendingRequestsAsync(DirectoryId) DocumentOMAccess[]
        +AddAsync(DocumentOMAccess) void
        +UpdateAsync(DocumentOMAccess) void
        +AddHistoryAsync(DocumentOMAccessHistory) void
    }
    class IBlobStorageService {
        <<interface>>
        +UploadAsync(string, string, Stream, string) string
        +DownloadAsync(string, string) Stream
        +GetSasUrlAsync(string, string, TimeSpan) string
        +DeleteAsync(string, string) bool
        +ExistsAsync(string, string) bool
        +ListBlobsAsync(string, string) BlobInfo[]
        +CreateZipAsync(string, string[]) Stream
    }
    class IAgreementRepository {
        <<interface>>
        +GetByIdAsync(AgreementId) Agreement
        +GetByUserAndPropertyAsync(int, int) Agreement
        +GetByDocIdAsync(string) Agreement
        +GetByDocIdAndUserIdAsync(string, int) Agreement
        +GetByUserIdAsync(int) Agreement[]
        +GetByPropertyIdAsync(int) Agreement[]
        +HasUserSignedAsync(int, int) bool
        +GetSignedAgreementsAsync(int, int) Agreement[]
        +AddAsync(Agreement) void
    }
    class IDocumentDownloadRepository {
        <<interface>>
        +GetByIdAsync(DocumentDownloadId) DocumentDownload
        +GetByUserIdAsync(int) DocumentDownload[]
        +GetByPropertyIdAsync(int) DocumentDownload[]
        +GetByUserAndPropertyAsync(int, int) DocumentDownload[]
        +GetDownloadCountAsync(int) int
        +GetPagedAsync(int, int, string, DateTime, DateTime, int, int) tuple
        +AddAsync(DocumentDownload) void
        +AddRangeAsync(DocumentDownload[]) void
    }
    class DirectoryRepository {
        <<Repository>>
    }
    class DirectoryFileRepository {
        <<Repository>>
    }
    class UserPropertyRelationshipRepository {
        <<Repository>>
    }
    class DocumentOMAccessRepository {
        <<Repository>>
    }
    class AzureBlobStorageService {
        <<Service>>
    }
    class AgreementRepository {
        <<Repository>>
    }
    class DocumentDownloadRepository {
        <<Repository>>
    }
    class DocumentServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    DocumentVaultController --> GetDocumentVaultStructureQueryHandler
    DocumentVaultController --> GetUserAccessStatusQueryHandler
    DocumentVaultController --> CheckNdaStatusQueryHandler
    DocumentVaultController --> TrackDocumentDownloadCommandHandler
    DocumentVaultController --> GetDocumentDownloadsQueryHandler
    DocumentVaultController --> GenerateZipWithDocumentsCommandHandler
    DocumentVaultController --> CheckDocumentTypeAccessQueryHandler
    DocumentVaultController --> RemoveZipFileCommandHandler
    GetDocumentVaultStructureQueryHandler --> IDirectoryRepository
    GetDocumentVaultStructureQueryHandler --> IDirectoryFileRepository
    GetDocumentVaultStructureQueryHandler --> IUserPropertyRelationshipRepository
    GetDocumentVaultStructureQueryHandler --> IDocumentOMAccessRepository
    GetDocumentVaultStructureQueryHandler --> IBlobStorageService
    GetUserAccessStatusQueryHandler --> IUserPropertyRelationshipRepository
    GetUserAccessStatusQueryHandler --> IDocumentOMAccessRepository
    GetUserAccessStatusQueryHandler --> IDirectoryRepository
    CheckNdaStatusQueryHandler --> IAgreementRepository
    CheckNdaStatusQueryHandler --> IUserPropertyRelationshipRepository
    TrackDocumentDownloadCommandHandler --> IDocumentDownloadRepository
    GetDocumentDownloadsQueryHandler --> IDocumentDownloadRepository
    GenerateZipWithDocumentsCommandHandler --> IDirectoryFileRepository
    GenerateZipWithDocumentsCommandHandler --> IDirectoryRepository
    GenerateZipWithDocumentsCommandHandler --> IDocumentOMAccessRepository
    GenerateZipWithDocumentsCommandHandler --> IUserPropertyRelationshipRepository
    GenerateZipWithDocumentsCommandHandler --> IBlobStorageService
    CheckDocumentTypeAccessQueryHandler --> IUserPropertyRelationshipRepository
    RemoveZipFileCommandHandler --> IBlobStorageService
    IDirectoryRepository <|.. DirectoryRepository
    IDirectoryFileRepository <|.. DirectoryFileRepository
    IUserPropertyRelationshipRepository <|.. UserPropertyRelationshipRepository
    IDocumentOMAccessRepository <|.. DocumentOMAccessRepository
    IBlobStorageService <|.. AzureBlobStorageService
    IAgreementRepository <|.. AgreementRepository
    IDocumentDownloadRepository <|.. DocumentDownloadRepository
    DirectoryRepository --> DocumentServiceDbContext
    DirectoryFileRepository --> DocumentServiceDbContext
    UserPropertyRelationshipRepository --> DocumentServiceDbContext
    DocumentOMAccessRepository --> DocumentServiceDbContext
    AgreementRepository --> DocumentServiceDbContext
    DocumentDownloadRepository --> DocumentServiceDbContext
    style DocumentVaultController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style GetDocumentVaultStructureQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetUserAccessStatusQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style CheckNdaStatusQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style TrackDocumentDownloadCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style GetDocumentDownloadsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GenerateZipWithDocumentsCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CheckDocumentTypeAccessQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style RemoveZipFileCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style IDirectoryRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IDirectoryFileRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IUserPropertyRelationshipRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IDocumentOMAccessRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IBlobStorageService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IAgreementRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IDocumentDownloadRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style DirectoryRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style DirectoryFileRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style UserPropertyRelationshipRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style DocumentOMAccessRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AzureBlobStorageService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AgreementRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style DocumentDownloadRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style DocumentServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```

## PDF extraction and cleanup

CQRS, command side.  These handlers do not use the database.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class PdfExtractionController {
        <<Controller>>
    }
    class ExtractPropertyDataCommandHandler {
        <<Command handler>>
        -IValidator~ExtractPropertyDataCommand~ validator
        +HandleAsync(ExtractPropertyDataCommand) PropertyExtractedData
    }
    class MaintenanceController {
        <<Controller>>
    }
    class CleanupTempFilesCommandHandler {
        <<Command handler>>
        +HandleAsync(CleanupTempFilesCommand) CleanupTempFilesResponse
    }
    class IPdfAiExtractionService {
        <<interface>>
        +ExtractPropertyDataAsync(Stream) PropertyExtractionResult
    }
    class IBlobStorageService {
        <<interface>>
        +UploadAsync(string, string, Stream, string) string
        +DownloadAsync(string, string) Stream
        +GetSasUrlAsync(string, string, TimeSpan) string
        +DeleteAsync(string, string) bool
        +ExistsAsync(string, string) bool
        +ListBlobsAsync(string, string) BlobInfo[]
        +CreateZipAsync(string, string[]) Stream
    }
    class ILocalFileCleanupService {
        <<interface>>
        +CleanupExpiredFilesAsync() CleanupResult
    }
    class OpenAiPdfExtractionService {
        <<Service>>
    }
    class AzureBlobStorageService {
        <<Service>>
    }
    class LocalFileCleanupService {
        <<Service>>
    }
    PdfExtractionController --> ExtractPropertyDataCommandHandler
    MaintenanceController --> CleanupTempFilesCommandHandler
    ExtractPropertyDataCommandHandler --> IPdfAiExtractionService
    CleanupTempFilesCommandHandler --> IBlobStorageService
    CleanupTempFilesCommandHandler --> ILocalFileCleanupService
    IPdfAiExtractionService <|.. OpenAiPdfExtractionService
    IBlobStorageService <|.. AzureBlobStorageService
    ILocalFileCleanupService <|.. LocalFileCleanupService
    style PdfExtractionController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style ExtractPropertyDataCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style MaintenanceController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style CleanupTempFilesCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style IPdfAiExtractionService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IBlobStorageService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ILocalFileCleanupService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style OpenAiPdfExtractionService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AzureBlobStorageService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style LocalFileCleanupService fill:#e3f1e4,stroke:#3c8743,color:#12330f
```

## All commands

11 commands and the handler of each.

```mermaid
classDiagram
    direction LR
    class ApproveDDAccessCommand {
        <<Command>>
        +int UserId
        +int PropertyId
        +int ApprovedBy
    }
    class ApproveDDAccessCommandHandler {
        <<Command handler>>
        +HandleAsync(ApproveDDAccessCommand) bool
    }
    class ApproveOMAccessCommand {
        <<Command>>
        +int AccessId
        +int ApprovedBy
    }
    class ApproveOMAccessCommandHandler {
        <<Command handler>>
        +HandleAsync(ApproveOMAccessCommand) bool
    }
    class CleanupTempFilesCommand {
        <<Command>>
    }
    class CleanupTempFilesCommandHandler {
        <<Command handler>>
        +HandleAsync(CleanupTempFilesCommand) CleanupTempFilesResponse
    }
    class DownloadExistingCACommand {
        <<Command>>
        +int UserId
        +string DocId
        +string UserIpAddress
    }
    class DownloadExistingCACommandHandler {
        <<Command handler>>
        +HandleAsync(DownloadExistingCACommand) DownloadExistingCAResponse
    }
    class ExtractPropertyDataCommand {
        <<Command>>
        +Stream PdfStream
        +string FileName
    }
    class ExtractPropertyDataCommandHandler {
        <<Command handler>>
        +HandleAsync(ExtractPropertyDataCommand) PropertyExtractedData
    }
    class GenerateZipWithDocumentsCommand {
        <<Command>>
        +string PropertyUrlSlug
        +string[] FilePaths
        +int UserId
    }
    class GenerateZipWithDocumentsCommandHandler {
        <<Command handler>>
        +HandleAsync(GenerateZipWithDocumentsCommand) GenerateZipWithDocumentsResponse
    }
    class RemoveZipFileCommand {
        <<Command>>
        +string BlobPath
    }
    class RemoveZipFileCommandHandler {
        <<Command handler>>
        +HandleAsync(RemoveZipFileCommand) bool
    }
    class RequestDDAccessCommand {
        <<Command>>
        +int PropertyId
        +int UserId
        +int ConfigurationId
    }
    class RequestDDAccessCommandHandler {
        <<Command handler>>
        +HandleAsync(RequestDDAccessCommand) bool
    }
    class RequestOMAccessCommand {
        <<Command>>
        +int PropertyId
        +int DirectoryId
        +int UserId
        +string UserEmail
        +int IndustryRoleId
        +int ConfigurationId
    }
    class RequestOMAccessCommandHandler {
        <<Command handler>>
        +HandleAsync(RequestOMAccessCommand) bool
    }
    class SignAgreementCommand {
        <<Command>>
        +int PropertyId
        +int UserId
        +string UserName
        +string UserEmail
        +string CompanyName
        +string UserAddress
        +string Signature
        +string IpAddress
        +int ConfigurationId
        +string PropertyName
    }
    class SignAgreementCommandHandler {
        <<Command handler>>
        +HandleAsync(SignAgreementCommand) SignAgreementResult
    }
    class TrackDocumentDownloadCommand {
        <<Command>>
        +int PropertyId
        +int UserId
        +int[] FileIds
        +string FilePath
        +string DocumentType
        +string UserIpAddress
        +int DeviceType
        +int ConfigurationId
    }
    class TrackDocumentDownloadCommandHandler {
        <<Command handler>>
        +HandleAsync(TrackDocumentDownloadCommand) bool
    }
    ApproveDDAccessCommand ..> ApproveDDAccessCommandHandler : handled by
    ApproveOMAccessCommand ..> ApproveOMAccessCommandHandler : handled by
    CleanupTempFilesCommand ..> CleanupTempFilesCommandHandler : handled by
    DownloadExistingCACommand ..> DownloadExistingCACommandHandler : handled by
    ExtractPropertyDataCommand ..> ExtractPropertyDataCommandHandler : handled by
    GenerateZipWithDocumentsCommand ..> GenerateZipWithDocumentsCommandHandler : handled by
    RemoveZipFileCommand ..> RemoveZipFileCommandHandler : handled by
    RequestDDAccessCommand ..> RequestDDAccessCommandHandler : handled by
    RequestOMAccessCommand ..> RequestOMAccessCommandHandler : handled by
    SignAgreementCommand ..> SignAgreementCommandHandler : handled by
    TrackDocumentDownloadCommand ..> TrackDocumentDownloadCommandHandler : handled by
    style ApproveDDAccessCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ApproveDDAccessCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ApproveOMAccessCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ApproveOMAccessCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CleanupTempFilesCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CleanupTempFilesCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style DownloadExistingCACommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style DownloadExistingCACommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ExtractPropertyDataCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ExtractPropertyDataCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style GenerateZipWithDocumentsCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style GenerateZipWithDocumentsCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RemoveZipFileCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RemoveZipFileCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RequestDDAccessCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RequestDDAccessCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RequestOMAccessCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RequestOMAccessCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style SignAgreementCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style SignAgreementCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style TrackDocumentDownloadCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style TrackDocumentDownloadCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
```

## All queries

8 queries and the handler of each.

```mermaid
classDiagram
    direction LR
    class CheckDocumentTypeAccessQuery {
        <<Query>>
        +int UserId
        +int PropertyId
        +string Type
    }
    class CheckDocumentTypeAccessQueryHandler {
        <<Query handler>>
        +HandleAsync(CheckDocumentTypeAccessQuery) bool
    }
    class CheckNdaStatusQuery {
        <<Query>>
        +int UserId
        +int PropertyId
    }
    class CheckNdaStatusQueryHandler {
        <<Query handler>>
        +HandleAsync(CheckNdaStatusQuery) NdaStatusResponse
    }
    class GetAccessRequestsQuery {
        <<Query>>
        +int PropertyId
        +string AccessType
        +string Status
        +int Page
        +int PageSize
    }
    class GetAccessRequestsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetAccessRequestsQuery) AccessRequestsResponse
    }
    class GetAgreementQuery {
        <<Query>>
        +int UserId
        +int PropertyId
        +bool IncludePdfUrl
    }
    class GetAgreementQueryHandler {
        <<Query handler>>
        +HandleAsync(GetAgreementQuery) AgreementDetailsResponse
    }
    class GetDocumentDownloadsQuery {
        <<Query>>
        +int PropertyId
        +int UserId
        +string DocumentType
        +DateTime FromDate
        +DateTime ToDate
        +int Page
        +int PageSize
    }
    class GetDocumentDownloadsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetDocumentDownloadsQuery) PagedResult~DocumentDownloadDto~
    }
    class GetDocumentVaultStructureQuery {
        <<Query>>
        +int PropertyId
        +int UserId
        +int ConfigurationId
        +bool IncludeFiles
    }
    class GetDocumentVaultStructureQueryHandler {
        <<Query handler>>
        +HandleAsync(GetDocumentVaultStructureQuery) DocumentVaultResponse
    }
    class GetUserAccessStatusQuery {
        <<Query>>
        +int UserId
        +int PropertyId
        +int DirectoryId
    }
    class GetUserAccessStatusQueryHandler {
        <<Query handler>>
        +HandleAsync(GetUserAccessStatusQuery) UserPropertyAccessStatus
    }
    class ValidateAgreementBlobsQuery {
        <<Query>>
        +int PageSize
        +int Page
    }
    class ValidateAgreementBlobsQueryHandler {
        <<Query handler>>
        +HandleAsync(ValidateAgreementBlobsQuery) BlobValidationResult
    }
    CheckDocumentTypeAccessQuery ..> CheckDocumentTypeAccessQueryHandler : handled by
    CheckNdaStatusQuery ..> CheckNdaStatusQueryHandler : handled by
    GetAccessRequestsQuery ..> GetAccessRequestsQueryHandler : handled by
    GetAgreementQuery ..> GetAgreementQueryHandler : handled by
    GetDocumentDownloadsQuery ..> GetDocumentDownloadsQueryHandler : handled by
    GetDocumentVaultStructureQuery ..> GetDocumentVaultStructureQueryHandler : handled by
    GetUserAccessStatusQuery ..> GetUserAccessStatusQueryHandler : handled by
    ValidateAgreementBlobsQuery ..> ValidateAgreementBlobsQueryHandler : handled by
    style CheckDocumentTypeAccessQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style CheckDocumentTypeAccessQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style CheckNdaStatusQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style CheckNdaStatusQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetAccessRequestsQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetAccessRequestsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetAgreementQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetAgreementQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetDocumentDownloadsQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetDocumentDownloadsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetDocumentVaultStructureQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetDocumentVaultStructureQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetUserAccessStatusQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetUserAccessStatusQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style ValidateAgreementBlobsQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style ValidateAgreementBlobsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
```

## Domain model

Dotted lines with an ID are links by ID only, not object references.  Violet = domain, grey = value object or enumeration, yellow = domain event, blue = read model.  The events are dispatched, but no handler listens.

```mermaid
classDiagram
    direction TB
    class Agreement {
        <<Entity>>
        +int UserId
        +int PropertyId
        +string IpAddress
        +DateTime CreatedDateTime
        +bool NdaSigned
        +string DocId
        +string PdfFile
        +string EmailTo
        +int ConfigurationId
        +int HostedConfigurationId
        +string PdfFileName
        +string UserEmail
        +DateTime CreatedAt
        +Create(...) Agreement$
        +SetPdfFile(string) void
        +SetDocId(string) void
    }
    class DocumentOMAccess {
        <<Entity>>
        +DirectoryId DirectoryId
        +int UserId
        +string UserEmail
        +AccessRequestStatus Access
        +int IndustryRoleId
        +int ConfigurationId
        +int CreatedBy
        +int UpdatedBy
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +DateTime ModifiedAt
        +int ModifiedBy
        +Create(...) DocumentOMAccess$
        +Approve(int) void
        +Reject(int) void
        +SetAccess(AccessRequestStatus, int) void
    }
    class UserPropertyRelationship {
        <<Entity>>
        +int UserId
        +int PropertyId
        +string DocId
        +bool NdaSigned
        +DateTime NdaSignedDateTime
        +string NdaPdf
        +string NdaIp
        +DDRequestStatus DueDiligenceRequestStatus
        +bool DdApproved
        +string DocumentRole
        +int ConfigurationId
        +int CreatedBy
        +int UpdatedBy
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +DateTime DdRequestedDateTime
        +DateTime DdApprovedDateTime
        +int DdApprovedByUserId
        +string NdaDocId
        +string NdaPdfFileName
        +DateTime NdaSignedDate
        +string IpAddress
        +DateTime DdRequestedDate
        +DateTime DdApprovedDate
        +int DdApprovedBy
        +Create(...) UserPropertyRelationship$
        +SignNda(...) void
        +RequestDueDiligence(int) void
        +ApproveDueDiligence(int) void
        +RejectDueDiligence(int) void
        +SetDocumentRole(string, int) void
        +CanAccessOM() bool
        +CanAccessDueDiligence() bool
    }
    class DirectoryFile {
        <<Entity>>
        +DirectoryId DirectoryId
        +int PropertyId
        +string FileName
        +string OriginalFileName
        +string BlobPath
        +string ContentType
        +long FileSize
        +int SortOrder
        +int EntityStatusId
        +int ConfigurationId
        +int CreatedBy
        +int UpdatedBy
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +int Sort
        +bool IsDeleted
        +string DisplayName
        +string FileExtension
        +Create(...) DirectoryFile$
        +Update(...) void
        +Delete(int) void
    }
    class DocumentDirectory {
        <<Aggregate root>>
        +int PropertyId
        +int ParentId
        +string Name
        +string BlobContainer
        +string BlobPath
        +int SortOrder
        +int EntityStatusId
        +int ConfigurationId
        +DocumentAccessLevel AccessLevel
        +int Sort
        +bool IsDeleted
        +DirectoryId ParentDirectoryId
        +int CreatedBy
        +int UpdatedBy
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +Create(...) DocumentDirectory$
        +Update(...) void
        +Delete(int) void
    }
    class DocumentDownload {
        <<Entity>>
        +int PropertyId
        +int UserId
        +DirectoryFileId DirectoryFileId
        +string FilePath
        +string DocumentType
        +DateTime DownloadDateTime
        +int ConfigurationId
        +int HostedConfigurationId
        +string UserIpAddress
        +DeviceType DeviceType
        +string FileIdsString
        +DateTime CreatedAt
        +Create(...) DocumentDownload$
    }
    class DocumentOMAccessHistory {
        <<Entity>>
        +DocumentOMAccessId DocumentOMAccessId
        +AccessRequestStatus PreviousStatus
        +AccessRequestStatus NewStatus
        +int ChangedBy
        +DateTime ChangedAt
        +string Notes
        +Create(...) DocumentOMAccessHistory$
    }
    class DocumentAccessLevel {
        <<enumeration>>
    }
    class AccessRequestStatus {
        <<enumeration>>
    }
    class DDRequestStatus {
        <<enumeration>>
    }
    class DocumentRole {
        <<enumeration>>
    }
    class DeviceType {
        <<enumeration>>
    }
    class DocumentDirectoryDeletedEvent {
        <<Domain event>>
        +int DirectoryId
        +int PropertyId
        +int DeletedBy
        +DateTime OccurredOn
    }
    class DocumentDirectoryUpdatedEvent {
        <<Domain event>>
        +int DirectoryId
        +int PropertyId
        +string Name
        +DocumentAccessLevel AccessLevel
        +int UpdatedBy
        +DateTime OccurredOn
    }
    class DocumentDirectoryCreatedEvent {
        <<Domain event>>
        +int DirectoryId
        +int PropertyId
        +string Name
        +DocumentAccessLevel AccessLevel
        +int CreatedBy
        +int ConfigurationId
        +DateTime OccurredOn
    }
    DocumentOMAccess --> AccessRequestStatus : Access
    UserPropertyRelationship --> DDRequestStatus : DueDiligenceRequestStatus
    DocumentDirectory --> DocumentAccessLevel : AccessLevel
    DocumentDirectory ..> DocumentDirectoryCreatedEvent : raises
    DocumentDirectory ..> DocumentDirectoryUpdatedEvent : raises
    DocumentDirectory ..> DocumentDirectoryDeletedEvent : raises
    DocumentDownload --> DeviceType : DeviceType
    DirectoryFile "1" <.. "*" DocumentDownload : DirectoryFileId
    DocumentOMAccessHistory --> AccessRequestStatus : PreviousStatus
    DocumentOMAccessHistory --> AccessRequestStatus : NewStatus
    DocumentOMAccess "1" <.. "*" DocumentOMAccessHistory : DocumentOMAccessId
    DocumentDirectoryUpdatedEvent --> DocumentAccessLevel : AccessLevel
    DocumentDirectoryCreatedEvent --> DocumentAccessLevel : AccessLevel
    style Agreement fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style DocumentOMAccess fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style UserPropertyRelationship fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style DirectoryFile fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style DocumentDirectory fill:#e2dcf8,stroke:#5b3fc4,color:#20124d
    style DocumentDownload fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style DocumentOMAccessHistory fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style DocumentAccessLevel fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style AccessRequestStatus fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style DDRequestStatus fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style DocumentRole fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style DeviceType fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style DocumentDirectoryDeletedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style DocumentDirectoryUpdatedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style DocumentDirectoryCreatedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
```
