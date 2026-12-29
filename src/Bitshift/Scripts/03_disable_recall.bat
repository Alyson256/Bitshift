@echo off
setlocal EnableExtensions

:: ============================================================
:: 03_disable_recall.bat — Disable Windows Recall (AI Snapshots)
::
:: Disables Windows Recall via official Group Policy registry
:: keys and scheduled tasks (Windows 11 24H2+).
:: Requires: Windows 10/11, Administrator
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[03] Disable Windows Recall%RESET%
echo  %DIM%  Disabling AI snapshot capture (Windows 11 24H2+)...%RESET%
echo.

set "ERR=0"

for /f "tokens=3" %%b in ('reg query "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion" /v CurrentBuild 2^>nul') do set "BUILD=%%b"

if defined BUILD (
    if %BUILD% LSS 26100 (
        echo  %YELLOW%  [!] Windows build %BUILD% detected. Recall requires build 26100+.%RESET%
        echo  %DIM%      Applying policy keys anyway for future-proofing.%RESET%
    ) else (
        echo  %DIM%  Windows build %BUILD% - Recall policy keys will be enforced.%RESET%
    )
)

reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI" ^
    /v "DisableAIDataAnalysis" /t REG_DWORD /d 1 /f >nul 2>&1 || set "ERR=1"

reg add "HKCU\Software\Policies\Microsoft\Windows\WindowsAI" ^
    /v "DisableAIDataAnalysis" /t REG_DWORD /d 1 /f >nul 2>&1 || set "ERR=1"

reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI" ^
    /v "AllowRecallEnablement" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"

sc query "CoreAIPlatform" >nul 2>&1
if %errorLevel% == 0 (
    sc stop "CoreAIPlatform" >nul 2>&1
    sc config "CoreAIPlatform" start=demand >nul 2>&1
    echo  %GREEN%  [+] CoreAIPlatform service set to manual.%RESET%
)

powershell -NoProfile -NonInteractive -Command ^
    "Get-ScheduledTask -TaskName '*Recall*' -ErrorAction SilentlyContinue | Disable-ScheduledTask -ErrorAction SilentlyContinue" >nul 2>&1

if not "%ERR%"=="0" (
    echo  %RED%  [ERROR] Failed to write one or more Recall policy keys.%RESET%
    if defined LOG_FILE call "%~dp0_lib\logger.bat" "Windows Recall policy update failed" "ERROR"
    echo.
    exit /b 1
)

echo  %GREEN%  [+] Windows Recall disabled via policy keys.%RESET%
echo  %DIM%      HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI - DisableAIDataAnalysis = 1%RESET%
echo  %DIM%      HKCU\Software\Policies\Microsoft\Windows\WindowsAI - DisableAIDataAnalysis = 1%RESET%
echo.

if defined LOG_FILE call "%~dp0_lib\logger.bat" "Windows Recall disabled" "SUCCESS"
exit /b 0
