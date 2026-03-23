@echo off
REM PowerShell 5.x: use ";" not "&&" to chain; or use cmd /c "cd /d <repo> && …" — see AGENTS.md (How to Test)
setlocal
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0validate-changes.ps1" %*
exit /b %ERRORLEVEL%
