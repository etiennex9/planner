# Documentation

[Planner](../README.md) › Documentation

What Planner is, is on the [main page](../README.md) ([en français](../README.fr.md)). These pages are for running it,
building it and working on it.

## Guides

| | |
|---|---|
| [Run it](run-it.md) | Start everything with Docker Compose, and a few requests to try. |
| [Develop](development.md) | Build and test, add a migration, work on the pages with hot reload. |
| [Architecture](architecture.md) | The projects and the tests, and what each one does. |
| [API](api.md) | Every endpoint, and how the API stays compatible with older apps. |
| [Deploy](deployment.md) | The published images, TrueNAS, and rolling out each push automatically. |
| [Alerts](alerts.md) | Being told when the app is down or slows down, with Uptime Kuma. |
| [Monitoring](monitoring.md) | How the app holds up under load, in Grafana. |
| [Usage](usage.md) | Counting who uses the apps without analytics in them, and the Grafana dashboard. |
| [Versions](versions.md) | Date versions, changelog entries, release tags, and the Android app's releases. |
| [Dependencies](dependencies.md) | Where each version is set, and Renovate's monthly pull requests that keep them up to date. |
| [Configuration](configuration.md) | The settings and their defaults. |

The web app and the Android app have their own pages: [src/Planner.Web](../src/Planner.Web/README.md) and
[src/Planner.Mobile](../src/Planner.Mobile/README.md).

## Design plans

How the big features were designed, and why, as written before they were built: [plans](plans/README.md). The guides
above say how things are now.
