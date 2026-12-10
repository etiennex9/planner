# Planner.Mobile

The Android app: a .NET MAUI Blazor Hybrid app that hosts `Planner.UI`, the same pages as the web app, in a
`BlazorWebView`. Android only (`net11.0-android`, package `io.github.etiennex9.planner`). Around the shared UI, it adds:

- the device's own storage (MAUI `Preferences`) in place of the browser's;
- API calls through .NET's `HttpClient`, so no CORS entry is needed, each saying which build asks
  (`Planner-Android/<version name> (<version code>)`, see [API compatibility](../../docs/api.md#api-compatibility)), and
  to the Planner server only, the installation's random id (`Planner-Install`, `Services/InstallId.cs`), by which the
  server counts installations per version ([Usage](../../docs/usage.md));
- Android's own language for the app, which Settings → App → Language sets too ([below](#language));
- updates from the GitHub releases of the repository that built it, which it downloads and installs itself
  ([below](#updates));
- scaffolds for background jobs, notifications and home-screen widgets, which do nothing until a feature uses them
  ([below](#background-jobs-notifications-and-widgets)).

## The server

The first launch asks for the server: a website's address, such as `<your domain>`, whose API the app finds under `api/`,
or at that address itself for an API on its own, as in development. It checks that the address answers as a Planner
server (`/client-config`). A release build fills in the one it was built with, if any
([PLANNER_DEFAULT_SERVER](../../docs/versions.md#android-app-releases) secret), and accepts `https://` only. To change it
later: **Settings → App → Server**. A preference that names one server's records can be kept per server
(`ServerScopedPreferences` in `Planner.UI`); none is yet.

## Language

The app's language is Android's per-app language: **Settings → App → Language** in the app sets it
(`Services/MobileAppHost.cs`, AppCompat's `ApplicationLocales`), and so does Android's own **Settings → Apps → Planner →
Language** (`Platforms/Android/Resources/xml/locales_config.xml` lists English and French). Before Android 13, AppCompat
keeps it itself (`AppLocalesMetadataHolderService` in the manifest). Android recreates the activity in the new language,
and the app then restarts its page, whose WebView keeps the language it started in (`Platforms/Android/WebViewLanguage.cs`).

## Background jobs, notifications and widgets

Scaffolds for the features to come, which do nothing yet:

- **Background jobs** (`Platforms/Android/Background/BackgroundJobs.cs`): a feature's job implements `IBackgroundJob`, is
  registered in `MauiProgram.cs`, and is scheduled periodically or once with `BackgroundJobs`, on Android's JobScheduler
  itself rather than WorkManager, which runs a job that's due in the app's own process when that's still there, and from
  Android 15 a process kept after leaving the screen has no network. Ids start at 2,000,000; the update jobs have theirs
  below.
- **Notifications** (`Platforms/Android/Background/Notifications.cs`): a channel named in Android's language, whether
  they're allowed, and a tap that opens one of the app's pages (`planner://open/<page>`). The manifest doesn't ask for
  `POST_NOTIFICATIONS` yet: the first feature that posts adds it, and asks for it after saying what it's for.
- **Widgets** (`Platforms/Android/Widgets/PlannerWidget.cs`): the base a feature's widget derives from, with what it must
  declare. None is in the launcher's picker yet.

A link into the page (`planner://open/settings?tab=about`) opens only the pages `Planner.UI`'s `App/AppLinks.cs` lists,
with their own parameters.

## Updates

A release build looks for a newer build in its repository's latest GitHub release ([Android app
releases](../../docs/versions.md#android-app-releases)): every hour from a background job on any network, open or not; when it
starts and when it comes back, unless it got an answer in the last 10 minutes; and each time Settings opens, unless it asked
in the last minute (`Services/AppUpdateCheck.cs`). The first three ask its server, and GitHub when the server can't say;
Settings asks GitHub first ([below](#updates-through-the-server)). A look as the app opens that gets no answer from either
(offline, or Android 15 and later not yet giving the network back to an app they kept in the background) is tried again by a
job as soon as there's a network, then after 30 s, a minute, two… until one answers.
Settings → About says it's looking, then that the app is up to date, or that it couldn't look, with Retry. Once one is
found, Settings says so above its tabs, the gear gets a dot, and the app installs it itself
(`Platforms/Android/Updates`):

- **In the background**, on Wi-Fi with the battery and storage not low: once a look in the background finds it, or a
  minute after the app leaves the screen, a job downloads the APK into the app's cache and checks it against the size and
  SHA-256 that GitHub lists for it, then hands it to Android's `PackageInstaller`, which also checks that it's signed
  with the installed app's key. From Android 12, Android installs it without asking, once the user has allowed installing
  apps from Planner. Never while one of the app's screens shows, since installing closes the app: the APK then waits,
  downloaded, until the app has been away a minute. The jobs are Android's JobScheduler's
  ([above](#background-jobs-notifications-and-widgets)); once the app is updated, it schedules them as the new version
  has them without being opened (`AppReplacedReceiver`). Android may space the hourly look out for an app left unused for
  days.
- **Settings → Install** downloads it on any network and installs it now. The first time, Android asks to allow installing
  apps from Planner (*Install unknown apps*); before Android 12, it asks each time. Allowing it restarts the app, while
  Android carries on with the install: the app finds that install among its sessions, and says *Installing* rather than
  offering Install again, which would install it twice. The app closes to update, and the user opens it again.

Google Play Protect may first ask to scan a build it hasn't seen (*App scan recommended*): the install waits for that
answer, and Settings says *Installing* meanwhile. Where it can't (a download or an install that failed, or an APK the
release doesn't list), Settings links to the release's page instead. A build that would have to ask in the background, or
that the user or Play Protect declined (*Don't install*), waits for Install rather than being tried again every hour. Pull request builds don't check (version code 1). `-p:PlannerUpdateCheck=false`
turns it all off and leaves the two permissions, `REQUEST_INSTALL_PACKAGES` and `UPDATE_PACKAGES_WITHOUT_USER_ACTION`,
out of the manifest: a Google Play build would.

### Updates through the server

GitHub answers an address 60 times an hour without a token, and many phones can share one address (a carrier's, a
household's). So the app's own looks ask its server, `GET /app-updates/android?repository=<owner>/<name>` ([API](../../docs/api.md)),
which reads the repository's releases every 5 minutes for all of them (`src/Planner.Api/AndroidReleases.cs`). The server
offers a release only once it has been out for 10 minutes (`AndroidUpdates:HoldMinutes`), counted from when GitHub
published it, whether or not the server restarted since; until then, the release before it. Opening Settings asks GitHub
first, so whoever published it sees it there at once, and can install it before every phone is offered it: Google Play
Protect may ask to scan an APK it hasn't seen, and after that first install it knows it. The server answers in GitHub's
own names, so the app reads both alike; a release it got from GitHub isn't replaced by an older one the server still
offers. A server that follows another repository (a fork's app against this server, or the other way round), one without
`AndroidUpdates:Repository`, an older one, or one that's down answers otherwise than 200, and the app asks GitHub instead.
The api image knows its repository from its build ([Deploy](../../docs/deployment.md)).

### Try the updates on a phone

Without making a release, build a debug app beside the installed release (its own package, so the release keeps its
data) at two version codes, with the APK holding its code (`EmbedAssembliesIntoApk`, which debug builds otherwise deploy
apart) and a feed of your own in place of GitHub's:

```bash
dotnet build src/Planner.Mobile/Planner.Mobile.csproj -f net11.0-android -p:ApplicationId=io.github.etiennex9.planner.debug "-p:ApplicationTitle=Planner (debug)" -p:IntermediateOutputPath=obj/side/ -p:OutputPath=bin/side/ -p:EmbedAssembliesIntoApk=true -p:ApplicationVersion=2 -p:ApplicationDisplayVersion=0.0.2 -p:PlannerRepository=<owner>/<name> -p:PlannerUpdateFeed=http://localhost:8099/latest.json
```

Copy `bin/side/io.github.etiennex9.planner.debug-Signed.apk` aside as `planner-2.apk`, build again with
`ApplicationVersion=3` and `0.0.3` into `planner-3.apk`, and serve that folder on port 8099 with a `latest.json` shaped
like GitHub's answer: `tag_name` (`android-0.0.3`), `html_url` (an `https://` page), and in `assets`, `name`
(`planner-3.apk`), `browser_download_url` (`http://localhost:8099/planner-3.apk`), `size` and `digest`
(`sha256:<hex>`). Then forward the port, install version 2 and open it:

```bash
adb reverse tcp:8099 tcp:8099
```

```bash
adb install -r planner-2.apk
```

If the debug app was last installed by a plain debug build, which deploys its assemblies beside the APK into
`files/.__override__`, it loads those before the APK's: it runs that older code, and doesn't start at all when it was built
on another .NET. Remove them before installing (only built code lives there, not the app's data):

```bash
adb shell run-as io.github.etiennex9.planner.debug rm -r files/.__override__
```

Settings offers version 0.0.3: Install takes it from there. To see it install in the background, build a version 4,
point `latest.json` at it, and make the app forget when it last checked: stop it, since it keeps its preferences in memory,
then edit them (debug builds let `run-as` at their files):

```bash
adb shell am force-stop io.github.etiennex9.planner.debug
```

```bash
adb shell run-as io.github.etiennex9.planner.debug sed -i /planner.app-update-checked/d shared_prefs/io.github.etiennex9.planner.debug_preferences.xml
```

Open the app, which finds it, and leave it: a minute later, on Wi-Fi, it updates without a word. Or, without opening it,
run the hourly look, which finds it and installs it right away (`am kill` rather than `force-stop` before editing the
preferences: Android runs no job of an app stopped that way until it's opened):

```bash
adb shell cmd jobscheduler run -f io.github.etiennex9.planner.debug 1045503
```


`adb logcat -s Planner.Update` shows why one didn't install. Rebuild each version rather than reusing a version code: the
app keeps what it last found, and an APK that isn't the one it found doesn't check out. Afterwards, `adb install -r -d`
puts a build of version code 1 back (a debug build may go down a version), so that the usual builds install over it.

## Run it on a phone

Install the MAUI Android workload: Visual Studio's *.NET Multi-platform App UI development* workload, or

```bash
dotnet workload install maui-android
```

which then needs the Android SDK and a JDK 21 or later (Android Studio brings both; the build finds them through `ANDROID_HOME` and
`JAVA_HOME`, or `-p:AndroidSdkDirectory=` and `-p:JavaSdkDirectory=`). The workflow installs the SDK's parts the project
needs with `-t:InstallAndroidDependencies` ([android.yml](../../.github/workflows/android.yml)), which works locally too.

Run the back end in Docker ([Run it](../../docs/run-it.md)), connect the phone with USB or wireless debugging (`adb devices`
lists it), forward the API's port to it, and build and start the app:

```bash
docker compose up -d postgres migrate api
```

```bash
adb reverse tcp:8090 tcp:8090
```

```bash
dotnet build src/Planner.Mobile/Planner.Mobile.csproj -t:Run -f net11.0-android
```

A Debug build fills in `http://localhost:8090/`, which `adb reverse` takes to the API on your computer; run `adb reverse`
again after the phone reconnects. On the emulator, use `http://10.0.2.2:8090/` instead, the emulator's address for your
computer. Debug builds also take `http://`, which Android lets through to those addresses only.

Desktop Chrome inspects the app's page at `chrome://inspect` (Debug builds): console, DOM and network, as in the browser.
Work on the UI itself is faster in the web app, with hot reload (`dotnet watch --project src/Planner.Web`): it's the same
`Planner.UI`.

**Not in `Planner.slnx`.** Building it needs the MAUI Android workload, which the publish workflow's Linux test job and a
plain .NET SDK don't have, so `dotnet build` and `dotnet test` at the root leave it out. Build it by its path, as above.
Pull requests that touch it, `Planner.UI` or `Planner.Contracts` get an APK in the Android workflow's artifacts.

## A signed release, locally

The Android workflow makes the releases ([Android app releases](../../docs/versions.md#android-app-releases)).
To build one by hand, with the release's notes and the upload key:

```bash
dotnet run --project tools/Planner.Release -- notes src/Planner.Mobile/release
```

The build reads the keystore's password from an environment variable, which this asks for without keeping it in the
shell's history:

```bash
read -rsp "Keystore password: " ANDROID_KEYSTORE_PASSWORD && export ANDROID_KEYSTORE_PASSWORD
```

```bash
dotnet publish src/Planner.Mobile/Planner.Mobile.csproj -c Release -f net11.0-android \
  -p:ApplicationDisplayVersion=2026.11.07 -p:ApplicationVersion=<version code> \
  -p:PlannerDefaultServer=https://<your domain>/ -p:PlannerRepository=<owner>/<repository> \
  -p:AndroidKeyStore=true -p:AndroidSigningKeyStore=<path to planner-upload.jks> -p:AndroidSigningKeyAlias=planner \
  -p:AndroidSigningStorePass=env:ANDROID_KEYSTORE_PASSWORD -p:AndroidSigningKeyPass=env:ANDROID_KEYSTORE_PASSWORD
```

The APK and the App Bundle land in `src/Planner.Mobile/bin/Release/net11.0-android/publish/`, as `*-Signed.apk` and
`*-Signed.aab`.

| Property | |
|---|---|
| `ApplicationDisplayVersion` | The version name: the day `notes` printed, with dots, and from that day's second release on, its number: `2026.11.07`, `2026.11.07.2`… Settings → About shows it when the version code is above 1. |
| `ApplicationVersion` | The version code: minutes since 2026-01-01 00:00 UTC (`$(( ($(date -u +%s) - $(date -u -d 2026-01-01T00:00:00Z +%s)) / 60 ))`). Android updates an app only to a higher one. |
| `PlannerDefaultServer` | Fills in the first launch's server. Empty by default; `http://localhost:8090/` in Debug. |
| `PlannerRepository` | `owner/name` on GitHub, whose latest release the update check reads. Empty: no check. |
| `PlannerUpdateCheck` | `false` turns the [updates](#updates) off and leaves the permissions to install out of the manifest; a version code of 1 never checks either. |
| `PlannerUpdateFeed` | Read instead of GitHub's latest release, to try the updates on a phone ([below](#try-the-updates-on-a-phone)). Empty by default. |
| `PlannerReleaseNotesDir` | The folder with `release.json` and `changelog-*.json` that Settings → About shows: `src/Planner.Mobile/release/` by default, ignored by git. Without them, it says *Development version*; with them and a version code of 1, it shows their day as the version. |

The `notes` command takes its version from the first day tag containing HEAD, so run `git fetch --tags --force` first.
`adb install -r <the APK>` puts the build on a phone; over an installed release, Android accepts it only when it's signed
with the same key and its version code is higher.
