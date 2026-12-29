#!/usr/bin/env bash
# Runs EVERYTHING in Docker Compose: Postgres, Gitea, admin setup, and the
# test suite (bundled Chromium, headless). This is exactly what CI runs.
#
# Usage:
#   ./scripts/run-tests-docker.sh
#   TEST_WORKERS=1 ./scripts/run-tests-docker.sh
set -euo pipefail
cd "$(dirname "$0")/.."

for v in POSTGRES_PASSWORD GITEA_SECRET_KEY GITEA_ADMIN_PASSWORD; do
  [[ -n "${!v:-}" ]] || { echo "Secret $v is not set. First run:  source scripts/secrets.sh"; exit 2; }
done

export RUN_ID="$(date +%Y%m%d-%H%M%S)-docker"
export HOST_UID="$(id -u)" HOST_GID="$(id -g)"   # report files will be owned by you, not root
mkdir -p "reports/$RUN_ID"

# 1) App up and healthy, admin user present (idempotent; fast if already running).
docker compose up -d --wait db gitea
docker compose up gitea-init
# 2) The test container: built from tests/Dockerfile, removed afterwards.
#    "run" returns the tests' exit code (0 = all passed), which is what CI needs.
set +e
docker compose --profile test run --rm --build tests
status=$?
set -e

rm -rf reports/latest && cp -r "reports/$RUN_ID" reports/latest
echo
echo "Reports:  reports/$RUN_ID/results.html   (also copied to reports/latest/)"
echo "Gitea keeps running at ${GITEA_URL:-$(grep -E '^GITEA_URL=' .env | cut -d= -f2- | tr -d '\r')}. Stop it with: docker compose down"
exit $status
