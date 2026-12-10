# Build context: the repository root (see docker-compose.yml).
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY Directory.Build.props Directory.Packages.props global.json .editorconfig ./
COPY src/Planner.Data/Planner.Data.csproj src/Planner.Data/
COPY src/Planner.Migrator/Planner.Migrator.csproj src/Planner.Migrator/
RUN dotnet restore src/Planner.Migrator/Planner.Migrator.csproj
COPY src/Planner.Data/ src/Planner.Data/
COPY src/Planner.Migrator/ src/Planner.Migrator/
RUN dotnet publish src/Planner.Migrator/Planner.Migrator.csproj --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/runtime:11.0 AS final
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "Planner.Migrator.dll"]
