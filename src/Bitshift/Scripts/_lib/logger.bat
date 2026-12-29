@echo off
setlocal EnableExtensions EnableDelayedExpansion
:: ============================================================
:: _lib/logger.bat — Append a timestamped entry to the log file
:: Usage: call logger.bat "Message" [INFO|WARN|ERROR|SUCCESS]
:: Requires: LOG_FILE env var (defaults to %LOCALAPPDATA%\Bitshift\Logs)
:: ============================================================

if not defined LOG_FILE (
    set "_log_dir=%LOCALAPPDATA%\Bitshift\Logs"
    if not exist "!_log_dir!" mkdir "!_log_dir!" >nul 2>&1
    set "LOG_FILE=!_log_dir!\bitshift_log.txt"
)

set "_msg=%~1"
set "_lvl=%~2"
if "!_lvl!"=="" set "_lvl=INFO"

for /f "tokens=1-2 delims=: " %%a in ("%time: =0%") do set "_ts=%%a:%%b"
>>"!LOG_FILE!" echo [!date! !_ts!] [!_lvl!] !_msg!
endlocal
exit /b 0
