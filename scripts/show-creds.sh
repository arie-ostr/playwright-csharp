#!/usr/bin/env bash
# Shows every credential of the running stack, in plain text, so you can use them:
# log in to Gitea, connect a DB client to Postgres, or copy them to another machine.
# Reads them from THIS shell's environment (set by "source scripts/secrets.sh"); nothing is stored on disk.
#
#   ./scripts/show-creds.sh
set -euo pipefail
cd "$(dirname "$0")/.."
# Non-secret names/ports from .env unless the shell overrides them.
set -a; source <(grep -E '^[A-Z_]+=' .env); set +a
: "${GITEA_ADMIN_PASSWORD:?not set in this shell. Run: source scripts/secrets.sh}"

cat <<CREDS
── Gitea (the app) ───────────────────────────────────────────────
  URL        ${GITEA_URL}
  Admin      ${GITEA_ADMIN_USER}  /  ${GITEA_ADMIN_PASSWORD}

── Postgres (the database Gitea stores everything in) ────────────
  Host       ${POSTGRES_BIND:-127.0.0.1}:${POSTGRES_PORT:-5432}   database: gitea
  DB user    ${POSTGRES_USER}  /  ${POSTGRES_PASSWORD}
  URI        postgresql://${POSTGRES_USER}:${POSTGRES_PASSWORD}@${POSTGRES_BIND:-127.0.0.1}:${POSTGRES_PORT:-5432}/gitea
  psql       docker compose exec db psql -U ${POSTGRES_USER} -d gitea      (no client install needed)

── Gitea's internal signing key (not a login) ────────────────────
  GITEA_SECRET_KEY  ${GITEA_SECRET_KEY}

── Same values for another terminal or machine: paste these ─────
export POSTGRES_PASSWORD=${POSTGRES_PASSWORD}
export GITEA_SECRET_KEY=${GITEA_SECRET_KEY}
export GITEA_ADMIN_PASSWORD=${GITEA_ADMIN_PASSWORD}
CREDS
