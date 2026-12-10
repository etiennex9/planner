# Configuration

[Planner](../README.md) › [Documentation](README.md)

Every setting can be overridden with environment variables (`Section__Key`).

| Setting | Default | |
|---|---|---|
| `ConnectionStrings:Planner` | (required) | The api's connection as the `planner_reader` role, the worker's as `planner_writer`. Neither starts without it. |
| `ConnectionStrings:Usage` | (none) | The api's connection as the `planner_usage` role, which writes the usage counts ([Usage](usage.md)). Empty: nothing is counted. |
| `ConnectionStrings:Admin` | (required) | The migrator's, as the database's owner. |
| `Roles:WriterPassword` / `ReaderPassword` | (required) | The migrator's: the `planner_writer` and `planner_reader` roles' passwords, set again at each start. |
| `Roles:UsagePassword` | (none) | The migrator's: the `planner_usage` role's password. Empty: no such role is created. |
| `AndroidUpdates:Repository` | the image's (`PLANNER_REPOSITORY`) | The GitHub repository (`owner/name`) whose releases carry the Android app, which `/app-updates/android` offers ([API](api.md)). Empty: off, and the apps ask GitHub themselves. |
| `AndroidUpdates:HoldMinutes` / `PollMinutes` | 10 / 5 | How long a release is on GitHub before the server offers it, and how often GitHub's releases are read. |
| `Health:Load:WindowMinutes` | 5 | The last minutes `/health/load` judges ([Monitoring](monitoring.md)), from 1 to 60. |
| `Health:Load:MinRequests` | 30 | Fewer requests in the window are never judged. |
| `Health:Load:MaxP95Milliseconds` / `MaxServerErrorPercent` / `MaxRejectedPercent` | 1000 / 5 / 5 | `/health/load` fails (`slow`, `server errors`, `rate limited`) when 1 request in 20 took longer, or more requests than this share ended in a 5xx but 503, or got a 429. 0 turns a rule off. |
| `Metrics:Port` | 9464 | The api's port for `/metrics` and `/health/load` ([Monitoring](monitoring.md)), which answer there only. The image listens on it (`ASPNETCORE_HTTP_PORTS` `8080;9464`): change both. 0: off. |
| `RateLimiting:PermitLimit` / `WindowSeconds` | 120 / 60 | Requests per client IP and window. |
| `Cors:AllowedOrigins` | none (`http://localhost:5183` in Development) | Origins allowed to call the API from a browser, or `*`. In Compose, `CORS_ORIGIN` from `.env`. |

The web container takes `PLANNER_API_BASE_URL` (`/api/`): the API as the browser reaches it
([src/Planner.Web](../src/Planner.Web/README.md#docker)).
