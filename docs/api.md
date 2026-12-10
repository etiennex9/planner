# API

[Planner](../README.md) › [Documentation](README.md)

| Endpoint | |
|---|---|
| `GET /client-config` | What the apps need of the deployment's settings: for now `app`, always `planner`. The Android app's server screen asks it to check that an address is a Planner server, and each page asks it once as it opens. |
| `GET /app-updates/android?repository` | The Android app's release to update to, in GitHub's own names (`tag_name`, `html_url`, `published_at`, `assets` with the APK's `name`, `browser_download_url`, `size` and `digest`): the newest of the repository's releases once it has been out `AndroidUpdates:HoldMinutes` (10), else the one before. 404 when `repository` (the app's `owner/name`) isn't this server's, or it follows none; 503 before GitHub first answered. The app then asks GitHub. See [Updates through the server](../src/Planner.Mobile/README.md#updates-through-the-server). |
| `GET /health` | 200 when the database answers, else 503, with each check (`database`) and its status. |
| `GET /alive` | 200 while the API runs, whatever the database says: the web container's healthcheck asks it through its `/api/`. |
| `GET /scalar` | The interactive docs, from the OpenAPI document at `/openapi/v1.json`. `/` leads there. |

Errors are ProblemDetails. Requests are rate limited per client IP (`RateLimiting:PermitLimit` per
`RateLimiting:WindowSeconds`, 120/60 s by default); a 429 says when to try again (`Retry-After`). `/health` and `/alive`
aren't limited, so that a monitor never reads a 429 as the app failing, and are left out of the load's figures. Those
figures, `/metrics` and `/health/load`, are on another port, which the web container doesn't forward
([Monitoring](monitoring.md)). The `X-Forwarded-For`, `-Proto` and `-Prefix` headers are trusted from private networks
only, where the web container that forwards `/api/` lives; that container in turn takes the client's address from a
reverse proxy on a private network. Allowed CORS origins come from `Cors:AllowedOrigins`: in Compose, `CORS_ORIGIN` from
`.env`. The web container needs none, since the app calls the API through its own `/api/`. With
`ConnectionStrings:Usage` set, the API counts which installations of the Android app and which browsers call it, per day
([Usage](usage.md)).

## API compatibility

The web app always runs the UI its server serves, but an installed Android app runs the UI it was built with against the
live API, for as long as it isn't updated, and a newer app may meet an older self-hosted API. So the API's contract (its
paths, parameters and answers, `src/Planner.Contracts`) only grows:

- **Allowed:** new endpoints; new optional parameters whose default keeps the old behaviour; new response fields that are
  nullable or have a default.
- **Never:** removing or renaming a field or a parameter; changing its type, unit or meaning; making a parameter
  required; narrowing the range a parameter accepts.
- **Clients** tolerate values they don't know in enum-like strings: they show them as they are or leave them out, and
  don't fail.
- **A breaking change** gets a new path, and the old one keeps answering as before while installed apps use it.
- **To retire old apps**, the API can answer `426 Upgrade Required` to their `User-Agent`,
  `Planner-Android/<version name> (<version code>)` (e.g. `Planner-Android/2026.11.07.2 (449482)`): the app then asks to be
  updated. Compare the version code, which grows with every build; a version name can have a fourth part.
