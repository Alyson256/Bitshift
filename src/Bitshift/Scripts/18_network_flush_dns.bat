@echo off
setlocal EnableExtensions

:: ============================================================
:: 18_network_flush_dns.bat — Flush DNS & Refresh Local Cache
::
:: Clears the Windows DNS resolver cache, refreshes ARP table,
:: and re-registers DNS entries without disconnecting adapters.
:: Requires: Administrator
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[18] Flush DNS & Network Cache Refresh%RESET%
echo  %DIM%  Clearing DNS resolver and ARP caches...%RESET%
echo.

ipconfig /flushdns
ipconfig /registerdns >nul 2>&1
netsh interface ip delete arpcache >nul 2>&1
nbtstat -R >nul 2>&1

echo.
echo  %GREEN%  [+] DNS resolver and ARP caches flushed.%RESET%
if defined LOG_FILE call "%~dp0_lib\logger.bat" "DNS and ARP caches flushed" "SUCCESS"
exit /b 0
