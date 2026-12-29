@echo off
setlocal EnableExtensions

:: ============================================================
:: 04_disable_telemetry.bat — Reduce Windows Telemetry
::
:: Sets telemetry level to 0 (Security) via Group Policy keys,
:: stops DiagTrack / dmwappushservice, and disables non-critical
:: CEIP telemetry tasks (preserving SMART disk health checks).
::
:: Requires: Windows 10/11, Administrator
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[04] Disable Telemetry%RESET%
echo  %DIM%  Reducing diagnostic data collection to minimum...%RESET%
echo.

set "ERR=0"

echo  %DIM%  Writing policy registry keys...%RESET%

reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection" ^
    /v "AllowTelemetry" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% AllowTelemetry = 0  %DIM%(DataCollection policy)%RESET%

reg add "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\DataCollection" ^
    /v "AllowTelemetry" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% AllowTelemetry = 0  %DIM%(CurrentVersion policy)%RESET%

reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Privacy" ^
    /v "TailoredExperiencesWithDiagnosticDataEnabled" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% TailoredExperiences disabled

reg add "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Diagnostics\DiagTrack" ^
    /v "ShowedToastAtLevel" /t REG_DWORD /d 1 /f >nul 2>&1

reg add "HKLM\SOFTWARE\Microsoft\Windows\Windows Error Reporting" ^
    /v "Disabled" /t REG_DWORD /d 1 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% Windows Error Reporting disabled

echo.
echo  %DIM%  Stopping telemetry services...%RESET%

call :stop_service "DiagTrack"        "Connected User Experiences and Telemetry"
call :stop_service "dmwappushservice" "WAP Push Message Routing Service"

echo.
echo  %DIM%  Disabling telemetry scheduled tasks...%RESET%

powershell -NoProfile -NonInteractive -Command ^
    "$tasks = @('Microsoft\Windows\Application Experience\Microsoft Compatibility Appraiser', 'Microsoft\Windows\Application Experience\ProgramDataUpdater', 'Microsoft\Windows\Autochk\Proxy', 'Microsoft\Windows\Customer Experience Improvement Program\Consolidator', 'Microsoft\Windows\Customer Experience Improvement Program\UsbCeip'); " ^
    "foreach ($t in $tasks) { try { $path = '\' + (Split-Path $t -Parent) + '\'; $name = Split-Path $t -Leaf; $found = Get-ScheduledTask -TaskPath $path -TaskName $name -ErrorAction SilentlyContinue; if ($found) { Disable-ScheduledTask -TaskPath $path -TaskName $name -ErrorAction SilentlyContinue | Out-Null; Write-Host ('  [+] Disabled: ' + $t) } } catch {} }"

echo.
if not "%ERR%"=="0" (
    echo  %RED%  [ERROR] Failed to write one or more telemetry policy keys.%RESET%
    if defined LOG_FILE call "%~dp0_lib\logger.bat" "Telemetry configuration had failures" "ERROR"
    echo.
    exit /b 1
)

echo  %GREEN%  [+] Telemetry reduced to minimum level.%RESET%
echo  %DIM%      Note: 'Security' level (0) still allows basic health data on Home editions.%RESET%
echo.

if defined LOG_FILE call "%~dp0_lib\logger.bat" "Telemetry disabled" "SUCCESS"
exit /b 0

:: ============================================================
:stop_service <name> <description>
:: ============================================================
sc query "%~1" >nul 2>&1
if %errorLevel% neq 0 (
    echo  %DIM%  [-] %~1 - not found%RESET%
    goto :EOF
)
sc stop "%~1" >nul 2>&1
sc config "%~1" start=disabled >nul 2>&1
if %errorLevel% == 0 (
    echo  %GREEN%  [+]%RESET% %~1 - stopped + disabled  %DIM%(%~2)%RESET%
) else (
    echo  %YELLOW%  [!]%RESET% %~1 - could not be disabled  %DIM%(%~2)%RESET%
)
goto :EOF
