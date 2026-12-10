# Planner.Web

The web app: a standalone Blazor WebAssembly app that hosts the pages of the `Planner.UI` Razor class library, which the
Android app hosts too (see [Android](#android) below). For now, a home page and Settings.

## How it's built

| Piece | Where |
|---|---|
| Frame | `Planner.UI/Layout/MainLayout.razor`: the app bar (Planner, a chip when the server can't be reached, the gear to Settings), the offer to reload for a new release, and the page in a scrolling body. It asks the server once as the page opens (`/client-config`). |
| Pages | `Planner.UI/Pages`: `HomePage.razor` (`/`), `SettingsPage.razor` (`/settings?tab=app\|about`), `NotFound.razor`. |
| Settings | *App*: the theme (Automatic, Light, Dark; `Services/ThemeSetting.cs`) and the language (Automatic, English, Français; `Services/LanguageSetting.cs`); in the Android app, the server. *About*: the version and the changelog, a month at a time as it scrolls (`Services/ReleaseNotes.cs`, `wwwroot/js/plannerSettings.js`). The files are under `release/`, written at build time ([Versions](../../docs/versions.md)). |
| Theme | `<html data-theme="light\|dark">`, set before the page first paints by `wwwroot/js/plannerTheme.js` (in `index.html`'s head) from the choice kept in `localStorage` or the device's. `planner.css` holds the colours of both. |
| Text | `Resources/Strings.resx` (English) and `Strings.fr.resx`. The language follows the browser unless Settings chose one: `Program.cs` reads it before the app starts, and choosing another reloads the page. |
| Updates | `Services/UpdateCheck.cs` reads `release/release.json` again, every 10 minutes and when the page is shown, and compares its commit with the one the tab started with. Another release shows `Components/UpdatePrompt.razor`, an offer to reload, while the page is in use; the page reloads by itself once it's been out of sight for a minute, or as it's brought back from that. |

## Run it

With the back end running (`docker compose up -d postgres migrate api` from the repository root: [Run it](../../docs/run-it.md)):

```bash
dotnet watch --project src/Planner.Web
```

It opens on <http://localhost:5183>, which is the API's default `CORS_ORIGIN`. The API address comes from
`wwwroot/appsettings.json` (`Api:BaseUrl`, `http://localhost:8090/` by default).

## Docker

`docker compose up --build` serves the published app with nginx on <http://localhost:8091> (`WEB_PORT`). nginx also forwards
`/api/` to the Compose service `api` (port 8080), adding `X-Forwarded-For`, `-Proto` and `-Prefix` headers, so the browser
reaches the app and the API at one origin. Behind a reverse proxy on a private network, it takes the client's address from
the proxy's `X-Forwarded-For`.

The image is the same for every environment: at container start, `nginx/40-planner-config.sh` writes `appsettings.json` from
this variable.

| Variable | Default | |
|---|---|---|
| `PLANNER_API_BASE_URL` | `/api/` | The API as the **browser** reaches it: a path on this origin, or a URL whose origin is in the API's `Cors:AllowedOrigins`. |

## Android

The Android app, [src/Planner.Mobile](../Planner.Mobile/README.md), hosts the same `Planner.UI` in a MAUI `BlazorWebView`. Its
README says how to run it on a phone and how it's released.
