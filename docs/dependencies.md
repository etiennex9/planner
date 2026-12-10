# Dependencies

[Planner](../README.md) › [Documentation](README.md) › Dependencies

What Planner is built on, where each version is set, and how it stays up to date: [Renovate](https://docs.renovatebot.com)
opens pull requests for new versions once a month, and right away for security fixes.

## Where versions are set

| What | Where | Kept up to date by |
|---|---|---|
| NuGet packages | [Directory.Packages.props](../Directory.Packages.props), for every project | Renovate |
| `dotnet-ef` | [.config/dotnet-tools.json](../.config/dotnet-tools.json) | Renovate |
| .NET SDK and runtime | The Dockerfiles' `mcr.microsoft.com/dotnet/*:11.0` and the workflows' `11.0.x` | Themselves: each build takes the latest .NET 11 patch |
| nginx | [Planner.Web's Dockerfile](../src/Planner.Web/Dockerfile), `1.30-alpine`: patches come with each build | Renovate, for the next stable line |
| PostgreSQL | `postgres:18` in [docker-compose.yml](../docker-compose.yml) and the TrueNAS app: patches come with each pull | By hand, for a new major |
| GitHub Actions | The workflows, by major version (`@v7`) | Renovate |

## Renovate

**Setting it up.** Install the [Renovate GitHub app](https://github.com/apps/renovate) on the repository (free). It reads
[.github/renovate.json5](../.github/renovate.json5), opens a **Dependency Dashboard** issue that lists every dependency and
what's pending, and keeps it current.

**When.** On the 20th of each month, after Microsoft's monthly .NET patches (the second Tuesday), for versions at least 3
days old. A version that fixes a known vulnerability ([OSV](https://osv.dev)) gets its pull request right away, labelled
`security`.

**Its pull requests.**

- *Android app packages*: what the Android app is built with (MAUI, `Components.Web`, `Localization`). Merging
  it releases the app ([Versions](versions.md#android-app-releases)); the pull request's APK is there to try first.
- *Server and test packages*: everything else from NuGet, labelled **`web only`** so that merging doesn't release the
  Android app.
- *Docker base images*: nginx's next stable line (an even minor), and the digests of any image pinned to one.
- A new major version, such as Scalar 3, gets a pull request of its own.
- *GitHub Actions*, when one has a new major.

The checks run on each pull request as on any other. Merge when they pass; close one to skip that version (Renovate
won't offer it again, and the dashboard can reopen it).

**What it leaves alone.** .NET 12 and the packages that follow it: .NET 11 is supported to November 2028, and moving to
the next .NET is a change of its own (the target framework, the packages, the images, the workflows and Visual Studio).
A new PostgreSQL major, which needs the data upgraded (`pg_upgrade` or a dump and restore). A new JDK for the Android
build, which .NET for Android decides.
