@echo off
setlocal EnableExtensions

:: ============================================================
:: 14_repair_sfc.bat — System File Checker (sfc /scannow)
::
:: Scans and repairs integrity of protected Windows system files.
:: Requires: Administrator
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[14] System File Checker ^(sfc /scannow^)%RESET%
echo  %DIM%  Scanning protected Windows system files...%RESET%
echo.

sfc /scannow
set "SFC_EXIT=%errorLevel%"

echo.
if "%SFC_EXIT%"=="0" (
    echo  %GREEN%  [+] SFC scan completed successfully.%RESET%
    if defined LOG_FILE call "%~dp0_lib\logger.bat" "SFC /scannow completed" "SUCCESS"
    exit /b 0
)

echo  %YELLOW%  [!] SFC exited with code %SFC_EXIT%. Check CBS.log for details.%RESET%
if defined LOG_FILE call "%~dp0_lib\logger.bat" "SFC /scannow finished with code %SFC_EXIT%" "WARN"
exit /b %SFC_EXIT%
