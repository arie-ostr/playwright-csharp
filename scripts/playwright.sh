#!/usr/bin/env bash
# Runs the Playwright command-line tool that ships INSIDE the Microsoft.Playwright NuGet package,
# using its bundled Node.js, so no PowerShell or npm is needed (Linux/macOS).
# (On Windows use the official route instead:  pwsh tests\GiteaTests\bin\Debug\net10.0\playwright.ps1 <command>)
#
#   ./scripts/playwright.sh codegen http://localhost:3000        # recorder: click around, get C# locators
#   ./scripts/playwright.sh codegen --target csharp-nunit http://localhost:3000
#   ./scripts/playwright.sh show-trace reports/latest/artifacts/<test>.trace.zip
#   ./scripts/playwright.sh install chromium                     # Playwright's own Chromium (optional here)
set -euo pipefail
cd "$(dirname "$0")/.."
bin=tests/GiteaTests/bin/Debug/net10.0/.playwright
if [[ ! -d $bin ]]; then
  export PATH="$PATH:$HOME/.dotnet" DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"
  dotnet build tests/GiteaTests -v q >/dev/null       # the CLI is copied into bin/ by the build
fi
case "$(uname -s)-$(uname -m)" in
  Linux-x86_64)  node="$bin/node/linux-x64/node" ;;
  Linux-aarch64) node="$bin/node/linux-arm64/node" ;;
  Darwin-*)      node="$bin/node/mac-$(uname -m | sed 's/x86_64/x64/')/node" ;;
  *) echo "Unsupported OS here; use playwright.ps1 (see header)"; exit 1 ;;
esac
exec "$node" "$bin/package/cli.js" "$@"
