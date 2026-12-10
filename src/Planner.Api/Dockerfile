# Build context: the repository root (see docker-compose.yml).
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY Directory.Build.props Directory.Packages.props global.json .editorconfig ./
COPY src/Planner.Contracts/Planner.Contracts.csproj src/Planner.Contracts/
COPY src/Planner.Data/Planner.Data.csproj src/Planner.Data/
COPY src/Planner.Api/Planner.Api.csproj src/Planner.Api/
RUN dotnet restore src/Planner.Api/Planner.Api.csproj
COPY src/Planner.Contracts/ src/Planner.Contracts/
COPY src/Planner.Data/ src/Planner.Data/
COPY src/Planner.Api/ src/Planner.Api/
RUN dotnet publish src/Planner.Api/Planner.Api.csproj --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
# The GitHub repository (owner/name) the image is built from, which publish.yml passes: /app-updates/android offers its
# Android app's releases (AndroidReleases.cs). Empty in a local build, where that's off; AndroidUpdates__Repository overrides it.
ARG PLANNER_REPOSITORY=
ENV AndroidUpdates__Repository=${PLANNER_REPOSITORY}
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
# The API on 8080, and its metrics on 9464 (Metrics:Port, docs/monitoring.md): /metrics and /health/load, which the web
# container doesn't forward.
ENV ASPNETCORE_HTTP_PORTS=8080;9464
EXPOSE 8080 9464
ENTRYPOINT ["dotnet", "Planner.Api.dll"]
