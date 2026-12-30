@echo off
setlocal EnableExtensions

:: ============================================================
:: 11_remove_bloatware.bat — Remove Pure Bloatware & Sponsored Apps
::
:: Removes only clearly non-essential sponsored/promotional UWP
:: bloatware. Preserves user productivity, work, media, and gaming
:: apps (Teams Work/School, Outlook, OneDrive, Xbox/Game Pass,
:: Clipchamp, Spotify, Media Player, To Do, Power Automate).
::
:: Requires: Windows 10/11, Administrator
:: Undo: Reinstall any removed package from Microsoft Store
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[11] Remove Pure Bloatware & Sponsored Apps%RESET%
echo  %DIM%  Removing promotional and non-essential Bing/OEM UWP packages...%RESET%
echo  %DIM%  Preserving Teams ^(Work/School^), Outlook, OneDrive, Xbox, and user media apps.%RESET%
echo.

powershell -NoProfile -NonInteractive -Command ^
    "$targets = @(" ^
    "  @{ Name='Microsoft.BingNews'; Label='Microsoft News' }," ^
    "  @{ Name='Microsoft.BingWeather'; Label='Microsoft Weather' }," ^
    "  @{ Name='Microsoft.BingFinance'; Label='Microsoft Finance' }," ^
    "  @{ Name='Microsoft.BingSports'; Label='Microsoft Sports' }," ^
    "  @{ Name='Microsoft.BingSearch'; Label='Bing Search integration' }," ^
    "  @{ Name='Microsoft.MicrosoftSolitaireCollection'; Label='Solitaire Collection' }," ^
    "  @{ Name='Microsoft.WindowsMaps'; Label='Maps' }," ^
    "  @{ Name='Microsoft.WindowsFeedbackHub'; Label='Feedback Hub' }," ^
    "  @{ Name='Microsoft.Getstarted'; Label='Tips / Get Started' }," ^
    "  @{ Name='Microsoft.MicrosoftOfficeHub'; Label='Office Hub' }," ^
    "  @{ Name='Microsoft.549981C3F5F10'; Label='Cortana (legacy standalone)' }," ^
    "  @{ Name='MicrosoftTeams'; Label='Teams (legacy consumer chat)' }," ^
    "  @{ Name='Microsoft.MixedReality.Portal'; Label='Mixed Reality Portal' }," ^
    "  @{ Name='Microsoft.People'; Label='People' }," ^
    "  @{ Name='Microsoft.SkypeApp'; Label='Skype (pre-installed)' }," ^
    "  @{ Name='king.com.CandyCrushSaga'; Label='Candy Crush Saga' }," ^
    "  @{ Name='king.com.CandyCrushFriends'; Label='Candy Crush Friends' }," ^
    "  @{ Name='Disney.37853D22215B2'; Label='Disney+ (promo stub)' }," ^
    "  @{ Name='Facebook.InstagramApp'; Label='Instagram (promo stub)' }," ^
    "  @{ Name='TikTok.TikTok'; Label='TikTok (promo stub)' }," ^
    "  @{ Name='BytedancePte.Ltd.TikTok'; Label='TikTok alt (promo stub)' }" ^
    "); " ^
    "$removed = 0; $skipped = 0; $failed = 0; " ^
    "foreach ($t in $targets) { " ^
    "  $pkgs = @(Get-AppxPackage -Name $t.Name -AllUsers -ErrorAction SilentlyContinue); " ^
    "  if ($pkgs.Count -gt 0) { " ^
    "    try { " ^
    "      $pkgs | Remove-AppxPackage -AllUsers -ErrorAction Stop; " ^
    "      Write-Host ('  [+] Removed: ' + $t.Label + ' (' + $t.Name + ')'); " ^
    "      $removed++; " ^
    "    } catch { " ^
    "      Write-Host ('  [!] Could not remove: ' + $t.Label + ' - ' + $_.Exception.Message); " ^
    "      $failed++; " ^
    "    } " ^
    "  } else { " ^
    "    $skipped++; " ^
    "  } " ^
    "} " ^
    "Write-Host ''; " ^
    "Write-Host ('  Summary: Removed=' + $removed + ' | Not installed=' + $skipped + ' | Failed=' + $failed); " ^
    "if ($failed -gt 0) { exit 1 } else { exit 0 }"

set "DEBLOAT_EXIT=%errorLevel%"
echo.
if "%DEBLOAT_EXIT%"=="0" (
    echo  %GREEN%  [+] Pure bloatware cleanup completed.%RESET%
    if defined LOG_FILE call "%~dp0_lib\logger.bat" "Pure bloatware cleanup completed" "SUCCESS"
    echo.
    exit /b 0
)

echo  %YELLOW%  [!] Bloatware cleanup completed with some package removal errors.%RESET%
if defined LOG_FILE call "%~dp0_lib\logger.bat" "Bloatware cleanup completed with errors" "WARN"
echo.
exit /b %DEBLOAT_EXIT%
