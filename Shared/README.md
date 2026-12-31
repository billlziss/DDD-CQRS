# ZissCorp.Shared NuGet Packages

Shared libraries for ZissCorp microservices, published as NuGet packages to Azure Artifacts.

## Packages

| Package | Description |
|---------|-------------|
| **ZissCorp.Shared.Domain** | DDD building blocks (domain events, aggregate roots, unit of work) |
| **ZissCorp.Shared.Application** | Application layer (pagination). Depends on Domain. |
| **ZissCorp.Shared.Infrastructure** | Infrastructure (e.g. domain event dispatcher). Depends on Application, Domain. |
| **ZissCorp.Shared.Gateway** | CORS, correlation IDs, and sign-in and API key checks |
| **ZissCorp.Shared.Api** | API infrastructure (Result pattern, base controller, request logging). Depends on ZissCorp.Shared.Gateway. |
| **ZissCorp.Shared.KeyVault** | Azure Key Vault configuration extensions |
| **ZissCorp.Shared.Caching** | Caching abstraction and IMemoryCache |

### Turning CORS off behind Azure API Management

Set `Cors:Enabled` to `false` (as an environment variable, `Cors__Enabled=false`) once API Management answers CORS. It is on by default. The sign-in and API key checks have no such setting, so a request that reaches a service directly is still checked.

---

## Steps you need to do (Azure & CLI)

### 1. Create the Azure Artifacts NuGet feed

**Azure DevOps (browser):**

1. Go to your project → **Artifacts** → **Create feed**.
2. Name the feed (e.g. `DatumFeed` or `Datum-Shared`).
3. Choose visibility (organization or project).
4. Create the feed.

**Note the feed URL** (e.g. `https://pkgs.dev.azure.com/<YourOrg>/<YourProject>/_packaging/<FeedName>/nuget/v3/index.json`). You’ll use it in `nuget.config` and for `dotnet nuget add source`.

---

### 2. Update feed URL in the repo

Replace placeholders in these files with your org/project/feed name:

- **`Microservices/Shared/nuget.config`**  
  Replace `OrganizationName` and `FeedName` in the `DatumFeed` entry.

- **`Microservices/nuget.config`**  
  Same replacement for the `DatumFeed` entry.

Example (project-scoped feed):

```xml
<add key="DatumFeed" value="https://pkgs.dev.azure.com/MyOrg/MyProject/_packaging/DatumFeed/nuget/v3/index.json" protocolVersion="3" />
```

Organization-scoped:

```xml
<add key="DatumFeed" value="https://pkgs.dev.azure.com/MyOrg/_packaging/DatumFeed/nuget/v3/index.json" protocolVersion="3" />
```

---

### 3. First-time publish (get packages into the feed)

**Option A – Azure Pipeline (recommended)**

1. In Azure DevOps, create a **new pipeline**:
   - Use the YAML file: `Microservices/Infrastructure/azure-pipelines/shared-nuget-publish.yml`.
2. Set the pipeline variable **`NUGET_FEED_NAME`** to your feed name (e.g. `DatumFeed`).  
   For a project-scoped feed use `ProjectName/FeedName` (e.g. `MyProject/DatumFeed`).
3. Optionally set **`PACKAGE_VERSION`** (default is `1.0.0`).
4. Run the pipeline (manually or on push to `Microservices/Shared/**`).

The pipeline will pack and push in order: Domain → Application → Infrastructure → Api, KeyVault, Caching.

**Option B – CLI (manual)**

From the repo root, with the feed URL and auth set up:

