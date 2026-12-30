# Gitea end-to-end test suite: C# · Playwright · NUnit

API and browser tests for a self-hosted [Gitea](https://about.gitea.com) instance backed by
Postgres, written in C# with Microsoft Playwright and organised with the Page Object Model.
The application, its database and the test runner all run in Docker Compose. The same suite also
runs from a local browser or from a remote machine.

```
 ┌────────────────────────────── Docker Compose ───────────────────────────────┐
 │  ┌───────────┐  SQL   ┌────────────┐  HTTP (UI + REST API)  ┌──────────────┐ │
 │  │ Postgres  │◄───────│   Gitea    │◄───────────────────────│ Test runner  │ │
 │  │ 17.12     │        │  28.5.0    │                        │ .NET 10 +    │ │
 │  │ db: gitea │        │ (SUT)      │                        │ Playwright   │ │
 │  └───────────┘        └────────────┘                        └──────────────┘ │
 └──────────────────────────────────────────────────────────────────────────────┘
```

| | |
|---|---|
| Language / runtime | C# · .NET 10 (LTS) |
| Browser automation | Microsoft.Playwright 1.66.1 |
| Test framework | NUnit 4 (`Microsoft.Playwright.NUnit`) |
| System under test | Gitea 28.5.0 on Postgres 17.12 |
| Orchestration | Docker Compose |
| CI | GitHub Actions |

## Prerequisites

- **Gitea host** (Linux or macOS): Docker with Compose v2, Git
- **Running tests outside Docker** (any OS, including Windows 11): .NET 10 SDK, Google Chrome, Git

## Run the tests in VS Code

Gitea must already be running (see [Quick start](#quick-start) on the Gitea host). Everything below is clicks.

**One time per PC**
1. Install VS Code, Google Chrome and the .NET 10 SDK (https://dotnet.microsoft.com/download/dotnet/10.0).
2. Tell the tests where Gitea is and give them the admin password. Simplest: create a file named
   `.env.local` in the repository root (it's git-ignored, so it never gets committed) containing
   ```
   GITEA_URL=http://<gitea-host>:3000
   GITEA_ADMIN_PASSWORD=<from ./scripts/show-creds.sh on the Gitea host>
   ```
   It survives reloads and restarts. Or, instead of the file, set user environment variables. On Windows: Start, type
   *environment variables*, open **Edit environment variables for your account**, and add (**New...**):

   | Variable | Value |
   |---|---|
   | `GITEA_URL` | the Gitea address, e.g. `http://<gitea-host>:3000` |
   | `GITEA_ADMIN_PASSWORD` | from `./scripts/show-creds.sh` on the Gitea host |

   On macOS/Linux, export both in your shell profile instead. They're stored in your user profile
   on this PC, not in the repository.
3. If you used environment variables, quit VS Code completely so it picks them up (not needed for `.env.local`).

**Every time**
1. **File > Open Folder** and pick the cloned `playwright-csharp` folder. Accept the prompt to install the
   recommended extension (C# Dev Kit).
2. Click the flask icon (**Testing**) in the left bar. The tests appear grouped by class.
3. **Run All**, or the run arrow next to a single test. Chrome opens visibly and runs one test at a time,
   slowed down slightly so you can follow it.
4. Click a test name to open its code. A failed test shows the error inline.
5. Alternatively, open **Run and Debug** (or press F5) and pick a configuration: *all, visible Chrome*;
   *all, headless*; or *class in the open file*. **Terminal > Run Task** offers the same without a debugger.
   Each run writes `reports/latest/results.html`. To stop on a breakpoint inside a test, right-click it in
   the Testing panel and choose **Debug Test**.

**Headless instead of visible:** **File > Preferences > Settings**, search for *run settings path*,
and change **Dotnet › Unit Tests: Run Settings Path** from `tests/GiteaTests/visible.runsettings` to
`tests/GiteaTests/headless.runsettings` (headless, 4 tests in parallel). Change it back to watch again.

**Visual Studio 2026:** open `GiteaPlaywright.slnx`, then use **Test > Test Explorer > Run All**: visible Chrome by
default. For headless choose **Test > Configure Run Settings > Select Solution Wide runsettings File** and pick
`tests/GiteaTests/headless.runsettings`.

## Quick start

```bash
source scripts/secrets.sh            # generate credentials into this shell (printed, never written to disk)
./scripts/reset-app.sh               # start Postgres + Gitea from an empty state (admin account only)
./scripts/run-tests-docker.sh        # full suite in containers, exactly as CI runs it
```

Reports: `reports/latest/results.html`. Gitea: http://localhost:3000.

## Running the tests

| Goal | Command |
|---|---|
| Everything in Docker (CI-equivalent) | `./scripts/run-tests-docker.sh` |
| Locally in installed Chrome | `./scripts/run-tests-local.sh` |
| Watch the browser | `./scripts/run-tests-local.sh --headed` |
| One category | `./scripts/run-tests-local.sh --filter Category=API` (or `UI`) |
| Serial execution | `TEST_WORKERS=1 ./scripts/run-tests-local.sh` |
| Windows (PowerShell or cmd) | `scripts\run-tests.cmd` (options: `-Headed`, `-Workers 1`, `-Filter Category=UI`, `-Open`) |
| Unit tests only (no Gitea needed) | `dotnet test tests/GiteaTests --filter Category=Unit` |
| Plain `dotnet test` (visible Chrome, 1 worker) | `dotnet test tests/GiteaTests` |
| Open a failure trace | `./scripts/show-trace.sh reports/latest/artifacts/<test>.trace.zip`, or drop the file on https://trace.playwright.dev (opens locally, any OS) |
| Record locators | `./scripts/playwright.sh codegen --target csharp-nunit http://localhost:3000` |
| Reset the application | `./scripts/reset-app.sh` |

The run scripts are headless unless `--headed` (or `-Headed` on Windows, or `HEADED=1`) is given. Plain
`dotnet test` and IDE runs show Chrome by default (`visible.runsettings`).
For IDE runs see [Run the tests in VS Code](#run-the-tests-in-vs-code).

## Credentials

Credentials are generated per environment and held in shell environment variables on the Gitea host;
they are never committed. On a test machine the tests also read a git-ignored `.env.local` at the repository
root (`GITEA_URL`, `GITEA_ADMIN_PASSWORD`), which is convenient for IDE runs. Lookup order: environment, then
`.env.local`, then `.env` (non-secret values only).

```bash
source scripts/secrets.sh     # generate (or keep already-exported) values, and print them
./scripts/show-creds.sh       # print at any time: Gitea admin, Postgres user/password, connection URI,
                              # psql command, and export lines for another terminal or machine
```

| Variable | Purpose |
|---|---|
| `POSTGRES_PASSWORD` | Postgres account used by Gitea (`gitea`), reachable on `127.0.0.1:5432` |
| `GITEA_ADMIN_PASSWORD` | Gitea admin (`qa-admin`) used by the tests for API calls |
| `GITEA_SECRET_KEY` | Gitea's signing key |

A database is created with the credentials current at the time. After generating new ones, run
`./scripts/reset-app.sh`. CI generates throw-away values per run and masks them in logs.

## Configuration

Non-secret settings live in the committed `.env`. Exported shell variables take precedence.

| Setting | Default | Purpose |
|---|---|---|
| `GITEA_PORT` | `3000` | Gitea port (host and container) |
| `GITEA_BIND` | `127.0.0.1` | Interface Gitea is published on |
| `GITEA_URL` | `http://localhost:3000` | Base URL for browsers and tests; also Gitea's `ROOT_URL` |
| `POSTGRES_PORT` / `POSTGRES_BIND` | `5432` / `127.0.0.1` | Postgres access for local DB clients |
| `POSTGRES_USER`, `GITEA_ADMIN_USER`, `GITEA_ADMIN_EMAIL` | `gitea`, `qa-admin`, … | Account names |
| `TEST_WORKERS` | `4` | Parallel workers (shell only) |
| `HEADED` | unset | `1` shows the browser (shell only) |
| `ARTIFACTS_DIR` | run's `artifacts/` | Where failure traces are written (set by the scripts) |

## Running from another machine

Gitea stays on the host. Another machine on the same [Tailscale](https://tailscale.com) network
runs only the tests.

**1. Gitea host** (where Docker runs):
```bash
source scripts/secrets.sh
export GITEA_BIND=$(tailscale ip -4)          # publish on the tailnet interface only
export GITEA_URL=http://$(hostname):3000      # MagicDNS name; the tailnet IP works too
./scripts/reset-app.sh
./scripts/show-creds.sh                       # prints the two test-machine lines (PowerShell and bash)
```
`GITEA_URL` must be **identical** on both machines: Gitea redirects to it after sign-in.

**2. Test machine, Windows 11** (.NET 10 SDK: `winget install Microsoft.DotNet.SDK.10`, Google Chrome, Git):
```powershell
cd C:\dev
git clone <user>@<gitea-host>:<path>/playwright-csharp    # SSH over Tailscale; no hosted remote required
cd playwright-csharp
$env:GITEA_URL = "http://<gitea-host>:3000"
$env:GITEA_ADMIN_PASSWORD = "<value from show-creds>"
scripts\run-tests.cmd -Open                                # builds, runs, opens the HTML report
code .                                                    # VS Code inherits the two variables
```
Variables set with `$env:` last for that PowerShell window only, and nothing is written to disk.
Close all VS Code windows before `code .`, or an already-running instance keeps its old environment.
Pasted values are tolerant of surrounding spaces, quotes and a trailing slash; an invalid URL fails
with a message naming `GITEA_URL`.

**Test machine, Linux or macOS:** the same, with
`export GITEA_URL=http://<gitea-host>:3000 GITEA_ADMIN_PASSWORD='<value>'` and `./scripts/run-tests-local.sh`.

Concurrent runs against the same Gitea are safe (see [Test design](#test-design)).

## Test suite

| Area | API tests (`Tests/ApiTests`) | UI tests (`Tests/UiTests`) |
|---|---|---|
| Server | version endpoint · 401 on bad credentials | |
| Users | admin creates user · deleted user returns 404 | sign in · bad password error · sign out |
| Repositories | public/private round-trip · private repo hidden from anonymous users | create a private repository via the form, verified through the API |
| Issues | open → closed lifecycle | issue created via the API is closed in the UI, verified through the API |

8 API tests and 5 UI tests, plus unit tests for settings parsing (`UnitTests/`, 24 cases, no Gitea
needed). A full run takes about 15–25 s with 4 workers.

## Test design

- **Page Object Model.** One class per screen in `Pages/`, plus a shared `NavBar` component. Page
  objects expose locators and actions and never assert. Navigating actions return the destination page.
- **API client.** `Clients/GiteaApiClient` is a typed wrapper over Playwright's `IAPIRequestContext`.
  UI tests arrange data through it and verify persisted state with it.
- **Test data.** Every test creates its own users (`t-` prefix), repositories and issues, and deletes
  them afterwards. A run-level sweep removes stale `t-` users older than 30 minutes. The only seeded
  account is the admin.
- **Parallelism.** Fixture-level, 4 workers, a fresh fixture instance per test, an isolated browser context per test.
- **Locators and waits.** Role and label locators first, with no XPath. No sleeps or fixed timeouts:
  auto-waiting plus web-first assertions (`Expect`). Details: [docs/SELECTORS-AND-WAITS.md](docs/SELECTORS-AND-WAITS.md).
- **Diagnostics.** Every UI test records a Playwright trace, kept only on failure.

## Reports

Each run writes `reports/<timestamp>-<docker|local-chrome>/` (`results.html`, `results.trx`,
`junit.xml`, `artifacts/*.trace.zip` for failures) and copies it to `reports/latest/`. Sample runs are
committed under `reports/samples/`.

## CI

`.github/workflows/ci.yml` runs a secret scan (gitleaks) and the Docker Compose suite on pushes to
`main` and on pull requests, uploads the reports, and publishes JUnit results. No repository secrets
are required.

## Project structure

```
├── docker-compose.yml        Postgres, Gitea, admin bootstrap, test runner
├── .env                      non-secret configuration
├── .vscode/                  VS Code: run/debug configurations, tasks, test settings, recommended extension
├── global.json               .NET SDK pin
├── GiteaPlaywright.slnx
├── scripts/                  secrets, reset, run (local/docker/Windows), credentials, Playwright CLI, traces
├── tests/
│   ├── Dockerfile            test runner image (mcr.microsoft.com/playwright/dotnet)
│   └── GiteaTests/
│       ├── Tests/            ApiTests/, UiTests/, GlobalSetup.cs (stale-data sweep for these)
│       ├── UnitTests/        settings parsing, no Gitea needed
│       ├── Pages/            page objects + Components/
│       ├── Clients/          Gitea API client and contracts
│       ├── Infrastructure/   test base classes (lifecycle, tracing, cleanup)
│       ├── Support/          test data
│       ├── Config/           settings resolution
│       ├── visible.runsettings   default: visible Chrome, 1 worker (IDEs, plain dotnet test)
│       └── headless.runsettings  headless, 4 workers (scripts, Docker, CI)
├── reports/
└── docs/
```

## Documentation

- [docs/DECISIONS.md](docs/DECISIONS.md): architecture and tooling decisions, with trade-offs
- [docs/SELECTORS-AND-WAITS.md](docs/SELECTORS-AND-WAITS.md): locator strategy and synchronisation rules
- [docs/GITEA.md](docs/GITEA.md): the system under test, its configuration and its quirks
- [docs/TEST-FRAMEWORKS.md](docs/TEST-FRAMEWORKS.md): framework selection

Comments such as `[[N04]]` are short reference tags that point to the maintainer's review notes, which are kept outside this repository. They do not affect the build.
