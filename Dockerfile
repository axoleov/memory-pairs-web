# Memory Pairs — web build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first so source changes do not invalidate the package layer
COPY src/MemoryPairs.Core/MemoryPairs.Core.csproj src/MemoryPairs.Core/
COPY src/MemoryPairs.Components/MemoryPairs.Components.csproj src/MemoryPairs.Components/
COPY src/MemoryPairs.Web/MemoryPairs.Web.csproj src/MemoryPairs.Web/
RUN dotnet restore src/MemoryPairs.Web/MemoryPairs.Web.csproj

COPY . .
# Full source is present by now, so let publish re-run restore: restoring the bare
# .csproj files only (the cached layer above) does not produce the framework static
# web assets, and publishing from that state silently drops wwwroot/_framework.
RUN dotnet publish src/MemoryPairs.Web/MemoryPairs.Web.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
EXPOSE 8080
# Render passes the port in $PORT; Program.cs listens on it when set.
ENTRYPOINT ["dotnet", "MemoryPairs.Web.dll"]
