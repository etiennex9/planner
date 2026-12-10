# Alerts

[Planner](../README.md) › [Documentation](README.md)

To be told when the app is down, or slows down under load ([below](#when-the-app-slows-down)), the app decides and a
monitor sends the alert: [Uptime Kuma](https://github.com/louislam/uptime-kuma), a self-hosted app in TrueNAS's catalog,
asks the api every few minutes and notifies you when the answer turns bad, then again when it's good. Planner keeps no
notification secrets, and a monitor apart from the app can also tell when the app itself is down.

**What it asks.** `/api/health` answers 200 while the database answers, and 503 when it doesn't, with each check
(`database`) and its status. It isn't rate limited. `/api/alive` answers 200 whenever the api runs: the containers'
healthchecks ask it, so a database that's down never restarts anything.

**Setting it up on TrueNAS:**

1. **Apps → Discover Apps**, find **Uptime Kuma**, and install it. Open it from **Apps** (**Web UI**) and create its
   account.
2. **Add New Monitor**:
   - **Monitor Type**: **HTTP(s)**
   - **Friendly Name**: `Planner`
   - **URL**: `http://<NAS address>:<web port>/api/health`, the web container's port (30190 in
     [deploy/truenas.yaml](../deploy/truenas.yaml)). The NAS's own address rather than the public one, so that the
     reverse proxy being down doesn't look like the app failing.
   - **Heartbeat Interval**: `300` (every 5 minutes).
   - **Retries**: `2`, and **Heartbeat Retry Interval**: `60`, set after the interval, since Uptime Kuma changes the
     retry interval along with it when they were equal. Each deploy stops and starts the whole app (the autodeploy
     redeploys every push), and a check that lands then gets no answer, a 502, or a 503 while postgres comes back. Two
     retries a minute apart ride that out (Uptime Kuma shows the monitor as pending and notifies nobody), and hold a
     real alert back by only 2 minutes.
   - **Accepted Status Codes** (under **Advanced**): `200-299`, the default.
3. Under **Notifications**, **Setup Notification**, and pick how to be told: **ntfy** for push notifications on Android
   (install ntfy's app, subscribe to a topic named so that nobody would guess it, since anyone can read a topic on
   ntfy.sh, and give Uptime Kuma the same server and topic), or email (SMTP), Telegram, Discord, and many others.
   **Test** sends one; **Save**.
4. Optionally, a second **HTTP(s)** monitor on the public `https://<your domain>/api/alive`, which answers 200 whenever
   the api does through the web container: it tells when the app or the reverse proxy is down. Give it the same
   **Retries** (`2`) and **Heartbeat Retry Interval** (`60`), since it also gets a 502 while a deploy restarts the app.

Uptime Kuma on the same NAS can't tell you that the NAS itself is down: that takes a monitor that runs elsewhere (on
another machine, or a hosted uptime service) on that public `/api/alive`.

## When the app slows down

To be told when users start to feel the load, as more people use the app: the api's `/health/load`
([Monitoring](monitoring.md)) answers 503 when, over the last 5 minutes, 1 request in 20 took over a second (`slow`), over
5 % ended in a server error (`server errors`), or over 5 % were turned away by a rate limit (`rate limited`). It's on the
api's metrics port, which the reverse proxy doesn't serve. **Add New Monitor**:

- **Monitor Type**: **HTTP(s)**
- **Friendly Name**: `Planner load`
- **URL**: `http://<NAS address>:30192/health/load`, the api's metrics port in [deploy/truenas.yaml](../deploy/truenas.yaml)
  (step 1 of [Monitoring's setup](monitoring.md#setting-it-up-on-truenas)).
- **Heartbeat Interval**: `60`; **Retries**: `2`, and **Heartbeat Retry Interval**: `60`, set after the interval. The
  5-minute window already smooths a burst; the retries ride out a deploy, after which the window starts empty.
- **Accepted Status Codes**: `200-299`, the default; and the same notification as above.

The alert gives the status code; `/health/load` says which rule broke and the figures behind it, and Grafana's **Planner
load** dashboard what ran out ([Reading the dashboard](monitoring.md#reading-the-dashboard)).
