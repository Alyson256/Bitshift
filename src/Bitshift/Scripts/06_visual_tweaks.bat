@echo off
setlocal EnableExtensions

:: ============================================================
:: 06_visual_tweaks.bat — Visual Performance Optimization
::
:: Reduces unnecessary animations, shadows, and transparency.
:: Keeps ClearType font smoothing enabled (readability).
:: Broadcasts WM_SETTINGCHANGE instead of force-killing Explorer,
:: preserving active file transfers and clean desktop env vars.
::
:: Requires: Windows 10/11, Administrator
:: Undo: 10_undo_all.bat restores Windows visual defaults
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[06] Visual Performance Tweaks%RESET%
echo  %DIM%  Disabling animations, shadows, and transparency effects...%RESET%
echo.

set "ERR=0"

reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects" ^
    /v "VisualFXSetting" /t REG_DWORD /d 2 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% VisualFXSetting = Custom ^(2^)

reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize" ^
    /v "EnableTransparency" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% Transparency effects - disabled

powershell -NoProfile -NonInteractive -Command ^
    "$p = 'HKCU:\Control Panel\Desktop'; $n = 'UserPreferencesMask'; $m = (Get-ItemProperty $p -Name $n -ErrorAction SilentlyContinue).$n; if ($m -and $m.Length -gt 0) { $m[0] = [byte]($m[0] -band 0x5F); Set-ItemProperty $p -Name $n -Value $m -Type Binary }" >nul 2>&1
echo  %GREEN%  [+]%RESET% UserPreferencesMask updated ^(minimal animations^)

reg add "HKCU\Control Panel\Desktop" ^
    /v "MenuShowDelay" /t REG_SZ /d "0" /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% Menu show delay = 0ms

reg add "HKCU\Control Panel\Desktop\WindowMetrics" ^
    /v "MinAnimate" /t REG_SZ /d "0" /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% Window minimize/maximize animation - disabled

reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" ^
    /v "ListviewAlphaSelect"  /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" ^
    /v "ListviewShadow"       /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" ^
    /v "TaskbarAnimations"    /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" ^
    /v "ExtendedUIHoverTime"  /t REG_DWORD /d 1 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% Listview alpha, shadows, taskbar animations - disabled

reg add "HKCU\Control Panel\Desktop" ^
    /v "CursorBlinkRate" /t REG_SZ /d "530" /f >nul 2>&1

reg add "HKCU\Control Panel\Desktop" ^
    /v "FontSmoothing" /t REG_SZ /d "2" /f >nul 2>&1
reg add "HKCU\Control Panel\Desktop" ^
    /v "FontSmoothingType" /t REG_DWORD /d 2 /f >nul 2>&1
echo  %GREEN%  [+]%RESET% ClearType font smoothing - kept enabled

:: Broadcast settings change safely without killing explorer.exe
powershell -NoProfile -NonInteractive -Command ^
    "Add-Type -TypeDefinition 'using System; using System.Runtime.InteropServices; public static class WinNotify { [DllImport(\"user32.dll\", SetLastError=true, CharSet=CharSet.Auto)] public static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint Msg, UIntPtr wParam, string lParam, uint fuFlags, uint uTimeout, out UIntPtr lpdwResult); }'; $res = [UIntPtr]::Zero; [WinNotify]::SendMessageTimeout([IntPtr]0xFFFF, 0x001A, [UIntPtr]::Zero, 'ImmersiveColorSet', 2, 1000, [ref]$res) | Out-Null" >nul 2>&1

echo.
if not "%ERR%"=="0" (
    echo  %RED%  [ERROR] Failed to apply one or more visual registry settings.%RESET%
    if defined LOG_FILE call "%~dp0_lib\logger.bat" "Visual tweaks failed" "ERROR"
    echo.
    exit /b 1
)

echo  %GREEN%  [+] Visual tweaks applied safely ^(Explorer was not force-killed^).%RESET%
echo  %DIM%      ClearType preserved. Sign out or restart Explorer for full taskbar refresh.%RESET%
echo.

if defined LOG_FILE call "%~dp0_lib\logger.bat" "Visual tweaks applied" "SUCCESS"
exit /b 0
