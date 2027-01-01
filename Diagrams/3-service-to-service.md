# Service to service

## All calls between the services

All calls are HTTP.  Solid lines are business calls, dotted lines are sign-in and API key checks.  AuthService, ConfigurationService and StaticDataService call no other service.  No messages are sent through a queue.  The red call fails, because its endpoint does not exist.

```mermaid
flowchart LR
    Property[PropertyService]
    Content[ContentService]
    Document[DocumentService]
    UserDir[UserDirectoryService]
    Company[CompanyEnrichment]
    ApiKey[ApiKeyService]
    Auth[AuthService]
    Config[ConfigurationService]
    Static[StaticDataService]
    Property -->|"agents, admins, changed users"| UserDir
    Property -->|"user details by ID<br/>(endpoint is missing, 404)"| Auth
    Content -->|"site settings"| Auth
    Content -->|"which site is this?<br/>(only if its URL is set)"| Config
    Property -.->|"check token"| Auth
    Content -.->|"check token"| Auth
    Document -.->|"check token"| Auth
    UserDir -.->|"check token"| Auth
    Company -.->|"check token"| Auth
    ApiKey -.->|"check token"| Auth
    Property -.->|"check API key"| ApiKey
    Content -.->|"check API key"| ApiKey
    Document -.->|"check API key"| ApiKey
    UserDir -.->|"check API key"| ApiKey
    Company -.->|"check API key"| ApiKey
    linkStyle 1 stroke:#c0392b,stroke-width:2px
    classDef svc fill:#fde3cf,stroke:#c2570c,color:#431c04
    classDef base fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    classDef alone fill:#ececf1,stroke:#6b6b7b,color:#1f1f28,stroke-dasharray: 4 3
    class Property,Content,Document,Company,ApiKey svc
    class Auth,UserDir,Config base
    class Static alone
```

## Business calls and their endpoints

The same calls without the sign-in checks, with the exact endpoints.

```mermaid
flowchart LR
    Property[PropertyService]
    Content[ContentService]
    UserDir[UserDirectoryService]
    Auth[AuthService]
    Config[ConfigurationService]
    Property -->|"GET /api/v1/agents<br/>GET /api/v1/agents/child-site<br/>GET /api/v1/agents/by-username/#123;username#125;<br/>POST /api/v1/agents/by-ids<br/>GET /api/v1/agents/admin-ids<br/>GET /api/v1/agents/recently-modified"| UserDir
    Property -->|"POST /api/users/batch<br/>GET /api/users/#123;id#125;<br/>both are missing in AuthService"| Auth
    Property -->|"health check"| Auth
    Content -->|"GET /api/v1/configuration/#123;id#125;<br/>health check<br/>POST /api/v1/configuration/resolve, if ConfigurationService has no URL"| Auth
    Content -->|"POST /api/v1/configuration/resolve"| Config
    linkStyle 1 stroke:#c0392b,stroke-width:2px
    classDef svc fill:#fde3cf,stroke:#c2570c,color:#431c04
    classDef base fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    class Property,Content svc
    class Auth,UserDir,Config base
```

## Outside systems

Company data providers (DataScout and Google Maps) are empty stubs for now.  ContentService sends no email:  it only writes a log entry.

```mermaid
flowchart LR
    Auth[AuthService] -->|"email codes"| SendGrid
    Auth -->|"text message codes"| Twilio
    Property[PropertyService] -->|"emails to agents"| SendGrid
    Property -->|"search index"| Search[Azure AI Search]
    Document[DocumentService] -->|"files, zips, signed links"| Blob[Azure Blob Storage]
    Document -->|"read data from a PDF"| OpenAI
    Company[CompanyEnrichment] -.->|"not built yet"| Data[DataScout, Google Maps]
    classDef svc fill:#fde3cf,stroke:#c2570c,color:#431c04
    classDef ext fill:#ececf1,stroke:#6b6b7b,color:#1f1f28,stroke-dasharray: 4 3
    class Auth,Property,Document,Company svc
    class SendGrid,Twilio,Search,Blob,OpenAI,Data ext
```
