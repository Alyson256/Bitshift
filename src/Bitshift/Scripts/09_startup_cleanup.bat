@echo off
setlocal EnableExtensions

:: ============================================================
:: 09_startup_cleanup.bat — Startup Entry Audit (READ-ONLY)
::
:: Safely scans Windows startup registry keys and logon/startup
:: scheduled tasks using PowerShell (no shell-injection risk,
:: handles spaces and special characters). Makes NO changes.
::
:: Requires: Windows 10/11, Administrator (for HKLM keys)
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[09] Startup Entry Audit (Read-Only)%RESET%
echo  %DIM%  Scanning startup registry locations and scheduled tasks...%RESET%
echo.

powershell -NoProfile -NonInteractive -Command ^
    "$keys = @(" ^
    "  'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'," ^
    "  'HKCU:\Software\Microsoft\Windows\CurrentVersion\RunOnce'," ^
    "  'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Run'," ^
    "  'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\RunOnce'," ^
    "  'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Run'" ^
    "); " ^
    "$found = 0; " ^
    "$logPath = $env:LOG_FILE; " ^
    "foreach ($k in $keys) { " ^
    "  Write-Host ('  [KEY] ' + $k); " ^
    "  if (Test-Path $k) { " ^
    "    $item = Get-ItemProperty -Path $k -ErrorAction SilentlyContinue; " ^
    "    if ($item) { " ^
    "      $props = $item.PSObject.Properties | Where-Object { $_.Name -notin @('PSPath','PSParentPath','PSChildName','PSDrive','PSProvider') }; " ^
    "      foreach ($p in $props) { " ^
    "        $line = '    [' + $p.Name + '] = ' + $p.Value; " ^
    "        Write-Host $line; " ^
    "        if ($logPath) { Add-Content -LiteralPath $logPath -Value ('STARTUP: [' + $k + '] ' + $p.Name + ' = ' + $p.Value) -ErrorAction SilentlyContinue } " ^
    "        $found++; " ^
    "      } " ^
    "    } " ^
    "  } " ^
    "} " ^
    "Write-Host ''; " ^
    "Write-Host '  [TASKS] Scheduled tasks with startup/logon triggers'; " ^
    "$tasks = Get-ScheduledTask -ErrorAction SilentlyContinue | Where-Object { $_.State -ne 'Disabled' -and ($_.Triggers | Where-Object { $_.CimClass.CimClassName -match 'BootTrigger|LogonTrigger' }) }; " ^
    "foreach ($t in $tasks) { Write-Host ('    ' + $t.TaskPath + $t.TaskName) } " ^
    "Write-Host ''; " ^
    "Write-Host ('  Total registry startup entries found: ' + $found);"

set "AUDIT_EXIT=%errorLevel%"
echo.
echo  %DIM%  Tip: Open Task Manager ^> Startup Apps to disable unwanted entries.%RESET%
echo  %DIM%  This script made NO changes to your system.%RESET%
echo.

if not "%AUDIT_EXIT%"=="0" exit /b %AUDIT_EXIT%
if defined LOG_FILE call "%~dp0_lib\logger.bat" "Startup audit completed" "INFO"
exit /b 0
