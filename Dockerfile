# Multi-stage Dockerfile for .NET 8.0 microservices
# This is a base Dockerfile that can be used by all microservices
# Each microservice should have its own Dockerfile that extends this or uses similar pattern

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy solution and project files for restore
COPY ["Microservices/Shared/ZissCorp.Shared.Gateway/ZissCorp.Shared.Gateway.csproj", "Microservices/Shared/ZissCorp.Shared.Gateway/"]
COPY ["Microservices/Shared/ZissCorp.Shared.Api/ZissCorp.Shared.Api.csproj", "Microservices/Shared/ZissCorp.Shared.Api/"]
COPY ["Microservices/Shared/ZissCorp.Shared.KeyVault/ZissCorp.Shared.KeyVault.csproj", "Microservices/Shared/ZissCorp.Shared.KeyVault/"]
COPY ["Microservices/Shared/ZissCorp.Shared.Domain/ZissCorp.Shared.Domain.csproj", "Microservices/Shared/ZissCorp.Shared.Domain/"]
COPY ["Microservices/Shared/ZissCorp.Shared.Infrastructure/ZissCorp.Shared.Infrastructure.csproj", "Microservices/Shared/ZissCorp.Shared.Infrastructure/"]
COPY ["Microservices/Shared/ZissCorp.Shared.Application/ZissCorp.Shared.Application.csproj", "Microservices/Shared/ZissCorp.Shared.Application/"]
COPY ["Microservices/Shared/ZissCorp.Shared.Caching/ZissCorp.Shared.Caching.csproj", "Microservices/Shared/ZissCorp.Shared.Caching/"]

# Restore shared projects
RUN dotnet restore "Microservices/Shared/ZissCorp.Shared.Api/ZissCorp.Shared.Api.csproj"
RUN dotnet restore "Microservices/Shared/ZissCorp.Shared.KeyVault/ZissCorp.Shared.KeyVault.csproj"
RUN dotnet restore "Microservices/Shared/ZissCorp.Shared.Domain/ZissCorp.Shared.Domain.csproj"
RUN dotnet restore "Microservices/Shared/ZissCorp.Shared.Infrastructure/ZissCorp.Shared.Infrastructure.csproj"
RUN dotnet restore "Microservices/Shared/ZissCorp.Shared.Application/ZissCorp.Shared.Application.csproj"
RUN dotnet restore "Microservices/Shared/ZissCorp.Shared.Caching/ZissCorp.Shared.Caching.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src"

FROM build AS publish
ARG SERVICE_NAME
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Microservices/${SERVICE_NAME}/${SERVICE_NAME}.API/${SERVICE_NAME}.API.csproj" \
    -c ${BUILD_CONFIGURATION} \
    -o /app/publish \
    --no-restore

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "${SERVICE_NAME}.API.dll"]

