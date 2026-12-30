@echo off
setlocal EnableExtensions

:: ============================================================
:: 01_restore_point.bat — Create a System Restore Point
:: Creates a timestamped restore point before any changes and
:: verifies that Windows actually registered a new restore point.
:: Requires: Windows 10/11, Administrator, System Protection ON
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[01] System Restore Point%RESET%
echo  %DIM%  Creating a restore point on %SystemDrive%\ before applying optimizations...%RESET%
echo.

powershell -NoProfile -NonInteractive -Command ^
    "$ErrorActionPreference = 'Stop'; " ^
    "$drive = ($env:SystemDrive.TrimEnd('\') + '\'); " ^
    "try { Enable-ComputerRestore -Drive $drive -ErrorAction SilentlyContinue } catch {} " ^
    "$before = @(Get-ComputerRestorePoint -ErrorAction SilentlyContinue | Sort-Object SequenceNumber -Descending); " ^
    "$prevSeq = if ($before.Count -gt 0) { [int]$before[0].SequenceNumber } else { -1 }; " ^
    "$desc = 'BITSHIFT - Pre-optimization ' + (Get-Date -Format 'yyyy-MM-dd HH:mm'); " ^
    "$warnings = $null; " ^
    "Checkpoint-Computer -Description $desc -RestorePointType 'MODIFY_SETTINGS' -WarningVariable warnings; " ^
    "$after = @(Get-ComputerRestorePoint -ErrorAction SilentlyContinue | Sort-Object SequenceNumber -Descending); " ^
    "$newSeq = if ($after.Count -gt 0) { [int]$after[0].SequenceNumber } else { -1 }; " ^
    "if ($newSeq -gt $prevSeq) { Write-Host ('  [+] Verified Restore Point #' + $newSeq + ' created.'); exit 0 } " ^
    "if ($warnings) { Write-Error ('Restore point skipped by Windows: ' + ($warnings -join ' ')); exit 2 } " ^
    "Write-Error 'No new restore point was registered by Windows Volume Shadow Copy / System Restore.'; exit 1"

set "RP_EXIT=%errorLevel%"

if "%RP_EXIT%"=="0" (
    echo  %GREEN%  [+] Restore point created and verified successfully.%RESET%
    if defined LOG_FILE call "%~dp0_lib\logger.bat" "Restore point created" "SUCCESS"
    echo.
    exit /b 0
)

echo  %RED%  [ERROR] Could not create a verified restore point (code %RP_EXIT%).%RESET%
echo  %DIM%          Possible causes: System Protection disabled, VSS service error,%RESET%
echo  %DIM%          or Windows 24-hour restore point frequency limit was reached.%RESET%
if defined LOG_FILE call "%~dp0_lib\logger.bat" "Restore point creation failed (code %RP_EXIT%)" "ERROR"
echo.
exit /b %RP_EXIT%