```bash
# 1. Add feed and authenticate (use Azure Artifacts Credential Provider or PAT)
dotnet nuget add source "https://pkgs.dev.azure.com/<Org>/_packaging/<FeedName>/nuget/v3/index.json" --name DatumFeed

# 2. Go to Shared folder
cd Microservices/Shared
mkdir -p nupkgs

# 3. Pack and push in order (use 1.0.0 or your version)
V=1.0.0

dotnet pack ZissCorp.Shared.Domain/ZissCorp.Shared.Domain.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet nuget push nupkgs/ZissCorp.Shared.Domain.*.nupkg --source DatumFeed --api-key az --skip-duplicate

dotnet restore ZissCorp.Shared.sln
dotnet pack ZissCorp.Shared.Application/ZissCorp.Shared.Application.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet nuget push nupkgs/ZissCorp.Shared.Application.*.nupkg --source DatumFeed --api-key az --skip-duplicate

dotnet restore ZissCorp.Shared.sln
dotnet pack ZissCorp.Shared.Infrastructure/ZissCorp.Shared.Infrastructure.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet nuget push nupkgs/ZissCorp.Shared.Infrastructure.*.nupkg --source DatumFeed --api-key az --skip-duplicate

dotnet pack ZissCorp.Shared.Gateway/ZissCorp.Shared.Gateway.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet pack ZissCorp.Shared.Api/ZissCorp.Shared.Api.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet pack ZissCorp.Shared.KeyVault/ZissCorp.Shared.KeyVault.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet pack ZissCorp.Shared.Caching/ZissCorp.Shared.Caching.csproj -c Release -p:PackageVersion=$V -o nupkgs
dotnet nuget push nupkgs/*.nupkg --source DatumFeed --api-key az --skip-duplicate
```

In Azure Pipeline, use the built-in auth (e.g. `NuGetAuthenticate@1`) instead of `--api-key az` on the agent.

---

### 4. Consuming the packages in another project

**Add the feed** (if not already in a parent `nuget.config`):

```bash
dotnet nuget add source "https://pkgs.dev.azure.com/<Org>/<Project>/_packaging/<FeedName>/nuget/v3/index.json" --name DatumFeed
```

**Install packages:**

```bash
dotnet add package ZissCorp.Shared.Domain --version 1.0.0
dotnet add package ZissCorp.Shared.Application --version 1.0.0
dotnet add package ZissCorp.Shared.Api --version 1.0.0
# add others as needed: ZissCorp.Shared.KeyVault, ZissCorp.Shared.Caching, ZissCorp.Shared.Infrastructure
```

Or in the `.csproj`:

```xml
<PackageReference Include="ZissCorp.Shared.Api" Version="1.0.0" />
<PackageReference Include="ZissCorp.Shared.KeyVault" Version="1.0.0" />
<PackageReference Include="ZissCorp.Shared.Application" Version="1.0.0" />
<PackageReference Include="ZissCorp.Shared.Domain" Version="1.0.0" />
<PackageReference Include="ZissCorp.Shared.Infrastructure" Version="1.0.0" />
<PackageReference Include="ZissCorp.Shared.Caching" Version="1.0.0" />
```

**Pipeline:** Ensure the feed is available (e.g. `nuget.config` in repo with correct feed URL and a step like `NuGetAuthenticate@1` or restore that uses the feed).

---

## Versioning

- **Current version** is set in `Microservices/Shared/Directory.Build.props` (`<Version>1.0.0</Version>`).
- To release a new version: update `Version` in `Directory.Build.props` (e.g. `1.0.1`, `1.1.0`, `2.0.0`) and run the publish pipeline (or CLI steps) again.
- In the Azure pipeline you can override with variable **`PACKAGE_VERSION`** instead of changing the file.

---

## Building and packing locally

From `Microservices/Shared`:

```bash
# Restore (needs feed with Domain already published for Application/Infrastructure)
dotnet restore ZissCorp.Shared.sln

# Build
dotnet build ZissCorp.Shared.sln -c Release

# Pack all (output in nupkgs/)
dotnet pack ZissCorp.Shared.sln -c Release -o nupkgs
```

**Note:** `ZissCorp.Shared.Application` and `ZissCorp.Shared.Infrastructure` depend on other ZissCorp.Shared packages via NuGet. So the feed must already contain `ZissCorp.Shared.Domain` (and for Infrastructure, `ZissCorp.Shared.Application`) before restore will succeed. Publish Domain (and then Application) once using the steps above.
