# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
# Copy main project
COPY task/task.csproj ./task/
# Copy library projects
COPY Task.Application/Task.Application.csproj ./Task.Application/
COPY Task.Domain/Task.Domain.csproj ./Task.Domain/
COPY Task.Infrastructure/Task.Infrastructure.csproj ./Task.Infrastructure/
# Copy solution file for better dependency resolution
COPY test-task.sln .

# Restore dependencies
RUN dotnet restore test-task.sln

# Copy everything else and build
COPY task/ ./task/
COPY Task.Application/ ./Task.Application/
COPY Task.Domain/ ./Task.Domain/
COPY Task.Infrastructure/ ./Task.Infrastructure/

RUN dotnet publish task/task.csproj -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Copy published files
COPY --from=build /app/publish .

# Create directory for files
RUN mkdir -p /app/files

# Expose ports
EXPOSE 8080
EXPOSE 8081

# Set entrypoint
ENTRYPOINT ["dotnet", "task.dll"]