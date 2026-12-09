@echo off
setlocal EnableExtensions

:: ============================================================
:: 16_repair_chkdsk.bat — Online Disk Integrity Scan (chkdsk)
::
:: Runs a non-disruptive online NTFS health scan on %SystemDrive%.
:: Requires: Administrator
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[16] Disk Health Scan (chkdsk %SystemDrive% /scan)%RESET%
echo  %DIM%  Scanning NTFS volume integrity online...%RESET%
echo.

chkdsk %SystemDrive% /scan
set "CHK_EXIT=%errorLevel%"

echo.
if "%CHK_EXIT%"=="0" (
    echo  %GREEN%  [+] Volume %SystemDrive% scan passed with no corruption found.%RESET%
    if defined LOG_FILE call "%~dp0_lib\logger.bat" "chkdsk /scan passed on %SystemDrive%" "SUCCESS"
    exit /b 0
)

echo  %YELLOW%  [!] chkdsk reported status code %CHK_EXIT%. Run "chkdsk %SystemDrive% /f" on next reboot if issues persist.%RESET%
if defined LOG_FILE call "%~dp0_lib\logger.bat" "chkdsk /scan exited with code %CHK_EXIT%" "WARN"
exit /b %CHK_EXIT%
