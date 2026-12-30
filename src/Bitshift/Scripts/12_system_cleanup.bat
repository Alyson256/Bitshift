@echo off
setlocal EnableExtensions

:: ============================================================
:: 12_system_cleanup.bat — System and Network Cache Cleanup
::
:: Safely clears DNS cache, stale user/Windows temp files
:: (preserving %TEMP%\.net and %TEMP%\Bitshift, and blocking
:: NTFS junctions/symlinks at EVERY nesting depth), and Windows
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

:: ── User Temp & Windows Temp (anti-junction traversal at every depth)
echo  %DIM%  Clearing temporary files ^(blocking symlinks/junctions, preserving .net ^& BitShift^)...%RESET%
powershell -NoProfile -NonInteractive -Command ^
    "$protected = @('.net', 'Bitshift'); " ^
    "function Test-IsReparse([string]$p) { try { return (([System.IO.File]::GetAttributes($p) -band [System.IO.FileAttributes]::ReparsePoint) -ne 0) } catch { return $true } }; " ^
    "function Clear-DirSafe([string]$dir, [bool]$isRoot) { " ^
    "  if (-not $dir -or -not (Test-Path -LiteralPath $dir)) { return 0 } " ^
    "  if (Test-IsReparse $dir) { return 0 } " ^
    "  $count = 0; " ^
    "  foreach ($f in (Get-ChildItem -LiteralPath $dir -File -Force -ErrorAction SilentlyContinue)) { " ^
    "    if (Test-IsReparse $f.FullName) { continue } " ^
    "    try { [System.IO.File]::Delete($f.FullName); $count++ } catch {} " ^
    "  } " ^
    "  foreach ($d in (Get-ChildItem -LiteralPath $dir -Directory -Force -ErrorAction SilentlyContinue)) { " ^
    "    if ($isRoot -and ($protected -contains $d.Name)) { continue } " ^
    "    if (Test-IsReparse $d.FullName) { continue } " ^
    "    $count += Clear-DirSafe -dir $d.FullName -isRoot $false; " ^
    "    try { if ((Get-ChildItem -LiteralPath $d.FullName -Force -ErrorAction SilentlyContinue | Measure-Object).Count -eq 0) { [System.IO.Directory]::Delete($d.FullName, $false) } } catch {} " ^
    "  } " ^
    "  return $count; " ^
    "}; " ^
    "$roots = @($env:TEMP, (Join-Path $env:SystemRoot 'Temp')) | Select-Object -Unique; " ^
    "$removed = 0; " ^
    "foreach ($root in $roots) { $removed += Clear-DirSafe -dir $root -isRoot $true }; " ^
    "Write-Host ('  [+] Temporary files cleared safely: ' + $removed)"

:: ── Windows Update Download Cache (respecting initial service state)
echo  %DIM%  Clearing Windows Update download cache...%RESET%
powershell -NoProfile -NonInteractive -Command ^
    "function Test-IsReparse([string]$p) { try { return (([System.IO.File]::GetAttributes($p) -band [System.IO.FileAttributes]::ReparsePoint) -ne 0) } catch { return $true } }; " ^
    "function Clear-WuDirSafe([string]$dir) { " ^
    "  if (-not (Test-Path -LiteralPath $dir) -or (Test-IsReparse $dir)) { return } " ^
    "  foreach ($f in (Get-ChildItem -LiteralPath $dir -File -Force -ErrorAction SilentlyContinue)) { if (-not (Test-IsReparse $f.FullName)) { try { [System.IO.File]::Delete($f.FullName) } catch {} } } " ^
    "  foreach ($d in (Get-ChildItem -LiteralPath $dir -Directory -Force -ErrorAction SilentlyContinue)) { if (-not (Test-IsReparse $d.FullName)) { Clear-WuDirSafe $d.FullName; try { [System.IO.Directory]::Delete($d.FullName, $false) } catch {} } } " ^
    "}; " ^
    "$wu = Get-Service -Name 'wuauserv' -ErrorAction SilentlyContinue; " ^
    "$bits = Get-Service -Name 'bits' -ErrorAction SilentlyContinue; " ^
    "$wuWasRunning = ($wu -and $wu.Status -eq 'Running'); " ^
    "$bitsWasRunning = ($bits -and $bits.Status -eq 'Running'); " ^
    "try { " ^
    "  if ($wuWasRunning) { Stop-Service -Name 'wuauserv' -Force -ErrorAction SilentlyContinue } " ^
    "  if ($bitsWasRunning) { Stop-Service -Name 'bits' -Force -ErrorAction SilentlyContinue } " ^
    "  $dl = Join-Path $env:SystemRoot 'SoftwareDistribution\Download'; " ^
    "  Clear-WuDirSafe $dl; " ^
    "  Write-Host '  [+] Windows Update Download cache cleared safely'; " ^
    "} finally { " ^
    "  if ($wuWasRunning) { Start-Service -Name 'wuauserv' -ErrorAction SilentlyContinue } " ^
    "  if ($bitsWasRunning) { Start-Service -Name 'bits' -ErrorAction SilentlyContinue } " ^
    "}"

echo.
echo  %GREEN%  [+] System cache cleanup completed ^(Recycle Bin was left untouched^).%RESET%
echo.

if defined LOG_FILE call "%~dp0_lib\logger.bat" "System and Network cleanup completed" "SUCCESS"
exit /b 0
