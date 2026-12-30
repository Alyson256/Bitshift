@echo off
setlocal EnableExtensions

:: ============================================================
:: 13_win11_debloat.bat — Windows 11 Debloat & Telemetry Suite
::
:: Reversible Windows 11 cleanup using official policy keys and
:: pure bloatware removal (preserves Work/School Teams, Outlook,
:: OneDrive, Xbox/Game Pass, Clipchamp, and user media apps):
::   1. Disables Windows 11 Copilot AI and Taskbar button
::   2. Disables Windows 11 Recall (AI Snapshots)
::   3. Disables Widgets Board and News Taskbar feed
::   4. Disables Bing web searches & suggestions in Start Menu
::   5. Blocks Consumer Experience silent sponsored app installs
::   6. Removes Taskbar Chat integration icon
::   7. Reduces Windows 11 diagnostic telemetry policies
::   8. Removes pure sponsored/Bing UWP bloatware packages
::
:: Requires: Windows 10/11, Administrator privileges
:: Undo: 10_undo_all.bat restores all policy keys
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%%BOLD%  ====================================================%RESET%
echo  %CYAN%%BOLD%          WINDOWS 11 DEBLOAT - CONSOLIDATED SUITE     %RESET%
echo  %CYAN%%BOLD%  ====================================================%RESET%
echo.
echo  %DIM%  Disabling Copilot, Recall, widgets, ads, and pure bloatware...%RESET%
echo.

set "ERR=0"

:: ── [1/8] Disable Windows 11 Copilot ─────────────────────────
echo  %CYAN%[1/8] Disabling Windows 11 Copilot and AI integration...%RESET%
reg add "HKCU\Software\Policies\Microsoft\Windows\WindowsCopilot" /v "TurnOffWindowsCopilot" /t REG_DWORD /d 1 /f >nul 2>&1 || set "ERR=1"
reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot" /v "TurnOffWindowsCopilot" /t REG_DWORD /d 1 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" /v "ShowCopilotButton" /t REG_DWORD /d 0 /f >nul 2>&1
echo  %GREEN%  [+]%RESET% Windows Copilot - disabled via policy

:: ── [2/8] Disable Windows 11 Recall ──────────────────────────
echo  %CYAN%[2/8] Disabling Windows 11 Recall ^(AI Snapshots^)...%RESET%
reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI" /v "DisableAIDataAnalysis" /t REG_DWORD /d 1 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Policies\Microsoft\Windows\WindowsAI" /v "DisableAIDataAnalysis" /t REG_DWORD /d 1 /f >nul 2>&1 || set "ERR=1"
reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI" /v "AllowRecallEnablement" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
sc query "CoreAIPlatform" >nul 2>&1
if %errorLevel% == 0 (
    sc stop "CoreAIPlatform" >nul 2>&1
    sc config "CoreAIPlatform" start=demand >nul 2>&1
)
echo  %GREEN%  [+]%RESET% Windows Recall - disabled

:: ── [3/8] Disable Widgets & News Feed ────────────────────────
echo  %CYAN%[3/8] Disabling Widgets and Taskbar news feed...%RESET%
reg add "HKLM\SOFTWARE\Policies\Microsoft\Dsh" /v "AllowNewsAndInterests" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" /v "TaskbarDa" /t REG_DWORD /d 0 /f >nul 2>&1
echo  %GREEN%  [+]%RESET% Widgets and News feed - disabled

:: ── [4/8] Disable Bing Web Search in Start Menu ──────────────
echo  %CYAN%[4/8] Disabling Bing web searches in Start Menu...%RESET%
reg add "HKCU\Software\Policies\Microsoft\Windows\Explorer" /v "DisableSearchBoxSuggestions" /t REG_DWORD /d 1 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Search" /v "BingSearchEnabled" /t REG_DWORD /d 0 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Search" /v "ConnectedSearchUseWeb" /t REG_DWORD /d 0 /f >nul 2>&1
echo  %GREEN%  [+]%RESET% Start Menu Bing web search - disabled

