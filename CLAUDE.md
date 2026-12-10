# Planner

A self-hosted app for the web and Android, started from Essence's stack (same owner, same conventions). Its features are
still to come: for now it's a bare stack whose every part runs its plumbing.

- **Web:** Blazor WebAssembly (`src/Planner.Web`) served by nginx, which forwards `/api/` to the API.
- **Android:** MAUI Blazor Hybrid (`src/Planner.Mobile`), hosting the same pages (`src/Planner.UI`).
- **Server:** ASP.NET Core minimal API (`src/Planner.Api`), PostgreSQL with EF Core (`src/Planner.Data`), a one-shot migrator
  that creates the roles (`src/Planner.Migrator`), and a worker with no jobs yet (`src/Planner.Worker`).
- **Not yet:** features, the map (MapLibre comes back with the feature that needs it, with its Renovate rules), user
  accounts (a later session: they change the privacy section of the READMEs and docs/usage.md).
- **Privacy:** no analytics or trackers in the apps; the API only counts installations and browsers per day
  (docs/usage.md).

## Public repo

github.com/etiennex9/planner is public. Never write the owner's domain, home or LAN addresses, pool or dataset names, or
other details of their home setup in tracked files, docs or commit messages: use `<your domain>`, `<NAS address>`,
`POOL`. Secrets go in Actions secrets only.

## Git

- Check `git branch --show-current` before committing; never commit on `main`, which takes pull requests only.
- Never create or move `v*` or `android-*` tags: the publish and Android workflows own them.
- A pull request whose change only matters on the web (even one that touches `src/Planner.UI`) gets the **`web only`**
  label (`gh pr create --label "web only"`), so no Android release goes out; anything touching `src/Planner.Mobile`
  releases the app anyway. Say so in the reply; ask when unsure.

## Changes users notice

- Add an English and French entry to `changelog/` (no date: see changelog/README.md).
- README.md is a short hub for newcomers, mirrored in README.fr.md; operator docs go in the matching `docs/*.md`, listed in
  docs/README.md.
- Every text in `src/Planner.UI/Resources/Strings.resx` is also in `Strings.fr.resx`, and every Android string in
  `values/strings.xml` is in `values-fr` (`StringsTests`, `AndroidStringsTests`).
- The API's contract only grows (docs/api.md → API compatibility): installed apps run older UIs against it.

## Build and test

```bash
dotnet build Planner.slnx
dotnet test
dotnet build src/Planner.Mobile/Planner.Mobile.csproj -f net11.0-android
dotnet tool restore; dotnet ef migrations add <Name> --project src/Planner.Data --startup-project src/Planner.Data
```

.NET 11 only (the only SDK here). Warnings are errors; follow `.editorconfig` (file-scoped namespaces, `var`, `_camelCase`
fields). Comments and docs are plain, user-facing prose, as in Essence.

## Local stack

`docker compose up -d --build` (copy `.env.example` to `.env` first): app on 8091, API on 8090, metrics on 9474. The web dev
server is on 5183 (`dotnet watch` reload socket 5184), the API run with `dotnet run` on 5190 (metrics 9475). Essence may be
running on 8080, 8081, 9464, 5173 and 5174 at the same time: leave it alone.

To look at the web app, `preview_start` with `planner-web` (or `{url: "http://localhost:8091"}` for the Docker stack).

## Android

Check Android on the VM by default (`/vm`, preview `planner-vm`); use the phone (`/phone`, preview `planner-phone`) when the
user asks or for what the VM can't show, and ask the user to connect it rather than skipping the check. The VM is the
`Essence` AVD, shared with Essence; Planner's package is `io.github.etiennex9.planner`. The browser preview sends mouse
events only: test touch with adb swipes on the VM or the phone.

## Dependencies

Central versions in `Directory.Packages.props`; Renovate opens its pull requests on the 20th (docs/dependencies.md). Stay
on .NET 11.
