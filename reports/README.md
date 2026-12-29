# Test reports

Every test run writes a folder here and copies it to `latest/`:

```
reports/
├── 20261229-153000-docker/        ← one folder per run (git-ignored)
│   ├── results.html               ← open in a browser: pass/fail per test, durations, output
│   ├── results.trx                ← Visual Studio / Azure DevOps format (double-click in VS)
│   ├── junit.xml                  ← JUnit format: what Jenkins/GitHub/GitLab CI read
│   └── artifacts/*.trace.zip      ← only for FAILED UI tests: open with ./scripts/show-trace.sh
├── latest/                        ← copy of the most recent run
└── samples/                       ← committed copies of real runs, viewable without running anything
```

`samples/docker/` holds a full-suite run in Docker Compose (bundled Chromium, headless, 4 workers).
Local runs are not committed, because their reports embed the host name and local paths.
