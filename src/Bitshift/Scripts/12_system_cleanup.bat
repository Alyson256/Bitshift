@echo off
setlocal EnableExtensions

:: ============================================================
:: 12_system_cleanup.bat — System and Network Cache Cleanup
::
:: Safely clears DNS cache, stale user/Windows temp files
:: (preserving %TEMP%\.net and %TEMP%\Bitshift), and Windows
:: Update download cache. Does NOT empty the Recycle Bin.
::
:: Requires: Windows 10/11, Administrator
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[12] System and Network Cache Cleanup%RESET%
echo  %DIM%  Clearing temporary files, DNS cache, and Windows Update cache...%RESET%
echo.

:: ── Network / DNS Cache ──────────────────────────────────────
ipconfig /flushdns >nul 2>&1
if %errorLevel% == 0 (
    echo  %GREEN%  [+]%RESET% DNS Resolver Cache flushed
) else (
    echo  %YELLOW%  [-]%RESET% Failed to flush DNS cache
)

:: ── User Temp & Windows Temp (skipping .net single-file & Bitshift)
echo  %DIM%  Clearing stale temporary files ^(preserving .NET bundle & BitShift^)...%RESET%
powershell -NoProfile -NonInteractive -Command ^
    "$protected = @('.net', 'Bitshift'); " ^
    "$roots = @($env:TEMP, (Join-Path $env:SystemRoot 'Temp')) | Select-Object -Unique; " ^
    "$removed = 0; " ^
    "foreach ($root in $roots) { " ^
    "  if (-not $root -or -not (Test-Path -LiteralPath $root)) { continue } " ^
    "  foreach ($item in (Get-ChildItem -LiteralPath $root -Force -ErrorAction SilentlyContinue)) { " ^
    "    if ($item.PSIsContainer -and ($protected -contains $item.Name)) { continue } " ^
    "    if ($item.Attributes -band [System.IO.FileAttributes]::ReparsePoint) { continue } " ^
    "    try { Remove-Item -LiteralPath $item.FullName -Recurse -Force -ErrorAction Stop; $removed++ } catch {} " ^
    "  } " ^
    "} " ^
    "Write-Host ('  [+] Temporary items cleared: ' + $removed)"

:: ── Windows Update Download Cache (respecting initial service state)
echo  %DIM%  Clearing Windows Update download cache...%RESET%
powershell -NoProfile -NonInteractive -Command ^
    "$wu = Get-Service -Name 'wuauserv' -ErrorAction SilentlyContinue; " ^
    "$bits = Get-Service -Name 'bits' -ErrorAction SilentlyContinue; " ^
    "$wuWasRunning = ($wu -and $wu.Status -eq 'Running'); " ^
    "$bitsWasRunning = ($bits -and $bits.Status -eq 'Running'); " ^
    "try { " ^
    "  if ($wuWasRunning) { Stop-Service -Name 'wuauserv' -Force -ErrorAction SilentlyContinue } " ^
    "  if ($bitsWasRunning) { Stop-Service -Name 'bits' -Force -ErrorAction SilentlyContinue } " ^
    "  $dl = Join-Path $env:SystemRoot 'SoftwareDistribution\Download'; " ^
    "  if (Test-Path -LiteralPath $dl) { " ^
    "    Get-ChildItem -LiteralPath $dl -Force -ErrorAction SilentlyContinue | ForEach-Object { " ^
    "      try { Remove-Item -LiteralPath $_.FullName -Recurse -Force -ErrorAction Stop } catch {} " ^
    "    } " ^
    "  } " ^
    "  Write-Host '  [+] Windows Update Download cache cleared'; " ^
    "} finally { " ^
    "  if ($wuWasRunning) { Start-Service -Name 'wuauserv' -ErrorAction SilentlyContinue } " ^
    "  if ($bitsWasRunning) { Start-Service -Name 'bits' -ErrorAction SilentlyContinue } " ^
    "}"

echo.
echo  %GREEN%  [+] System cache cleanup completed ^(Recycle Bin was left untouched^).%RESET%
echo.

if defined LOG_FILE call "%~dp0_lib\logger.bat" "System and Network cleanup completed" "SUCCESS"
exit /b 0
