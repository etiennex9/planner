# Architecture

[Planner](../README.md) › [Documentation](README.md)

A web app and an Android app that share their pages, an HTTP API in front of PostgreSQL, and a worker for background
jobs. Its features are still to come: for now every part runs its plumbing (health, metrics, usage counts, releases and
updates), and the pages are a home page and Settings.

| Project | What it does |
|---|---|
| `src/Planner.Data` | EF Core model and migrations, on PostgreSQL with snake_case names. For now it holds only the usage counts (see [Usage](usage.md)). Shared by every app. |
| `src/Planner.Worker` | The background jobs' host, as the `planner_writer` role. It has no job yet. |
| `src/Planner.Api` | ASP.NET Core minimal API (read-only DB role), OpenAPI + Scalar UI. `/client-config` for the apps, `/app-updates/android` for the Android app's updates. Counts who uses the apps, as a role of its own (see [Usage](usage.md)). Says how it behaves under load, on a port of its own: `/metrics` for Prometheus and `/health/load` for Uptime Kuma (see [Monitoring](monitoring.md)). |
| `src/Planner.Migrator` | One-shot: applies migrations, creates the `planner_writer` / `planner_reader` / `planner_usage` roles and grants them. |
| `src/Planner.Contracts` | The API's response records and the release notes', shared by the API, the UI and the release tool. No dependencies. |
| `src/Planner.UI` | Razor class library: the pages (`Pages/`), their frame (`Layout/MainLayout.razor`), and what's behind them: the theme and the language (`Services/ThemeSetting.cs`, `LanguageSetting.cs`), the release notes and the check for a new release, the API client. Shared by the web app and the Android app. |
| `src/Planner.Web` | Blazor WebAssembly host for `Planner.UI`, served as static files by nginx, which also forwards `/api/` to the API. See [its README](../src/Planner.Web/README.md). |
| `src/Planner.Mobile` | The Android app: a .NET MAUI Blazor Hybrid host for `Planner.UI`, with its own server, its updates, and scaffolds for background jobs, notifications and widgets. Not in `Planner.slnx`: see [its README](../src/Planner.Mobile/README.md). |
| `tools/Planner.Release` | Run by the publish and Android workflows: dates each release by the day it landed on `main` and writes the apps' changelog (see [Versions](versions.md)). |
| `tests/Planner.Api.Tests` | xUnit tests of the API in memory (WebApplicationFactory, no database): `/alive`, `/health` without a database, Scalar and the OpenAPI document, the connection string required; `/client-config`; the Android app's releases offered after their hold; the usage counts (which requests count, the installation's hash and the build, browsers and their systems, the day's secret, once a day per installation or visitor, a failed write tried again, off without its connection string); the load (`/health/load`'s window and verdicts, each request's app, the metrics port and what answers there); the migrations matching the model. |
| `tests/Planner.UI.Tests` | xUnit unit tests: the theme and the language as kept on the web and in the app, the API client (a server that can't be reached, as Android's handler says it, is a failed call), the server address and its probe, the app's `planner://` links and restored pages, the preferences kept per server, the release notes and the check for a new release, the app's releases, and every text in English and French (the pages' and Android's). |
| `tests/Planner.Release.Tests` | xUnit unit tests: release days, changelog dating and pages, and every entry in `changelog/`. |
