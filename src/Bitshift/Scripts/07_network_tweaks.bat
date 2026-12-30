@echo off
setlocal EnableExtensions

:: ============================================================
:: 07_network_tweaks.bat — Network Performance Optimization
::
:: - Disables Nagle's algorithm on active static & DHCP adapters
:: - Sets TCP auto-tuning to normal and enables RSS
:: - Disables network throttling index
:: - Tunes DNS client cache parameters
::
:: Requires: Windows 10/11, Administrator
:: Undo: 10_undo_all.bat restores all network defaults
:: ============================================================

call "%~dp0_lib\colors.bat"
call "%~dp0_lib\require_admin.bat" || exit /b 1

echo.
echo  %CYAN%[07] Network Tweaks%RESET%
echo  %DIM%  Optimizing TCP/IP stack and DNS settings...%RESET%
echo.

set "ERR=0"

netsh int tcp set global autotuninglevel=normal >nul 2>&1
echo  %GREEN%  [+]%RESET% TCP auto-tuning = normal

netsh int tcp set global ecncapability=disabled >nul 2>&1
echo  %GREEN%  [+]%RESET% ECN capability = disabled

netsh int tcp set global rss=enabled >nul 2>&1
echo  %GREEN%  [+]%RESET% Receive-Side Scaling = enabled

netsh int tcp set global chimney=disabled >nul 2>&1

reg add "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile" ^
    /v "NetworkThrottlingIndex" /t REG_DWORD /d 4294967295 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% Network throttling index = disabled

reg add "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile" ^
    /v "SystemResponsiveness" /t REG_DWORD /d 0 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% System responsiveness = 0

echo.
echo  %DIM%  Disabling Nagle algorithm on active static and DHCP adapters...%RESET%
powershell -NoProfile -NonInteractive -Command ^
    "$ifaces = Get-ChildItem 'HKLM:\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces' -ErrorAction SilentlyContinue; " ^
    "$count = 0; " ^
    "foreach ($iface in $ifaces) { " ^
    "  $p = Get-ItemProperty $iface.PSPath -ErrorAction SilentlyContinue; " ^
    "  $staticIps = @($p.IPAddress | Where-Object { $_ -and $_ -ne '0.0.0.0' }); " ^
    "  $dhcpIp = $p.DhcpIPAddress; " ^
    "  if ($staticIps.Count -gt 0 -or ($dhcpIp -and $dhcpIp -ne '0.0.0.0')) { " ^
    "    Set-ItemProperty $iface.PSPath -Name 'TcpAckFrequency' -Value 1 -Type DWord -Force -ErrorAction SilentlyContinue; " ^
    "    Set-ItemProperty $iface.PSPath -Name 'TCPNoDelay' -Value 1 -Type DWord -Force -ErrorAction SilentlyContinue; " ^
    "    Write-Host ('  [+] Nagle disabled on: ' + $iface.PSChildName); " ^
    "    $count++; " ^
    "  } " ^
    "} " ^
    "if ($count -eq 0) { Write-Host '  [-] No active IPv4 adapters found.' }"

reg add "HKLM\SYSTEM\CurrentControlSet\Services\Dnscache\Parameters" ^
    /v "CacheHashTableBucketSize" /t REG_DWORD /d 1 /f >nul 2>&1 || set "ERR=1"
reg add "HKLM\SYSTEM\CurrentControlSet\Services\Dnscache\Parameters" ^
    /v "CacheHashTableSize" /t REG_DWORD /d 384 /f >nul 2>&1 || set "ERR=1"
reg add "HKLM\SYSTEM\CurrentControlSet\Services\Dnscache\Parameters" ^
    /v "MaxCacheEntryTtlLimit" /t REG_DWORD /d 64000 /f >nul 2>&1 || set "ERR=1"
reg add "HKLM\SYSTEM\CurrentControlSet\Services\Dnscache\Parameters" ^
    /v "MaxSOACacheEntryTtlLimit" /t REG_DWORD /d 301 /f >nul 2>&1 || set "ERR=1"
echo  %GREEN%  [+]%RESET% DNS cache parameters optimized

reg add "HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management" ^
    /v "LargeSystemCache" /t REG_DWORD /d 0 /f >nul 2>&1

echo.
if not "%ERR%"=="0" (
    echo  %RED%  [ERROR] Failed to write one or more network registry settings.%RESET%
    if defined LOG_FILE call "%~dp0_lib\logger.bat" "Network tweaks failed" "ERROR"
    echo.
    exit /b 1
)

echo  %GREEN%  [+] Network stack optimized.%RESET%
echo.

if defined LOG_FILE call "%~dp0_lib\logger.bat" "Network tweaks applied" "SUCCESS"
exit /b 0
