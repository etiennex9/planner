# Build context: the repository root (see docker-compose.yml).
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY Directory.Build.props Directory.Packages.props global.json .editorconfig ./
COPY src/Planner.Data/Planner.Data.csproj src/Planner.Data/
COPY src/Planner.Worker/Planner.Worker.csproj src/Planner.Worker/
RUN dotnet restore src/Planner.Worker/Planner.Worker.csproj
COPY src/Planner.Data/ src/Planner.Data/
COPY src/Planner.Worker/ src/Planner.Worker/
RUN dotnet publish src/Planner.Worker/Planner.Worker.csproj --configuration Release --no-restore --output /app

FROM mcr.microsoft.com/dotnet/runtime:11.0 AS final
# /data is the app's data folder, each kind of data in a subfolder. Created here so a new named volume mounted on /data
# inherits the app user's ownership.
RUN mkdir -p /data && chown -R "$APP_UID" /data
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "Planner.Worker.dll"]
