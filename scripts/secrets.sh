# shellcheck shell=bash
# -----------------------------------------------------------------------------
# Puts the three secrets into THIS shell's environment. Nothing is written to disk.
#
#   source scripts/secrets.sh        ← "source", not "./": it must change YOUR shell
#   (bash only. In zsh/PowerShell, export the three variables by hand, see README.)
#
# Values you already exported are kept. Missing ones get a fresh random value.
# A new terminal therefore gets NEW secrets, which won't match a database created
# with the old ones. Either re-export the old values (keep them in your password
# manager) or start clean with ./scripts/reset-app.sh. The stack holds only disposable test data.
# -----------------------------------------------------------------------------
if [[ "${BASH_SOURCE[0]}" == "$0" ]]; then
  echo "Run it as:  source scripts/secrets.sh   (otherwise the variables vanish when it exits)"
  exit 1
fi

_secret_generated=0
_secret() {   # _secret NAME → export NAME, generating a value only if unset
  if [[ -z "${!1:-}" ]]; then
    export "$1=$(openssl rand -hex 16)"  # [[N31]]
    _secret_generated=1
  else
    export "${1?}"
  fi
}
_secret POSTGRES_PASSWORD      # the database account Gitea uses
_secret GITEA_SECRET_KEY       # Gitea signs cookies/tokens with this
_secret GITEA_ADMIN_PASSWORD   # the admin the tests use for API calls

if [[ $_secret_generated == 1 ]] && docker volume inspect gitea-playwright_db-data >/dev/null 2>&1; then
  echo "⚠ New secrets generated, but a Gitea database from an earlier session exists."
  echo "  Run ./scripts/reset-app.sh to rebuild it with the new secrets."
fi
echo "Secrets are in this shell's environment (not saved anywhere)."
unset -f _secret; unset _secret_generated
# Show them, so you can actually use them. Skipped in CI (CI=true), where logs are shared.
if [[ -z "${CI:-}" ]]; then
  "$(dirname "${BASH_SOURCE[0]}")/show-creds.sh"
fi
