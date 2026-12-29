# Gitea: system under test

## What it is

**Gitea** is a free, open-source (MIT licence) **self-hosted Git service**, a lightweight GitHub
that runs as a single Go binary with a web UI and a REST API. Companies use it for private
code hosting, and it's the base of Forgejo/Codeberg.

Here it is only the system under test: the test code lives in this repository, and Gitea is the
application the tests drive through its UI and REST API.

## Coverage

| Feature | Used by tests |
|---|---|
| User accounts (admin + regular), login/logout | ✔ `LoginTests`, `UserApiTests` |
| Repositories, public and private | ✔ `RepositoryApiTests`, `RepositoryUiTests` |
| Issues: create, close, list | ✔ `IssueApiTests`, `IssueUiTests` |
| REST API with HTTP Basic auth | ✔ every API test and every "arrange" step |
| Pull requests, organisations, wikis, CI (Gitea Actions), packages | not covered |

## How it runs here

```
docker-compose.yml
  db          postgres:17.12-alpine   database "gitea", DB user "gitea" (password = $POSTGRES_PASSWORD)
  gitea       gitea/gitea:28.5.0      web + API on $GITEA_PORT (3000); config via GITEA__section__KEY env vars
  gitea-init  same image, one-shot    runs "gitea admin user create" → qa-admin (password = $GITEA_ADMIN_PASSWORD)
```

Key settings (all in `docker-compose.yml`):
- `INSTALL_LOCK=true` skips the first-run web installer, so the app is usable immediately.
- `DISABLE_REGISTRATION=true`: nobody can sign up. Accounts are created by the admin (the tests use the admin API).
- `ROOT_URL=$GITEA_URL`: the address Gitea puts in links and redirects. It must match the address clients use.
- Data lives in two Docker volumes (`gitea-playwright_db-data`, `gitea-playwright_gitea-data`).
  `./scripts/reset-app.sh` deletes and recreates them.

## Useful URLs (default port)

| URL | What |
|---|---|
| http://localhost:3000 | Home / dashboard |
| http://localhost:3000/user/login | Sign in: `qa-admin` / `echo $GITEA_ADMIN_PASSWORD` |
| http://localhost:3000/-/admin/users | Site Administration → User Accounts. After a test run, only `qa-admin` should be listed. |
| http://localhost:3000/api/swagger | Interactive REST API documentation |
| http://localhost:3000/api/v1/version | `{"version":"28.5.0"}`, the quickest "is it up?" check |
| http://localhost:3000/api/healthz | Health check Docker uses |

## Handy commands

```bash
curl -s http://localhost:3000/api/v1/version
curl -s -u "qa-admin:$GITEA_ADMIN_PASSWORD" http://localhost:3000/api/v1/admin/users | python3 -m json.tool
docker compose logs -f gitea
docker compose exec -u git gitea gitea admin user list
```

## Behaviours that affect tests

- **Editing an issue (PATCH) returns 201**, not 200. See `GiteaApiClient.EditIssueAsync`.
- **Private repos answer 404 to strangers**, not 403. Gitea won't confirm they exist.
- **Dropdown items get `role="menuitem"` from JavaScript after load.** The raw HTML says `<a>`.
  See [SELECTORS-AND-WAITS.md](SELECTORS-AND-WAITS.md).
- **The UI language follows the browser.** The tests pin `en-US`.
- **Checkbox labels aren't linked to their inputs** (Fomantic-UI widgets), so `GetByLabel` can't find them.
