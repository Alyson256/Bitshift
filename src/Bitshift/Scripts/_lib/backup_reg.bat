@echo off
setlocal EnableExtensions
:: ============================================================
:: _lib/backup_reg.bat — Backup a registry key before modifying
:: Usage: call "%~dp0_lib\backup_reg.bat" "HKCU\Path\To\Key" "backup_name"
:: ============================================================

set "KEY=%~1"
set "NAME=%~2"
set "BACKUP_DIR=%LOCALAPPDATA%\Bitshift\Backups"

if not exist "%BACKUP_DIR%" mkdir "%BACKUP_DIR%" >nul 2>&1

if "%NAME%"=="" (
    set "NAME=reg_backup_%RANDOM%"
)

set "BACKUP_FILE=%BACKUP_DIR%\%NAME%.reg"

reg query "%KEY%" >nul 2>&1
if %errorLevel% == 0 (
    if not exist "%BACKUP_FILE%" (
        reg export "%KEY%" "%BACKUP_FILE%" /y >nul 2>&1
        if %errorLevel% == 0 (
            echo  %DIM%  [Backup] Saved %KEY% to %BACKUP_FILE%%RESET%
        ) else (
            echo  %YELLOW%  [!] Failed to export backup for %KEY%%RESET%
            endlocal
            exit /b 1
        )
    )
)
endlocal
exit /b 0
