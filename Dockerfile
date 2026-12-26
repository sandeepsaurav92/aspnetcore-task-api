# ============================================================
# Multi-stage Dockerfile
# Idea: stage 1 builds the app with the full .NET SDK (big image).
# Stage 2 copies only the published output into a small runtime image,
# so the final image stays small and does not contain source code or SDK.
# ============================================================

# ---- Stage 1: build ----
# Start from the official .NET 8 SDK image. "AS build" names this stage.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy only the project file first and restore NuGet packages.
# Docker caches this layer, so packages are not downloaded again
# on every build unless the .csproj file changes.
COPY TaskTracker.Api/TaskTracker.Api.csproj TaskTracker.Api/
RUN dotnet restore TaskTracker.Api/TaskTracker.Api.csproj

# Now copy the rest of the source code and publish a Release build.
COPY TaskTracker.Api/ TaskTracker.Api/
RUN dotnet publish TaskTracker.Api/TaskTracker.Api.csproj -c Release -o /app/publish --no-restore

# ---- Stage 2: runtime ----
# Start fresh from the small ASP.NET Core runtime image (no SDK).
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Copy the published app from the build stage into this image.
COPY --from=build /app/publish .

# The app listens on port 8080 inside the container.
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Run as the built-in non-root user instead of root (safer).
USER $APP_UID

# Command that runs when the container starts.
ENTRYPOINT ["dotnet", "TaskTracker.Api.dll"]
