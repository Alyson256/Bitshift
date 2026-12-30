@echo off
:: ============================================================
:: _lib/colors.bat — ANSI color macros for console output
:: Compatible with Windows 11 (ConHost + Windows Terminal)
:: In NON_INTERACTIVE (GUI) mode, emits plain UTF-8 without ANSI.
:: ============================================================

if defined NON_INTERACTIVE (
    chcp 65001 >nul 2>&1
    set "ESC="
    set "RESET="
    set "BOLD="
    set "DIM="
    set "GREEN="
    set "YELLOW="
    set "RED="
    set "CYAN="
    set "WHITE="
    set "MAGENTA="
    exit /b 0
)

for /f %%a in ('echo prompt $E^| cmd /q /v:on /c "set /p .="') do set "ESC=%%a"

set "RESET=%ESC%[0m"
set "BOLD=%ESC%[1m"
set "DIM=%ESC%[2m"
set "GREEN=%ESC%[92m"
set "YELLOW=%ESC%[93m"
set "RED=%ESC%[91m"
set "CYAN=%ESC%[96m"
set "WHITE=%ESC%[97m"
set "MAGENTA=%ESC%[95m"
exit /b 0
