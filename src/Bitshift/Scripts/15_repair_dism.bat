@echo off
setlocal EnableExtensions

:: ============================================================
:: 15_repair_dism.bat — DISM Component Store Repair
::
:: Runs CheckHealth and RestoreHealth on the Windows image.
:: Requires: Administrator
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[15] DISM System Image Repair%RESET%
echo  %DIM%  Checking component store health...%RESET%
echo.

dism /Online /Cleanup-Image /CheckHealth
echo.
echo  %DIM%  Running DISM /RestoreHealth ^(may take several minutes^)...%RESET%
dism /Online /Cleanup-Image /RestoreHealth
set "DISM_EXIT=%errorLevel%"

echo.
if "%DISM_EXIT%"=="0" (
    echo  %GREEN%  [+] DISM image health restored successfully.%RESET%
    if defined LOG_FILE call "%~dp0_lib\logger.bat" "DISM RestoreHealth completed" "SUCCESS"
    exit /b 0
)

echo  %YELLOW%  [!] DISM exited with code %DISM_EXIT%.%RESET%
if defined LOG_FILE call "%~dp0_lib\logger.bat" "DISM RestoreHealth exited with code %DISM_EXIT%" "WARN"
exit /b %DISM_EXIT%
