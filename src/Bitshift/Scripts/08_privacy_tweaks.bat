@echo off
setlocal EnableExtensions

:: ============================================================
:: 08_privacy_tweaks.bat — Windows 10/11 Privacy Hardening
::
:: Disables advertising ID, activity history, typing/inking
:: personalization tracking, suggested content, and feedback
:: prompts. Preserves Windows Hello Biometrics, Location,
:: Camera, and Microphone user controls.
::
:: Requires: Windows 10/11, Administrator
:: Undo: 10_undo_all.bat restores all defaults
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[08] Privacy Tweaks%RESET%
echo  %DIM%  Disabling advertising ID, activity history, typing tracking, and suggestions...%RESET%
echo.

set "ERR=0"

:: ── Advertising ID ───────────────────────────────────────────
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo" ^
    /v "Enabled" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\AdvertisingInfo" ^
    /v "DisabledByGroupPolicy" /t REG_DWORD /d 1 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% Advertising ID - disabled

:: ── Typing & Inking Personalization History ──────────────────
reg add "HKCU\Software\Microsoft\Input\TIPC" ^
    /v "Enabled" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% Typing and inking telemetry - disabled

:: ── Activity History / Timeline ──────────────────────────────
reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\System" ^
    /v "EnableActivityFeed" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\System" ^
    /v "PublishUserActivities" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\System" ^
    /v "UploadUserActivities" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% Activity history / Timeline - disabled

:: ── Windows Feedback ─────────────────────────────────────────
reg add "HKCU\Software\Microsoft\Siuf\Rules" ^
    /v "NumberOfSIUFInPeriod" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection" ^
    /v "DoNotShowFeedbackNotifications" /t REG_DWORD /d 1 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% Windows Feedback prompts - disabled

:: ── Start Menu suggestions / Silent app installs ─────────────
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" ^
    /v "SubscribedContent-338387Enabled" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" ^
    /v "SubscribedContent-338388Enabled" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" ^
    /v "SubscribedContent-338389Enabled" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" ^
    /v "SubscribedContent-353698Enabled" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" ^
    /v "SystemPaneSuggestionsEnabled" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" ^
    /v "SilentInstalledAppsEnabled" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% Start menu suggestions + silent app installs - disabled

:: ── Cortana / Search consent ─────────────────────────────────
reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\Windows Search" ^
    /v "AllowCortana" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Search" ^
    /v "CortanaConsent" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% Cortana consent - revoked

echo.
if not "%ERR%"=="0" (
    echo  %RED%  [ERROR] Failed to write one or more privacy settings.%RESET%
    if defined LOG_FILE call "%~dp0_lib\logger.bat" "Privacy tweaks failed" "ERROR"
    echo.
    exit /b 1
)

echo  %GREEN%  [+] Privacy settings hardened.%RESET%
echo  %DIM%      Windows Hello Biometrics, Location, Camera, and Microphone were preserved.%RESET%
echo.

if defined LOG_FILE call "%~dp0_lib\logger.bat" "Privacy tweaks applied" "SUCCESS"
exit /b 0
