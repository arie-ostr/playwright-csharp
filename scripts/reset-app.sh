#!/usr/bin/env bash
# Puts Gitea back to its known initial state: an empty database containing
# ONLY the admin user. Use it whenever you're unsure what's in there,
# or after "source scripts/secrets.sh" generated new secrets.
set -euo pipefail
[[ -n "${GITEA_ADMIN_PASSWORD:-}" ]] || { echo "Secrets not set. First run:  source scripts/secrets.sh"; exit 2; }
cd "$(dirname "$0")/.."
docker compose down -v --remove-orphans   # -v deletes the database + Gitea data volumes
docker compose up -d --wait db gitea       # --wait = block until healthchecks pass
docker compose up gitea-init               # create the admin user (runs once, exits)
echo "Gitea is fresh at ${GITEA_URL:-$(grep -E '^GITEA_URL=' .env | cut -d= -f2- | tr -d '\r')}"
