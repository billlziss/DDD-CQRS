# Sequence diagrams:  DocumentService

Green = INSERT, amber = UPDATE, red = DELETE, blue = a read that uses more than one table.  Simple single-table reads are left out.

## Sign an agreement

Two or three separate transactions.  A failure after the first leaves a signed agreement without access.

Database work:  INSERT, UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AgreementController
    end
    box rgb(253, 240, 228) Application
        participant H as SignAgreementCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as Agreement
        participant E as UserPropertyRelationship
    end
    box rgb(232, 244, 233) Infrastructure
        participant G as AzureBlobStorageService
        participant R as Repositories
        participant X as DocumentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Document database
    end
    User->>C:  POST /api/v1/agreements/sign
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>R:  AgreementRepository.GetByUserAndPropertyAsync
    R->>X:  LINQ query
    X->>DB:  SELECT NDATracker (already signed?)
    H->>D:  Agreement.Create(...), SetPdfFile(...)
    rect rgb(214, 240, 214)
        H->>R:  AgreementRepository.AddAsync
        R->>X:  Add, SaveChangesAsync
        X->>DB:  INSERT NDATracker
    end
    H->>R:  UserPropertyRelationshipRepository.GetOrCreateAsync
    R->>X:  LINQ query
    X->>DB:  SELECT WPOsdUserPropertiesRelations
    opt no row yet
        rect rgb(214, 240, 214)
            X->>DB:  INSERT WPOsdUserPropertiesRelations
        end
    end
    H->>E:  SignNda()
    rect rgb(255, 236, 196)
        H->>R:  UserPropertyRelationshipRepository.UpdateAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE WPOsdUserPropertiesRelations
    end
    H->>G:  GetSasUrlAsync(pdf)
    H-->>C:  result
    C-->>User:  HTTP response
```

## Ask for offering memorandum access

Database work:  INSERT, UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AgreementController
    end
    box rgb(253, 240, 228) Application
        participant H as RequestOMAccessCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as DocumentOMAccess
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as DocumentOMAccessRepository
        participant X as DocumentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Document database
    end
    User->>C:  POST /api/v1/agreements/om-access/request
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>R:  GetByUserAndDirectoryAsync
    R->>X:  LINQ query
    X->>DB:  SELECT DocumentVaultOMAccess
    alt first request
        H->>D:  DocumentOMAccess.Create(...)
        rect rgb(214, 240, 214)
            H->>R:  AddAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT DocumentVaultOMAccess
        end
    else asked before
        H->>D:  SetAccess(...)
        rect rgb(255, 236, 196)
            H->>R:  UpdateAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE DocumentVaultOMAccess
        end
        rect rgb(214, 240, 214)
            H->>R:  AddHistoryAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT DocumentVaultOMAccessHistory
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Approve offering memorandum access

Two separate transactions.

Database work:  INSERT, UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AgreementController
    end
    box rgb(253, 240, 228) Application
        participant H as ApproveOMAccessCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as DocumentOMAccess
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as DocumentOMAccessRepository
        participant X as DocumentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Document database
    end
    User->>C:  POST /api/v1/agreements/om-access/{accessId}/approve
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>R:  GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT DocumentVaultOMAccess
    H->>D:  Approve(...)
    rect rgb(255, 236, 196)
        H->>R:  UpdateAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE DocumentVaultOMAccess
    end
    H->>D:  DocumentOMAccessHistory.Create(...)
    rect rgb(214, 240, 214)
        H->>R:  AddHistoryAsync
        R->>X:  Add, SaveChangesAsync
        X->>DB:  INSERT DocumentVaultOMAccessHistory
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Ask for due diligence access

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AgreementController
    end
    box rgb(253, 240, 228) Application
        participant H as RequestDDAccessCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as UserPropertyRelationship
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as UserPropertyRelationshipRepository
        participant X as DocumentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Document database
    end
    User->>C:  POST /api/v1/agreements/dd-access/request
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>R:  GetByUserAndPropertyAsync
    R->>X:  LINQ query
    X->>DB:  SELECT WPOsdUserPropertiesRelations
    H->>D:  RequestDueDiligence()
    rect rgb(255, 236, 196)
        H->>R:  UpdateAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE WPOsdUserPropertiesRelations
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Approve due diligence access

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AgreementController
    end
    box rgb(253, 240, 228) Application
        participant H as ApproveDDAccessCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as UserPropertyRelationship
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as UserPropertyRelationshipRepository
        participant X as DocumentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Document database
    end
    User->>C:  POST /api/v1/agreements/dd-access/approve
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>R:  GetByUserAndPropertyAsync
    R->>X:  LINQ query
    X->>DB:  SELECT WPOsdUserPropertiesRelations
    H->>D:  ApproveDueDiligence()
    rect rgb(255, 236, 196)
        H->>R:  UpdateAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE WPOsdUserPropertiesRelations
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## List access requests

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AgreementController
    end
    box rgb(253, 240, 228) Application
        participant H as GetAccessRequestsQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as DocumentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Document database
    end
    User->>C:  GET /api/v1/agreements/access-requests/{propertyId}
    C->>H:  HandleAsync(query)
    H->>H:  ValidateAndThrowAsync(query)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads three tables in three queries
        H->>R:  DirectoryRepository.GetByPropertyIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT DatumDirectory
        H->>R:  DocumentOMAccessRepository.GetByDirectoryIdsAsync
        R->>X:  LINQ query
        X->>DB:  SELECT DocumentVaultOMAccess
        H->>R:  UserPropertyRelationshipRepository.GetByPropertyIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT WPOsdUserPropertiesRelations
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Track a download

Database work:  INSERT.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as DocumentVaultController
    end
    box rgb(253, 240, 228) Application
        participant H as TrackDocumentDownloadCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as DocumentDownload
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as DocumentDownloadRepository
        participant X as DocumentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Document database
    end
    User->>C:  POST /api/v1/documents/track-download
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>D:  DocumentDownload.Create(...), for each file
    alt one file
        rect rgb(214, 240, 214)
            H->>R:  AddAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT DocumentVault
        end
    else several files
        rect rgb(214, 240, 214)
            H->>R:  AddRangeAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT DocumentVault (one row per file)
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Open the document vault

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as DocumentVaultController
    end
    box rgb(253, 240, 228) Application
        participant H as GetDocumentVaultStructureQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant G as AzureBlobStorageService
        participant R as Repositories
        participant X as DocumentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Document database
    end
    User->>C:  GET /api/v1/documents/vault/{propertyId}
    C->>H:  HandleAsync(query)
    H->>H:  ValidateAndThrowAsync(query)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads four tables in four queries
        H->>R:  UserPropertyRelationshipRepository.GetByUserAndPropertyAsync
        R->>X:  LINQ query
        X->>DB:  SELECT WPOsdUserPropertiesRelations
        H->>R:  DirectoryRepository.GetByPropertyIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT DatumDirectory
        H->>R:  DocumentOMAccessRepository.GetByUserAndDirectoriesAsync
        R->>X:  LINQ query
        X->>DB:  SELECT DocumentVaultOMAccess
        H->>R:  DirectoryFileRepository.GetByDirectoryIdsAsync
        R->>X:  LINQ query
        X->>DB:  SELECT DatumDirectoryFile
    end
    H->>G:  GetSasUrlAsync(file), for files the user may open
    H-->>C:  result
    C-->>User:  HTTP response
```

