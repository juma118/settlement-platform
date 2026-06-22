# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Restore (layer-cached on csproj changes only)
COPY SettlementPlatform.sln ./
COPY src/SettlementPlatform.Domain/*.csproj src/SettlementPlatform.Domain/
COPY src/SettlementPlatform.Application/*.csproj src/SettlementPlatform.Application/
COPY src/SettlementPlatform.Infrastructure/*.csproj src/SettlementPlatform.Infrastructure/
COPY src/SettlementPlatform.Api/*.csproj src/SettlementPlatform.Api/
COPY tests/SettlementPlatform.Tests/*.csproj tests/SettlementPlatform.Tests/
RUN dotnet restore src/SettlementPlatform.Api/SettlementPlatform.Api.csproj

# Publish
COPY . .
RUN dotnet publish src/SettlementPlatform.Api/SettlementPlatform.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "SettlementPlatform.Api.dll"]
