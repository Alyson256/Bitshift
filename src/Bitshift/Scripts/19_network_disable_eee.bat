@echo off
setlocal EnableExtensions

:: ============================================================
:: 19_network_disable_eee.bat — Disable Ethernet Power Saving & EEE
::
:: Disables Energy-Efficient Ethernet (EEE), Green Ethernet,
:: Power Saving Mode, and device sleep ("Allow the computer to
:: turn off this device to save power") on active network adapters.
:: Requires: Administrator
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[19] Disable Ethernet Energy-Efficient Mode (EEE) & Power Saving%RESET%
echo  %DIM%  Configuring physical network adapter power properties...%RESET%
echo.

powershell -NonInteractive -NoProfile -Command ^
    "$adapters = Get-NetAdapter -Physical -ErrorAction SilentlyContinue | Where-Object { $_.Status -eq 'Up' -or $_.MediaType -match '802\.3|Ethernet' }; " ^
    "foreach ($nic in $adapters) { " ^
    "  Disable-NetAdapterPowerManagement -Name $nic.Name -ErrorAction SilentlyContinue; " ^
    "  foreach ($prop in @('*EEE','EEELinkAdvertisement','*GreenEthernet','PowerSavingMode','EnablePME','*WakeOnPattern','*WakeOnMagicPacket')) { " ^
    "    $existing = Get-NetAdapterAdvancedProperty -Name $nic.Name -RegistryKeyword $prop -ErrorAction SilentlyContinue; " ^
    "    if ($existing) { Set-NetAdapterAdvancedProperty -Name $nic.Name -RegistryKeyword $prop -RegistryValue 0 -NoRestart -ErrorAction SilentlyContinue; } " ^
    "  } " ^
    "  $regPath = Get-ChildItem 'HKLM:\SYSTEM\CurrentControlSet\Control\Class\{4D36E972-E325-11CE-BFC1-08002BE10318}' -ErrorAction SilentlyContinue | Where-Object { (Get-ItemProperty $_.PSPath -ErrorAction SilentlyContinue).NetCfgInstanceId -eq $nic.InterfaceGuid }; " ^
    "  foreach ($r in $regPath) { Set-ItemProperty $r.PSPath -Name 'PnPCapabilities' -Value 24 -Type DWord -Force -ErrorAction SilentlyContinue; } " ^
    "  Write-Host ('  [+] Power saving / EEE disabled on: ' + $nic.Name); " ^
    "}"

echo.
echo  %GREEN%  [+] Ethernet power saving and EEE disabled.%RESET%
if defined LOG_FILE call "%~dp0_lib\logger.bat" "Ethernet EEE / power saving disabled" "SUCCESS"
exit /b 0
