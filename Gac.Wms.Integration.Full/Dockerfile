# Stage 1: Base runtime image  = (lightweight runtime image (for running the API))
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80

# Stage 2: Build and publish = (full SDK image (used for restoring, building, publishing))
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy everything
COPY . .

# Restore dependencies for the API project
RUN dotnet restore "src/Gac.Wms.Api/Gac.Wms.Api.csproj"

# Build and publish the API
RUN dotnet publish "src/Gac.Wms.Api/Gac.Wms.Api.csproj" -c Release -o /app/publish

# Stage 3: Final runtime image = (only includes the published output (small and efficient))
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Gac.Wms.Api.dll"]
