# Dockerfile for PropertyService
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Install curl for healthchecks and Azure CLI for Key Vault authentication
RUN apt-get update && \
    apt-get install -y --no-install-recommends \
    curl \
    ca-certificates \
    gnupg \
    lsb-release && \
    curl -sL https://aka.ms/InstallAzureCLIDeb | bash && \
    apt-get clean && \
    rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy shared projects first for better layer caching
COPY ["Shared/ZissCorp.Shared.Gateway/ZissCorp.Shared.Gateway.csproj", "Shared/ZissCorp.Shared.Gateway/"]
COPY ["Shared/ZissCorp.Shared.Api/ZissCorp.Shared.Api.csproj", "Shared/ZissCorp.Shared.Api/"]
COPY ["Shared/ZissCorp.Shared.KeyVault/ZissCorp.Shared.KeyVault.csproj", "Shared/ZissCorp.Shared.KeyVault/"]
COPY ["Shared/ZissCorp.Shared.Domain/ZissCorp.Shared.Domain.csproj", "Shared/ZissCorp.Shared.Domain/"]
COPY ["Shared/ZissCorp.Shared.Infrastructure/ZissCorp.Shared.Infrastructure.csproj", "Shared/ZissCorp.Shared.Infrastructure/"]
COPY ["Shared/ZissCorp.Shared.Application/ZissCorp.Shared.Application.csproj", "Shared/ZissCorp.Shared.Application/"]
COPY ["Shared/ZissCorp.Shared.Caching/ZissCorp.Shared.Caching.csproj", "Shared/ZissCorp.Shared.Caching/"]

# Copy PropertyService projects
COPY ["PropertyService/PropertyService.Domain/PropertyService.Domain.csproj", "PropertyService/PropertyService.Domain/"]
COPY ["PropertyService/PropertyService.Application/PropertyService.Application.csproj", "PropertyService/PropertyService.Application/"]
COPY ["PropertyService/PropertyService.Infrastructure/PropertyService.Infrastructure.csproj", "PropertyService/PropertyService.Infrastructure/"]
COPY ["PropertyService/PropertyService.API/PropertyService.API.csproj", "PropertyService/PropertyService.API/"]
COPY ["PropertyService/PropertyService.sln", "PropertyService/"]

# Restore dependencies
RUN dotnet restore "PropertyService/PropertyService.sln"

# Copy everything else
COPY . .

# Build and publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
# Restore again after all files are copied to ensure everything is up to date
RUN dotnet restore "PropertyService/PropertyService.sln"
# Build the project (allow restore if needed to ensure all dependencies are resolved)
RUN dotnet build "PropertyService/PropertyService.API/PropertyService.API.csproj" \
    -c ${BUILD_CONFIGURATION}
# Publish the built project (use --no-build since we already built)
RUN dotnet publish "PropertyService/PropertyService.API/PropertyService.API.csproj" \
    -c ${BUILD_CONFIGURATION} \
    -o /app/publish \
    --no-build

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PropertyService.API.dll"]

