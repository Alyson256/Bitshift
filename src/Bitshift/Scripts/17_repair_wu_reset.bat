@echo off
setlocal EnableExtensions

:: ============================================================
:: 17_repair_wu_reset.bat — Repair Windows Update Components
::
:: Resets Windows Update download/catroot2 caches cleanly and
:: restarts BITS, Cryptographic, and Windows Update services.
:: Requires: Administrator
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[17] Windows Update Component Repair%RESET%
echo  %DIM%  Stopping BITS, Cryptographic, and Windows Update services...%RESET%
echo.

net stop wuauserv >nul 2>&1
net stop bits >nul 2>&1
net stop cryptsvc >nul 2>&1

if exist "%SystemRoot%\SoftwareDistribution\Download" (
    del /f /s /q "%SystemRoot%\SoftwareDistribution\Download\*" >nul 2>&1
    echo  %GREEN%  [+]%RESET% Cleared SoftwareDistribution\Download cache
)

if exist "%SystemRoot%\System32\catroot2" (
    del /f /s /q "%SystemRoot%\System32\catroot2\*" >nul 2>&1
    echo  %GREEN%  [+]%RESET% Cleared catroot2 signature cache
)

net start cryptsvc >nul 2>&1
net start bits >nul 2>&1
net start wuauserv >nul 2>&1
echo  %GREEN%  [+]%RESET% Update services restarted

echo.
echo  %GREEN%  [+] Windows Update components repaired.%RESET%
if defined LOG_FILE call "%~dp0_lib\logger.bat" "Windows Update components repaired" "SUCCESS"
exit /b 0
