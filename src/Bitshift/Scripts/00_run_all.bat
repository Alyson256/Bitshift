@echo off
setlocal EnableExtensions

:: ============================================================
:: 00_run_all.bat — BITSHIFT — Master Launcher
:: Runs core optimization scripts in sequence with per-step
:: confirmation. Auto-elevates to Administrator if needed.
::
:: Usage: Double-click or run from PowerShell/cmd
:: Requires: Windows 10/11, Administrator privileges
:: ============================================================

:: === Auto-Elevation =========================================
if defined NON_INTERACTIVE (
    call "%~dp0_lib\require_admin.bat" || exit /b 1
) else (
    fltmc >nul 2>&1
    if %errorLevel% neq 0 (
        set "BS_SELF=%~f0"
        powershell -NoProfile -Command "Start-Process -FilePath $env:BS_SELF -Verb RunAs"
        exit /b 0
    )
)

:: === Setup ==================================================
set "SCRIPT_DIR=%~dp0"
set "LIB=%SCRIPT_DIR%_lib"

call "%LIB%\colors.bat"

set "DT="
for /f "usebackq delims=" %%a in (`powershell -NoProfile -Command "Get-Date -Format yyyyMMdd" 2^>nul`) do (
    if not "%%a"=="" set "DT=%%a"
)
if not defined DT set "DT=session"

set "LOG_DIR=%LOCALAPPDATA%\Bitshift\Logs"
if not exist "%LOG_DIR%" mkdir "%LOG_DIR%" >nul 2>&1
set "LOG_FILE=%LOG_DIR%\bitshift_%DT%.log"
echo BITSHIFT Log - %DATE% %TIME% > "%LOG_FILE%"
echo ============================================ >> "%LOG_FILE%"

:: === Banner =================================================
if not defined NON_INTERACTIVE cls
echo.
echo  %CYAN%%BOLD%  ====================================================%RESET%
echo  %CYAN%%BOLD%             BITSHIFT - POST-INSTALL SUITE            %RESET%
echo  %CYAN%%BOLD%             github.com/Alyson256/Bitshift            %RESET%
echo  %CYAN%%BOLD%  ====================================================%RESET%
echo.
echo  %DIM%  Log: %LOG_FILE%%RESET%
echo.
echo  %YELLOW%  [!] This tool will make safe, reversible system changes.%RESET%
echo  %YELLOW%      A restore point is always created first.%RESET%
echo  %YELLOW%      Use 10_undo_all.bat to revert changes.%RESET%
echo.

set "CONFIRM="
if not "%~1"=="" (
    set "CONFIRM=%~1"
) else if defined AUTO_CONFIRM (
    set "CONFIRM=Y"
) else (
    set /p "CONFIRM=  >> Start full optimization? (Y/N): "
)
if /i "%CONFIRM%"=="/Y" set "CONFIRM=Y"
if /i "%CONFIRM%"=="-Y" set "CONFIRM=Y"

if /i not "%CONFIRM%"=="Y" (
    echo.
    echo  %RED%  Aborted.%RESET%
    echo.
    if not defined NON_INTERACTIVE pause
    exit /b 2
)

:: === Run steps ==============================================
set "PASS=0"
set "FAIL=0"

call :run_step "01_restore_point.bat"     "System Restore Point"
call :run_step "02_services_manual.bat"   "Services -> Manual"
call :run_step "03_disable_recall.bat"    "Disable Windows Recall"
call :run_step "04_disable_telemetry.bat" "Disable Telemetry"
call :run_step "05_power_plan.bat"        "Power Plan (High Performance)"
call :run_step "06_visual_tweaks.bat"     "Visual Performance Tweaks"
call :run_step "07_network_tweaks.bat"    "Network Tweaks"
call :run_step "08_privacy_tweaks.bat"    "Privacy Tweaks"
call :run_step "09_startup_cleanup.bat"   "Startup Audit (Read-Only)"
call :run_step "11_remove_bloatware.bat"  "Remove Pure Bloatware"
call :run_step "12_system_cleanup.bat"    "System and Network Cleanup"
call :run_step "13_win11_debloat.bat"     "Windows 11 Debloat (Copilot, Recall, Widgets, Telemetry)"

:: === Summary ================================================
echo.
echo  %CYAN%  ====================================================%RESET%
echo  %GREEN%  [OK] Completed: %PASS%   %RED%[ERR] Failed: %FAIL%%RESET%
echo  %DIM%  Full log: %LOG_FILE%%RESET%
echo  %CYAN%  ====================================================%RESET%
echo.
echo  %YELLOW%  A system restart is recommended to apply all changes.%RESET%
echo.
if not defined NON_INTERACTIVE pause
if not "%FAIL%"=="0" exit /b 1
exit /b 0

:: ============================================================
:run_step  <script_file>  <description>
:: ============================================================
echo.
echo  %CYAN%  +--[ %~2 ]%RESET%
set "STEP_ANS="
if defined AUTO_CONFIRM ( set "STEP_ANS=Y" ) else ( set /p "STEP_ANS=  +-- Run this step? (Y/N/Q to quit): " )

if /i "%STEP_ANS%"=="Q" (
    echo.
    echo  %RED%  Execution stopped by user.%RESET%
    echo.
    if not defined NON_INTERACTIVE pause
    exit /b 2
)
if /i not "%STEP_ANS%"=="Y" (
    echo  %YELLOW%     Skipped.%RESET%
    goto :EOF
)

call "%SCRIPT_DIR%%~1"
if %errorLevel% == 0 (
    echo  %GREEN%     [+] Done.%RESET%
    call "%LIB%\logger.bat" "STEP %~2 - OK" "INFO"
    set /a PASS+=1
) else (
    echo  %RED%     [!] Error occurred. Check log file.%RESET%
    call "%LIB%\logger.bat" "STEP %~2 - FAILED" "ERROR"
    set /a FAIL+=1
)
goto :EOF
