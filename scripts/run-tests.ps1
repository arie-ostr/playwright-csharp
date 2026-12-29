<#
.SYNOPSIS
  Runs the suite on Windows in the installed Google Chrome (Windows PowerShell 5.1 or PowerShell 7).
.DESCRIPTION
  Gitea must be reachable at GITEA_URL (environment, else .env). GITEA_ADMIN_PASSWORD must be set in
  this session; get both from ./scripts/show-creds.sh on the Gitea host. Reports are written to
  reports\<timestamp>-windows-chrome\ and copied to reports\latest\.
.EXAMPLE
  scripts\run-tests.cmd
.EXAMPLE
  scripts\run-tests.cmd -Headed -Workers 1 -Open
.EXAMPLE
  scripts\run-tests.cmd -Filter Category=API
#>
param(
    [switch]$Headed,
    [string]$Filter,
    [int]$Workers = 4,
    [switch]$Open
)
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path -Parent $PSScriptRoot)

if (-not $env:GITEA_ADMIN_PASSWORD) {
    Write-Host 'GITEA_ADMIN_PASSWORD is not set in this session. On the Gitea host run ./scripts/show-creds.sh, then:' -ForegroundColor Red
    Write-Host '  $env:GITEA_URL = "http://<gitea-host>:3000"; $env:GITEA_ADMIN_PASSWORD = "<value>"'
    exit 2
}
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Host '.NET SDK not found. Install it with: winget install Microsoft.DotNet.SDK.10' -ForegroundColor Red
    exit 2
}

$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
$runId = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-windows-chrome'
$out = Join-Path (Get-Location) (Join-Path 'reports' $runId)
New-Item -ItemType Directory -Force -Path $out | Out-Null
$env:ARTIFACTS_DIR = Join-Path $out 'artifacts'
if ($Headed) { $env:HEADED = '1' } else { Remove-Item Env:HEADED -ErrorAction SilentlyContinue }

$dotnetArgs = @(
    'test', 'tests/GiteaTests', '--settings', 'tests/GiteaTests/headless.runsettings',
    '--results-directory', $out,
    '--logger', 'trx;LogFileName=results.trx',
    '--logger', 'html;LogFileName=results.html',
    '--logger', ('junit;LogFilePath=' + (Join-Path $out 'junit.xml')),
    '--logger', 'console;verbosity=normal'
)
if ($Filter) { $dotnetArgs += @('--filter', $Filter) }
$dotnetArgs += @('--', 'Playwright.LaunchOptions.Channel=chrome', "NUnit.NumberOfTestWorkers=$Workers")

Write-Host "Gitea: $(if ($env:GITEA_URL) { $env:GITEA_URL } else { 'GITEA_URL from .env' })   workers: $Workers   headed: $Headed"
& dotnet @dotnetArgs
$status = $LASTEXITCODE

$latest = Join-Path 'reports' 'latest'
if (Test-Path $latest) { Remove-Item $latest -Recurse -Force }
Copy-Item $out $latest -Recurse
$report = Join-Path $out 'results.html'
Write-Host ''
Write-Host "Reports: $report   (also copied to reports\latest\)"
if ($Open) { Invoke-Item $report }
exit $status
