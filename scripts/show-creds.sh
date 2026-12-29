#!/usr/bin/env bash
# Shows every credential of the running stack, in plain text, so you can use them:
# log in to Gitea, connect a DB client to Postgres, or copy them to another machine.
# Reads them from THIS shell's environment (set by "source scripts/secrets.sh"); nothing is stored on disk.
#
#   ./scripts/show-creds.sh
set -euo pipefail
cd "$(dirname "$0")/.."
# Non-secret names/ports from .env, only where this shell has not set them (exported values win).
while IFS='=' read -r key value; do
  [[ -n "${!key:-}" ]] || export "$key=$value"
done < <(grep -E '^[A-Z_]+=' .env | tr -d '\r')
for secret in GITEA_ADMIN_PASSWORD POSTGRES_PASSWORD GITEA_SECRET_KEY; do
  [[ -n "${!secret:-}" ]] || { echo "$secret is not set in this shell. Run: source scripts/secrets.sh" >&2; exit 1; }
done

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

── Another terminal on this host: paste these ────────────────────
export GITEA_URL=${GITEA_URL} GITEA_BIND=${GITEA_BIND}
export POSTGRES_PASSWORD=${POSTGRES_PASSWORD}
export GITEA_SECRET_KEY=${GITEA_SECRET_KEY}
export GITEA_ADMIN_PASSWORD=${GITEA_ADMIN_PASSWORD}

── Test machine (only these two are needed) ──────────────────────
  PowerShell:  \$env:GITEA_URL = "${GITEA_URL}"; \$env:GITEA_ADMIN_PASSWORD = "${GITEA_ADMIN_PASSWORD}"
  bash/zsh:    export GITEA_URL=${GITEA_URL} GITEA_ADMIN_PASSWORD=${GITEA_ADMIN_PASSWORD}
CREDS
