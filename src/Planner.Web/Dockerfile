# Build context: the repository root (see docker-compose.yml).
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY Directory.Build.props Directory.Packages.props global.json .editorconfig ./
COPY src/Planner.Contracts/Planner.Contracts.csproj src/Planner.Contracts/
COPY src/Planner.UI/Planner.UI.csproj src/Planner.UI/
COPY src/Planner.Web/Planner.Web.csproj src/Planner.Web/
RUN dotnet restore src/Planner.Web/Planner.Web.csproj
COPY src/Planner.Contracts/ src/Planner.Contracts/
COPY src/Planner.UI/ src/Planner.UI/
COPY src/Planner.Web/ src/Planner.Web/
RUN dotnet publish src/Planner.Web/Planner.Web.csproj --configuration Release --no-restore --output /app \
    # appsettings.json is written at container start (see 40-planner-config.sh); drop the build-time copies.
    && rm /app/wwwroot/appsettings.json*

# The release notes (release.json, changelog-<month>.json), written from git history by tools/Planner.Release. The publish
# workflow passes them as the build context "release", which replaces this empty stage; a local build has none, so the
# app's Settings → About says it's a development version.
FROM scratch AS release

# A static site: nginx serves the published wwwroot, running as the image's non-root user.
FROM nginxinc/nginx-unprivileged:1.30-alpine AS final
COPY --from=build /app/wwwroot /usr/share/nginx/html
COPY --from=release / /usr/share/nginx/html/release/
COPY src/Planner.Web/nginx/default.conf /etc/nginx/conf.d/default.conf
COPY --chmod=755 src/Planner.Web/nginx/40-planner-config.sh /docker-entrypoint.d/
# The image listens on 8080.
EXPOSE 8080
