# Stage 1: Build with .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

ARG BUILD_CONFIGURATION=Release

WORKDIR /src

# Copy the BackendApi and Domain projects into the container
COPY BackendApi/BackendApi.csproj BackendApi/
COPY Domain/Domain.csproj Domain/

# Restore the dependencies for both projects
RUN dotnet restore BackendApi/BackendApi.csproj

# Copy the rest of the files
COPY . .

# Publish the BackendApi project
RUN dotnet publish BackendApi/BackendApi.csproj -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


# Stage 2: Run app
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "BackendApi.dll"]
