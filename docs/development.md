# Develop

[Planner](../README.md) › [Documentation](README.md)

Requires the .NET 11 SDK (Visual Studio 18.13 or later brings it).

```bash
dotnet build
dotnet test
```

`dotnet test` runs on Microsoft.Testing.Platform (opted in via `global.json`). Both leave out the Android app, which needs
the MAUI Android workload: [src/Planner.Mobile](../src/Planner.Mobile/README.md) says how to build it. Warnings are
errors, and `.editorconfig` holds the code style.

To add a migration after changing the model (`src/Planner.Data/PlannerDbContext.cs`):

```bash
dotnet tool restore
dotnet ef migrations add <Name> --project src/Planner.Data --startup-project src/Planner.Data
```

`MigrationsTests` fails until the model and the migrations agree. A new table is granted to the reader and the writer by
the migrator (`src/Planner.Migrator/RoleProvisioner.cs`); the writer gets no `DELETE` unless a feature grants it there.

To work on the pages, run the back end in Docker and the web app with hot reload; it opens on <http://localhost:5183>, an
origin the API already allows:

```bash
docker compose up -d postgres migrate api
```

```bash
dotnet watch --project src/Planner.Web
```

To run an app outside Docker, give it a connection string, e.g.
`ConnectionStrings__Planner="Host=localhost;Database=planner;Username=planner_writer;Password=…"`. In the Development
environment, logs are plain text. The API run with `dotnet run` listens on <http://localhost:5190>, and its metrics on
9475.

## Text

Every text the pages show is in `src/Planner.UI/Resources/Strings.resx` (English) and `Strings.fr.resx` (French), and
what Android shows of the app in `src/Planner.Mobile/Platforms/Android/Resources/values/strings.xml` and `values-fr`.
`StringsTests` and `AndroidStringsTests` fail when a text is missing in one language.

## A new page

Pages live in `src/Planner.UI/Pages` with an `@page` route, inside `Layout/MainLayout.razor`. The Android app opens and
restores only the pages and query parameters listed in `src/Planner.UI/App/AppLinks.cs`: add a new page there too.
