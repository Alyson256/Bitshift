@echo off
setlocal EnableExtensions

:: ============================================================
:: 19_network_disable_eee.bat — Disable Ethernet Power Saving & EEE
::
:: Disables Energy-Efficient Ethernet (EEE), Green Ethernet,
:: and Power Saving Mode strictly on physical Ethernet (802.3)
:: adapters. Preserves Wi-Fi power management and Wake-on-LAN.
:: Requires: Administrator
:: Undo: 10_undo_all.bat restores Ethernet EEE defaults
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[19] Disable Ethernet Energy-Efficient Mode ^(EEE^) & Power Saving%RESET%
echo  %DIM%  Configuring physical Ethernet ^(802.3^) adapters ^(preserving Wi-Fi & WoL^)...%RESET%
echo.

powershell -NoProfile -NonInteractive -Command ^
    "$adapters = @(Get-NetAdapter -Physical -ErrorAction SilentlyContinue | Where-Object { $_.Status -eq 'Up' -and ($_.PhysicalMediaType -match '802\.3|Ethernet' -or $_.MediaType -match '802\.3|Ethernet') }); " ^
    "if ($adapters.Count -eq 0) { Write-Host '  [-] No active physical Ethernet (802.3) adapters detected. Wi-Fi adapters left untouched.'; exit 0 } " ^
    "foreach ($nic in $adapters) { " ^
    "  foreach ($prop in @('*EEE','EEELinkAdvertisement','*GreenEthernet','PowerSavingMode')) { " ^
    "    $existing = Get-NetAdapterAdvancedProperty -Name $nic.Name -RegistryKeyword $prop -ErrorAction SilentlyContinue; " ^
    "    if ($existing) { Set-NetAdapterAdvancedProperty -Name $nic.Name -RegistryKeyword $prop -RegistryValue 0 -NoRestart -ErrorAction SilentlyContinue; } " ^
    "  } " ^
    "  $regPath = Get-ChildItem 'HKLM:\SYSTEM\CurrentControlSet\Control\Class\{4D36E972-E325-11CE-BFC1-08002BE10318}' -ErrorAction SilentlyContinue | Where-Object { (Get-ItemProperty $_.PSPath -ErrorAction SilentlyContinue).NetCfgInstanceId -eq $nic.InterfaceGuid }; " ^
    "  foreach ($r in $regPath) { Set-ItemProperty $r.PSPath -Name 'PnPCapabilities' -Value 24 -Type DWord -Force -ErrorAction SilentlyContinue; } " ^
    "  Write-Host ('  [+] EEE / power saving disabled on Ethernet adapter: ' + $nic.Name); " ^
    "}"

set "EEE_EXIT=%errorLevel%"
echo.
if not "%EEE_EXIT%"=="0" (
    echo  %RED%  [ERROR] Failed to configure Ethernet EEE properties.%RESET%
    if defined LOG_FILE call "%~dp0_lib\logger.bat" "Ethernet EEE configuration failed" "ERROR"
    exit /b %EEE_EXIT%
)

echo  %GREEN%  [+] Ethernet power saving and EEE disabled ^(Wi-Fi & Wake-on-LAN preserved^).%RESET%
if defined LOG_FILE call "%~dp0_lib\logger.bat" "Ethernet EEE / power saving disabled" "SUCCESS"
exit /b 0
