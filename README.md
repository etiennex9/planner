# Planner

[En français](README.fr.md)

Planner is a self-hosted app for the web and Android. Its first features are still to come: for now it's the groundwork
they'll be built on, a web app and an Android app that share their pages, a server of your own, and releases that reach
the apps by themselves.

## Your privacy

Planner runs on a server of your own, and has no accounts yet. The apps carry no analytics or trackers: the server only
counts how many installations and browsers use it each day, without keeping who they are
([Usage](docs/usage.md)).

## Get it

- **Run your own server** with Docker Compose ([Run it](docs/run-it.md)), or on TrueNAS ([Deploy](docs/deployment.md)).
- **The Android app** is on the repository's [Releases](../../releases), and updates itself. The first launch asks for
  your server's address.

## Documentation

| | |
|---|---|
| [Run it](docs/run-it.md) | Start everything with Docker Compose. |
| [Develop](docs/development.md) | Build, test, and work on the pages with hot reload. |
| [Architecture](docs/architecture.md) | The projects and what each one does. |
| [Deploy](docs/deployment.md) | The published images, TrueNAS, and rolling out each push automatically. |
| [All the guides](docs/README.md) | API, alerts, monitoring, usage, versions, dependencies and configuration. |

The web app and the Android app have their own pages: [src/Planner.Web](src/Planner.Web/README.md) and
[src/Planner.Mobile](src/Planner.Mobile/README.md).