## Get my access status

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as DocumentVaultController
    end
    box rgb(253, 240, 228) Application
        participant H as GetUserAccessStatusQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as DocumentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Document database
    end
    User->>C:  GET /api/v1/documents/access-status/{propertyId}
    C->>H:  HandleAsync(query)
    H->>H:  ValidateAndThrowAsync(query)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads three tables in three queries
        H->>R:  UserPropertyRelationshipRepository.GetByUserAndPropertyAsync
        R->>X:  LINQ query
        X->>DB:  SELECT WPOsdUserPropertiesRelations
        H->>R:  DirectoryRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT DatumDirectory
        H->>R:  DocumentOMAccessRepository.GetByUserAndDirectoryAsync
        R->>X:  LINQ query
        X->>DB:  SELECT DocumentVaultOMAccess
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Get my NDA status

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as DocumentVaultController
    end
    box rgb(253, 240, 228) Application
        participant H as CheckNdaStatusQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as DocumentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Document database
    end
    User->>C:  GET /api/v1/documents/nda-status/{propertyId}
    C->>H:  HandleAsync(query)
    H->>H:  ValidateAndThrowAsync(query)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>R:  AgreementRepository.GetByUserAndPropertyAsync
        R->>X:  LINQ query
        X->>DB:  SELECT NDATracker
        H->>R:  UserPropertyRelationshipRepository.GetByUserAndPropertyAsync
        R->>X:  LINQ query
        X->>DB:  SELECT WPOsdUserPropertiesRelations
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Download documents as a zip

A command that saves nothing in the database.  It writes only to blob storage.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as DocumentVaultController
    end
    box rgb(253, 240, 228) Application
        participant H as GenerateZipWithDocumentsCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant G as AzureBlobStorageService
        participant R as Repositories
        participant X as DocumentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Document database
    end
    User->>C:  POST /api/v1/documents/generate-zip
    C->>H:  HandleAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads four tables in four queries, to check what the user may open
        H->>R:  DirectoryFileRepository.GetByBlobPathsAsync
        R->>X:  LINQ query
        X->>DB:  SELECT DatumDirectoryFile
        H->>R:  DocumentOMAccessRepository.GetByUserAndDirectoriesAsync
        R->>X:  LINQ query
        X->>DB:  SELECT DocumentVaultOMAccess
        H->>R:  DirectoryRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT DatumDirectory
        H->>R:  UserPropertyRelationshipRepository.GetByUserAndPropertyAsync
        R->>X:  LINQ query
        X->>DB:  SELECT WPOsdUserPropertiesRelations
    end
    H->>G:  CreateZipAsync, UploadAsync, GetSasUrlAsync
    H-->>C:  result
    C-->>User:  HTTP response
```
