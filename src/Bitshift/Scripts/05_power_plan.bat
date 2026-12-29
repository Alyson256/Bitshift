@echo off
setlocal EnableExtensions

:: ============================================================
:: 05_power_plan.bat — Set High Performance Power Plan
::
:: Activates the built-in "High Performance" power plan safely
:: without creating orphaned duplicate power schemes.
:: Preserves hibernation in non-interactive mode (safe for laptops).
::
:: Requires: Windows 10/11, Administrator
:: Undo: 10_undo_all.bat restores "Balanced" plan & defaults
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[05] Power Plan - High Performance%RESET%
echo  %DIM%  Configuring power settings for maximum responsiveness...%RESET%
echo.

set "HIGH_PERF=8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c"
set "PLAN_OK=0"

powercfg /setactive %HIGH_PERF% >nul 2>&1
if %errorLevel% == 0 (
    echo  %GREEN%  [+]%RESET% High Performance plan activated.
    set "PLAN_OK=1"
) else (
    :: Instantiate with the exact canonical destination GUID so no orphan copies accumulate
    powercfg -duplicatescheme %HIGH_PERF% %HIGH_PERF% >nul 2>&1
    powercfg /setactive %HIGH_PERF% >nul 2>&1
    if %errorLevel% == 0 (
        echo  %GREEN%  [+]%RESET% High Performance plan restored and activated.
        set "PLAN_OK=1"
    ) else (
        echo  %YELLOW%  [!]%RESET% High Performance scheme is restricted by firmware ^(Modern Standby S0^).
        echo  %DIM%      Applying USB and disk responsiveness tweaks to the active power scheme.%RESET%
    )
)

:: ── USB Selective Suspend (AC) ───────────────────────────────
powercfg /setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 0 >nul 2>&1
echo  %GREEN%  [+]%RESET% USB Selective Suspend disabled ^(AC^)

:: ── Hard Disk Sleep (AC) ─────────────────────────────────────
powercfg /setacvalueindex SCHEME_CURRENT 0012ee47-9041-4b5d-9b77-535fba8b1442 6738e2c4-e8a5-4a42-b16a-e040e769756e 0 >nul 2>&1
echo  %GREEN%  [+]%RESET% Hard disk sleep disabled ^(AC^)

powercfg /setactive SCHEME_CURRENT >nul 2>&1

:: ── Hibernate (opt-in only; safe default = N in AUTO_CONFIRM)
echo.
set "HIB_ANS="
if not "%~1"=="" (
    set "HIB_ANS=%~1"
) else if defined AUTO_CONFIRM (
    set "HIB_ANS=N"
) else (
    set /p "HIB_ANS=  Disable Hibernate? Frees hiberfil.sys disk space (Y/N): "
)
if /i "%HIB_ANS%"=="/Y" set "HIB_ANS=Y"

if /i "%HIB_ANS%"=="Y" (
    powercfg /h off >nul 2>&1
    echo  %GREEN%  [+]%RESET% Hibernate disabled - hiberfil.sys removed.
) else (
    echo  %DIM%  [-]%RESET% Hibernate preserved ^(safe for laptops and battery protection^).
)

:: ── Fast Startup ─────────────────────────────────────────────
reg add "HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Power" ^
    /v "HiberbootEnabled" /t REG_DWORD /d 0 /f >nul 2>&1
echo  %GREEN%  [+]%RESET% Fast Startup disabled  %DIM%(prevents hybrid-sleep driver issues)%RESET%

echo.
echo  %GREEN%  [+] Power plan configuration completed.%RESET%
echo.

if defined LOG_FILE call "%~dp0_lib\logger.bat" "Power plan configured" "SUCCESS"
exit /b 0
