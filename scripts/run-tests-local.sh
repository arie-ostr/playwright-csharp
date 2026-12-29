#!/usr/bin/env bash
# Runs the suite directly on THIS machine (no Docker for the tests), in your
# installed Google Chrome. Gitea itself must already be running (docker compose up -d),
# or be another machine named by GITEA_URL in .env.
#
# Usage:
#   ./scripts/run-tests-local.sh                 # headless Chrome, 4 workers
#   ./scripts/run-tests-local.sh --headed        # watch the browser work
#   ./scripts/run-tests-local.sh --filter Category=API     # any dotnet test filter
#   TEST_WORKERS=1 ./scripts/run-tests-local.sh --headed   # one at a time, easy to follow
set -euo pipefail
cd "$(dirname "$0")/.."

export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"
export PATH="$PATH:$DOTNET_ROOT"
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

headed=0 filter=()
while [[ $# -gt 0 ]]; do
  case "$1" in
    --headed) headed=1; shift ;;
    --filter) filter=(--filter "$2"); shift 2 ;;
    *) echo "unknown option: $1"; exit 2 ;;
  esac
done

run_id="$(date +%Y%m%d-%H%M%S)-local-chrome"
out="$PWD/reports/$run_id"
mkdir -p "$out"
export ARTIFACTS_DIR="$out/artifacts"     # failed-test traces go here
[[ $headed == 1 ]] && export HEADED=1     # Playwright's built-in switch for a visible browser

set +e
dotnet test tests/GiteaTests --settings tests/GiteaTests/headless.runsettings \
  "${filter[@]}" \
  --results-directory "$out" \
  --logger "trx;LogFileName=results.trx" \
  --logger "html;LogFileName=results.html" \
  --logger "junit;LogFilePath=$out/junit.xml" \
  --logger "console;verbosity=normal" \
  -- Playwright.LaunchOptions.Channel=chrome NUnit.NumberOfTestWorkers="${TEST_WORKERS:-4}"
status=$?
set -e

rm -rf reports/latest && cp -r "$out" reports/latest
echo
echo "Reports:  $out/results.html   (also copied to reports/latest/)"
exit $status
