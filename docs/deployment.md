# Deploy

[Planner](../README.md) › [Documentation](README.md)

On every push to `main` that changes more than Markdown files and `docs/`,
[the publish workflow](../.github/workflows/publish.yml) runs the tests, then builds the images whose inputs changed since its
last successful push run and pushes them to the GitHub Container Registry:
`ghcr.io/etiennex9/planner-{migrator,worker,api,web}`, tagged `sha-<commit>`. Once all of them are pushed, `latest` moves to
them together, so a new migrator doesn't run next to an old api. If an image fails to build, `latest` stays. If the move
itself fails partway, use **Re-run failed jobs** on that run, but only while it's the latest run on `main`: a later run
builds its images again and moves `latest` past them, and re-running the older one after that would move `latest` back.
On `main`, a run waits for the one in progress instead of canceling it; a push made while a manual run waits replaces the
manual run, so start that again afterwards. An image's inputs are read from
its Dockerfile: the projects it copies (its own and those it references) and the shared build files such as
`Directory.Packages.props` ([select-images.sh](../.github/scripts/select-images.sh)). A manual run, or a change to the publish
workflow, its script or `.dockerignore`, builds all four. The web image is also built along with any other, and when a
changelog entry changed: it carries the release's version and changelog ([Versions](versions.md)). Pull requests build the
images they affect, without pushing. The Android app has a workflow of its own, which runs after this one
([Android app releases](versions.md#android-app-releases)). The api image is built knowing its repository
(`PLANNER_REPOSITORY`), whose Android releases it then reads from GitHub every 5 minutes for the installed apps
([Updates through the server](../src/Planner.Mobile/README.md#updates-through-the-server)); `AndroidUpdates__Repository`
overrides it (empty turns it off), and `AndroidUpdates__HoldMinutes` (10) is how long a release is out before the apps are
offered it.

[deploy/truenas.yaml](../deploy/truenas.yaml) runs those images on TrueNAS (Apps → Discover Apps → ⋮ → Install via YAML).
Only the web container publishes a port for users; a reverse proxy in front of it serves the whole app, API included, at one
HTTPS address. The api publishes its metrics' port (30192) for Prometheus and Uptime Kuma at home, which the proxy must not
serve ([Monitoring](monitoring.md)).
Leave asset caching off on that proxy: the web app's files under `_content/` aren't fingerprinted, and a new release reaches
open tabs only if they're revalidated ([Versions](versions.md)). The web container logs only critical errors under
`/api/` (an upstream error names the request, query string included). A proxy in front logs query strings unless told
not to.

## Rolling out each push automatically

TrueNAS checks for new images once a day and waits for a click on **Update**. Instead, a cron job on the NAS can run
[truenas-autodeploy.py](../deploy/truenas-autodeploy.py) every 5 minutes: when a tag the app uses points to a newer image than
the app runs (`latest` on GHCR, or `postgres:18` on Docker Hub), it waits until the whole release is published, snapshots
the database's dataset, then pulls and
redeploys the app (what **Update** does), waits for it to report running, and checks that no container keeps restarting.
Nothing reaches the NAS from outside and no API key is involved. Written for TrueNAS 25.10, for
the app installed as `planner` from [deploy/truenas.yaml](../deploy/truenas.yaml); replace `POOL` with your pool's name.
Start once the Publish run for the commit that added the script has succeeded, promote job included (**Actions →
Publish**): its api is the first with `/alive`, which step 4 needs.

1. **Datasets → Add Dataset** on your pool: name `scripts`, preset **Generic**. Don't share it: root runs what's in it.
2. In **System → Shell**, run `sudo -i` unless the prompt already ends in `#` (otherwise it ends in `$` or `%`), entering
   your password if asked, then:
   ```sh
   curl -fsSL -o /mnt/POOL/scripts/truenas-autodeploy.py https://raw.githubusercontent.com/etiennex9/planner/main/deploy/truenas-autodeploy.py
   chown -R root:root /mnt/POOL/scripts && chmod 700 /mnt/POOL/scripts
   python3 /mnt/POOL/scripts/truenas-autodeploy.py planner --snapshot POOL/apps/planner/postgres --check
   ```
   `--check` changes nothing. It prints the app's state, that it will snapshot the dataset, and either
   `nothing to redeploy` or the images it would roll out; an error means a wrong app or dataset name.
3. Roll out the current images once by hand, which also tells you the script works end to end:
   ```sh
   python3 /mnt/POOL/scripts/truenas-autodeploy.py planner --snapshot POOL/apps/planner/postgres
   ```
   It prints what it does, and nothing if the app already runs the latest images. A rollout takes a few minutes: it waits
   2 minutes for the release to settle and 2 more after the app runs, to catch a container that keeps restarting.
4. If the app was installed from a `deploy/truenas.yaml` whose `web` service has no `healthcheck`, add that block now
   (**Apps → planner → Edit**, keeping your passwords and paths, then **Save**), so that the app reports running only once
   the api answers. Only once the app runs an api with `/alive` (step 3 rolled out `planner-api`, or printed nothing
   after that Publish run): an older api would keep `web` unhealthy, and the app on **Deploying**.
5. So that failures reach you: in **Credentials → Users**, set the **Email** of `root`, which the cron job mails. Then
   **System → General Settings → Email → Settings**: set up a mail server, **Send Test Mail** (it goes to `root` and any
   other local administrator with an email), then **Save**. The test uses the form as filled in; cron mails use only saved
   settings.
6. **System → Advanced Settings → Cron Jobs → Add**:
   - **Description**: `Autodeploy planner`
   - **Command**: `python3 /mnt/POOL/scripts/truenas-autodeploy.py planner --snapshot POOL/apps/planner/postgres`
   - **Run As User**: `root`
   - **Schedule**: **Custom**; in the dialog, **Minutes** `*/5`, **Hours** and **Days of Month** `*`, every day of the
     week and month checked, **Done**
   - **Hide Standard Output**: checked to be mailed only failures, cleared to also get a mail for each rollout
   - **Hide Standard Error**: cleared
   - **Enabled**: checked

From then on, each push that publishes an image is running within about 10 minutes of the publish run's end (the next
5-minute run, 2 minutes for the release to settle, then the pull, restart and health checks), and the database's dataset
gets an `@autodeploy-<time>` snapshot first (the last 10 are kept).

- **A failed rollout** is mailed and not retried: the next publish is. If the pull failed, the app still runs the old
  images; to retry, `rm /mnt/POOL/scripts/.autodeploy-planner.json`. If migrate failed, or the app wasn't running 10
  minutes later, or a container restarted in the 2 minutes after, the app already has the new images: fix the cause and
  **Stop**, then **Start** the app in **Apps**, or push a fix.
- **PostgreSQL** is rolled out the same way when Docker Hub moves `postgres:18`: PostgreSQL 18's minor releases and
  rebuilds of its image, never 19, since the tag decides how far an image moves. The script checks Docker Hub with HEAD
  requests, which don't count against its pull limits.
- **To hold an image back**, set it to `:sha-<commit>` in the app's YAML (**Apps → planner → Edit**). A sha tag doesn't
  move, so the script leaves it alone until you set it back to `:latest`. Only the images a push rebuilt get its sha tag:
  pick one listed on the image's package page (the repository's **Packages**). Holding `web` back also keeps the version
  and changelog it shows. To hold PostgreSQL at a minor version, use its tag, e.g. `postgres:18.1`; to fix the image
  itself, pin its digest (`postgres:18@sha256:…`). To pause everything, disable the cron job.
- **Migrations only go forward**, so rolling back the images doesn't undo one. Stop the app. Roll the postgres dataset back
  to the `@autodeploy-` snapshot taken before the bad rollout: **Datasets** → the dataset → **Data Protection** → **View
  Snapshots** → that snapshot's row → **Rollback**. If newer snapshots exist, the default choice is refused: choose
  **Newer Clone**, which deletes the snapshots taken after it. Then, in **Apps → planner → Edit**, set the images to the
  `sha-<commit>` tags of the release before, **Save**, and **Start** the app: Save doesn't start a stopped app, and the
  cron job leaves a stopped app alone. Starting it on `latest` instead would run the new migration again.
- **To update the script**, look at what changed in `deploy/truenas-autodeploy.py`, since root runs it, then run the
  `curl` command again.

## First install

[deploy/truenas.yaml](../deploy/truenas.yaml) says what to replace before pasting it. Create, on your pool:

- `apps/planner/postgres`: a dataset of its own with the **Generic** preset (POSIX permissions), owned by `999:999`, mode
  700. PostgreSQL won't start in a folder that inherits NFSv4 ACLs (the Apps preset).
- `apps/planner/data`: owned by `1654:1654`, the worker's user; each kind of data a feature keeps goes in a subfolder of
  its own.

Then create the `planner-db` network once (**System → Shell**, `sudo docker network create planner-db`), which a Grafana
app joins to read the usage counts ([Usage](usage.md)). On a failed start TrueNAS removes the containers, so read
`docker logs` within a minute of starting the app.

## The packages

The publish workflow creates `planner-migrator`, `planner-worker`, `planner-api` and `planner-web` on GHCR the first time it
builds them. A package a workflow creates in a public repository should be public too; if one isn't, the Publish run's
summary warns about it, and its owner makes it public once (the repository's **Packages** → the package → **Package
settings** → **Change visibility**): TrueNAS pulls them, and the autodeploy reads their digests, anonymously.
