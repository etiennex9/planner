# Run it

[Planner](../README.md) › [Documentation](README.md)

Requires Docker Desktop.

```bash
cp .env.example .env    # then edit the passwords
docker compose up --build
```

Compose starts `postgres`, then `migrate` (exits 0 once the schema and roles are in place), then `worker` and `api`, and
`web`. The app is at <http://localhost:8091>. The API listens on <http://localhost:8090>; the interactive docs are at
<http://localhost:8090/scalar>. The web container also forwards `/api/` to the API (<http://localhost:8091/api/health>):
that's the address the app uses.

The ports leave Essence's (8080, 8081, 9464) free, so both stacks can run side by side; `API_PORT`, `WEB_PORT` and
`METRICS_PORT` in `.env` change them.

```bash
curl localhost:8090/alive
curl localhost:8090/health
curl localhost:8090/client-config
curl localhost:9474/metrics
curl localhost:9474/health/load
```

Look at the data with `docker compose exec postgres psql -U planner_admin planner`.
