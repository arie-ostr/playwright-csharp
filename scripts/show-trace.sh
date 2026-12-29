#!/usr/bin/env bash
# Opens a Playwright trace (saved for every FAILED test) in the Trace Viewer:
# a timeline of every action, with DOM snapshots, network calls and console logs.
#
# Usage: ./scripts/show-trace.sh reports/latest/artifacts/<test>.trace.zip
# Alternative: drag the .zip onto https://trace.playwright.dev (runs locally in your browser, uploads nothing).
set -euo pipefail
[[ $# -eq 1 ]] || { echo "usage: $0 <trace.zip>"; exit 2; }
exec "$(dirname "$0")/playwright.sh" show-trace "$1"
