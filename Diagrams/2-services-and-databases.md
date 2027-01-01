# Services and databases

## Services and databases

Each arrow is a SQL Server login and what it may do.  Orange services write, blue services only read.  No service touches a database outside its own group.

```mermaid
flowchart LR
    Auth[AuthService]
    UserDir[UserDirectoryService]
    Config[ConfigurationService]
    Content[ContentService]
    Static[StaticDataService]
    Property[PropertyService]
    Document[DocumentService]
    ApiKey[ApiKeyService]
    Company[CompanyEnrichment]
    IdentityDb[("Identity<br/>17 tables")]
    ContentDb[("Content<br/>30 tables")]
    PropertyDb[("Property<br/>19 tables")]
    DocumentDb[("Document<br/>7 tables")]
    ApiKeyDb[("ApiKey<br/>5 tables")]
    EnrichmentDb[("Enrichment<br/>1 table")]
    Auth ==>|"reads and writes all tables"| IdentityDb
    UserDir -.->|"reads 4 tables, not passwords"| IdentityDb
    Config -->|"reads Configurations,<br/>updates 2 columns"| IdentityDb
    Content ==>|"reads and writes all tables"| ContentDb
    Static -.->|"reads 17 lookup tables"| ContentDb
    Property ==>|"reads and writes"| PropertyDb
    Document ==>|"reads and writes"| DocumentDb
    ApiKey ==>|"reads and writes"| ApiKeyDb
    Company ==>|"reads and writes"| EnrichmentDb
    classDef writes fill:#fde3cf,stroke:#c2570c,color:#431c04
    classDef reads fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    classDef db fill:#cfe6d0,stroke:#2c6b33,color:#12330f
    class Auth,Config,Content,Property,Document,ApiKey,Company writes
    class UserDir,Static reads
    class IdentityDb,ContentDb,PropertyDb,DocumentDb,ApiKeyDb,EnrichmentDb db
```
