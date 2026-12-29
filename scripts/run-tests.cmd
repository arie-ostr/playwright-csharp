@echo off
rem Runs scripts\run-tests.ps1 without changing the machines PowerShell execution policy.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0run-tests.ps1" %*
exit /b %ERRORLEVEL%