:: ── [5/8] Block Consumer Experience (Sponsored Installs) ─────
echo  %CYAN%[5/8] Blocking silent sponsored app installations...%RESET%
reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\CloudContent" /v "DisableWindowsConsumerFeatures" /t REG_DWORD /d 1 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" /v "SilentInstalledAppsEnabled" /t REG_DWORD /d 0 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" /v "SystemPaneSuggestionsEnabled" /t REG_DWORD /d 0 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" /v "SubscribedContent-338388Enabled" /t REG_DWORD /d 0 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" /v "SubscribedContent-338389Enabled" /t REG_DWORD /d 0 /f >nul 2>&1
echo  %GREEN%  [+]%RESET% Consumer Experience and ad suggestions - blocked

:: ── [6/8] Hide Taskbar Chat Icon ─────────────────────────────
echo  %CYAN%[6/8] Hiding Taskbar Chat icon...%RESET%
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" /v "TaskbarMn" /t REG_DWORD /d 0 /f >nul 2>&1
echo  %GREEN%  [+]%RESET% Taskbar Chat icon - hidden

:: ── [7/8] Reduce Windows 11 Telemetry ────────────────────────
echo  %CYAN%[7/8] Reducing Windows 11 diagnostic telemetry...%RESET%
reg add "HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection" /v "AllowTelemetry" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Diagnostics\DiagTrack" /v "ShowDiagTrackTelemetry" /t REG_DWORD /d 0 /f >nul 2>&1
sc config "DiagTrack" start=demand >nul 2>&1
sc config "dmwappushservice" start=demand >nul 2>&1
echo  %GREEN%  [+]%RESET% Telemetry policies set to minimum

:: ── [8/8] Remove Pure Sponsored/Bing Bloatware ───────────────
echo  %CYAN%[8/8] Removing pure sponsored and Bing UWP bloatware...%RESET%
powershell -NoProfile -NonInteractive -Command ^
    "$targets = @(" ^
    "  @{ Name='Microsoft.BingNews'; Label='Microsoft News' }," ^
    "  @{ Name='Microsoft.BingWeather'; Label='Microsoft Weather' }," ^
    "  @{ Name='Microsoft.BingFinance'; Label='Microsoft Finance' }," ^
    "  @{ Name='Microsoft.BingSports'; Label='Microsoft Sports' }," ^
    "  @{ Name='Microsoft.BingSearch'; Label='Bing Search App' }," ^
    "  @{ Name='MicrosoftTeams'; Label='Teams (legacy consumer)' }," ^
    "  @{ Name='Microsoft.Getstarted'; Label='Tips / Get Started' }," ^
    "  @{ Name='Microsoft.WindowsFeedbackHub'; Label='Feedback Hub' }," ^
    "  @{ Name='Microsoft.MicrosoftSolitaireCollection'; Label='Solitaire Collection' }," ^
    "  @{ Name='Microsoft.MixedReality.Portal'; Label='Mixed Reality Portal' }," ^
    "  @{ Name='Microsoft.People'; Label='People' }," ^
    "  @{ Name='Microsoft.549981C3F5F10'; Label='Cortana (legacy)' }," ^
    "  @{ Name='Disney.37853D22215B2'; Label='Disney+ (promo stub)' }," ^
    "  @{ Name='king.com.CandyCrushSaga'; Label='Candy Crush Saga' }," ^
    "  @{ Name='TikTok.TikTok'; Label='TikTok (promo stub)' }" ^
    "); " ^
    "$removed = 0; $skipped = 0; " ^
    "foreach ($t in $targets) { " ^
    "  $pkgs = @(Get-AppxPackage -Name $t.Name -AllUsers -ErrorAction SilentlyContinue); " ^
    "  if ($pkgs.Count -gt 0) { " ^
    "    try { $pkgs | Remove-AppxPackage -AllUsers -ErrorAction Stop; Write-Host ('  [+] Removed: ' + $t.Label); $removed++ } catch { Write-Host ('  [!] Skipped: ' + $t.Label) } " ^
    "  } else { $skipped++ } " ^
    "} " ^
    "Write-Host ('  Packages removed: ' + $removed + ' (Not present: ' + $skipped + ')')"

echo.
if not "%ERR%"=="0" (
    echo  %RED%  [ERROR] One or more Windows 11 policy keys could not be written.%RESET%
    if defined LOG_FILE call "%~dp0_lib\logger.bat" "Win11 Debloat had policy errors" "ERROR"
    echo.
    exit /b 1
)

echo  %GREEN%  [+] Windows 11 debloat completed successfully.%RESET%
echo.

if defined LOG_FILE call "%~dp0_lib\logger.bat" "Win11 Debloat completed" "SUCCESS"
exit /b 0
