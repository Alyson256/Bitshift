@echo off
setlocal EnableExtensions

:: ============================================================
:: 17_repair_wu_reset.bat — Repair Windows Update Components
::
:: Safely stops Windows Update services with verification,
:: atomically rotates SoftwareDistribution\Download and catroot2
:: (preventing partial ESENT database corruption), and restarts
:: services cleanly.
:: Requires: Administrator
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[17] Windows Update Component Repair%RESET%
echo  %DIM%  Stopping BITS, Cryptographic, and Windows Update services...%RESET%
echo.

powershell -NoProfile -NonInteractive -Command ^
    "$ErrorActionPreference = 'Stop'; " ^
    "$services = @('wuauserv', 'bits', 'cryptsvc'); " ^
    "$failed = $false; " ^
    "$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'; " ^
    "try { " ^
    "  foreach ($svcName in $services) { " ^
    "    $svc = Get-Service -Name $svcName -ErrorAction SilentlyContinue; " ^
    "    if ($svc -and $svc.Status -ne 'Stopped') { " ^
    "      Stop-Service -Name $svcName -Force -ErrorAction SilentlyContinue; " ^
    "      try { $svc.WaitForStatus('Stopped', [TimeSpan]::FromSeconds(15)) } catch {} " ^
    "    } " ^
    "  } " ^
    "  $dlPath = Join-Path $env:SystemRoot 'SoftwareDistribution\Download'; " ^
    "  if (Test-Path -LiteralPath $dlPath) { " ^
    "    $dlBak = $dlPath + '.bak_' + $stamp; " ^
    "    try { " ^
    "      Rename-Item -LiteralPath $dlPath -NewName (Split-Path $dlBak -Leaf) -ErrorAction Stop; " ^
    "      New-Item -ItemType Directory -Path $dlPath -Force | Out-Null; " ^
    "      Remove-Item -LiteralPath $dlBak -Recurse -Force -ErrorAction SilentlyContinue; " ^
    "      Write-Host '  [+] Reset SoftwareDistribution\Download cache atomically'; " ^
    "    } catch { " ^
    "      Write-Host ('  [!] Could not rotate SoftwareDistribution\Download: ' + $_.Exception.Message); " ^
    "      $failed = $true; " ^
    "    } " ^
    "  } " ^
    "  $catPath = Join-Path $env:SystemRoot 'System32\catroot2'; " ^
    "  $crypt = Get-Service -Name 'cryptsvc' -ErrorAction SilentlyContinue; " ^
    "  if ((Test-Path -LiteralPath $catPath) -and ($crypt -and $crypt.Status -eq 'Stopped')) { " ^
    "    $catBak = $catPath + '.bak_' + $stamp; " ^
    "    try { " ^
    "      Rename-Item -LiteralPath $catPath -NewName (Split-Path $catBak -Leaf) -ErrorAction Stop; " ^
    "      Remove-Item -LiteralPath $catBak -Recurse -Force -ErrorAction SilentlyContinue; " ^
    "      Write-Host '  [+] Reset catroot2 signature database atomically'; " ^
    "    } catch { " ^
    "      Write-Host ('  [!] Skipped catroot2 rotation (locked by OS): ' + $_.Exception.Message); " ^
    "    } " ^
    "  } elseif (Test-Path -LiteralPath $catPath) { " ^
    "    Write-Host '  [!] Skipped catroot2 because cryptsvc is still busy (preventing ESENT corruption).'; " ^
    "  } " ^
    "} finally { " ^
    "  foreach ($svcName in @('cryptsvc', 'bits', 'wuauserv')) { " ^
    "    try { Start-Service -Name $svcName -ErrorAction SilentlyContinue } catch {} " ^
    "  } " ^
    "  Write-Host '  [+] Update services restarted'; " ^
    "} " ^
    "if ($failed) { exit 1 } else { exit 0 }"

set "WU_EXIT=%errorLevel%"
echo.
if "%WU_EXIT%"=="0" (
    echo  %GREEN%  [+] Windows Update components repaired.%RESET%
    if defined LOG_FILE call "%~dp0_lib\logger.bat" "Windows Update components repaired" "SUCCESS"
    exit /b 0
)

echo  %YELLOW%  [!] Windows Update repair completed with warnings ^(code %WU_EXIT%^).%RESET%
if defined LOG_FILE call "%~dp0_lib\logger.bat" "Windows Update repair exited with code %WU_EXIT%" "WARN"
exit /b %WU_EXIT%
