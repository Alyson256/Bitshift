@echo off
setlocal EnableExtensions EnableDelayedExpansion

:: ============================================================
:: 10_undo_all.bat — Revert All BITSHIFT Changes
::
:: Restores Windows defaults for all registry policies, services,
:: scheduled tasks, power settings, visual settings, and network
:: settings modified by scripts 02 through 08, 13, and 19.
:: Does NOT delete restore points or force-kill explorer.exe.
::
:: Requires: Windows 10/11, Administrator privileges
:: ============================================================

if defined NON_INTERACTIVE (
    call "%~dp0_lib\require_admin.bat" || exit /b 1
) else (
    fltmc >nul 2>&1
    if !errorLevel! neq 0 (
        set "BS_SELF=%~f0"
        powershell -NoProfile -Command "Start-Process -FilePath $env:BS_SELF -Verb RunAs"
        exit /b 0
    )
)

call "%~dp0_lib\colors.bat"

echo.
echo  %MAGENTA%%BOLD%  ====================================================%RESET%
echo  %MAGENTA%%BOLD%                   BITSHIFT - UNDO ALL                %RESET%
echo  %MAGENTA%%BOLD%  ====================================================%RESET%
echo.
echo  %YELLOW%  [!] This will revert BitShift optimizations to Windows defaults.%RESET%
echo.

set "CONFIRM="
if not "%~1"=="" (
    set "CONFIRM=%~1"
) else if defined AUTO_CONFIRM (
    set "CONFIRM=Y"
) else (
    set /p "CONFIRM=  >> Continue? (Y/N): "
)
if /i "%CONFIRM%"=="/Y" set "CONFIRM=Y"
if /i "%CONFIRM%"=="-Y" set "CONFIRM=Y"

if /i not "%CONFIRM%"=="Y" (
    echo  %RED%  Aborted.%RESET%
    if not defined NON_INTERACTIVE pause
    exit /b 2
)
echo.

:: ============================================================
echo  %CYAN%  [02] Restore Services to Windows Defaults%RESET%
:: ============================================================
for %%S in (SysMain WSearch DiagTrack DPS MapsBroker TrkWks) do (
    sc query "%%S" >nul 2>&1
    if !errorLevel! == 0 (
        sc config "%%S" start=auto >nul 2>&1
        sc start "%%S" >nul 2>&1
        echo  %GREEN%    [+]%RESET% %%S - Automatic
    )
)

for %%S in (dmwappushservice PcaSvc XblAuthManager XblGameSave XboxNetApiSvc XboxGipSvc RetailDemo WMPNetworkSvc Fax TabletInputService icssvc) do (
    sc query "%%S" >nul 2>&1
    if !errorLevel! == 0 (
        sc config "%%S" start=demand >nul 2>&1
        echo  %GREEN%    [+]%RESET% %%S - Manual
    )
)

:: Windows 11 security default for RemoteRegistry is Disabled
sc query "RemoteRegistry" >nul 2>&1
if !errorLevel! == 0 (
    sc stop "RemoteRegistry" >nul 2>&1
    sc config "RemoteRegistry" start=disabled >nul 2>&1
    echo  %GREEN%    [+]%RESET% RemoteRegistry - Disabled ^(Windows default^)
)
echo.

:: ============================================================
echo  %CYAN%  [03] Restore Windows Recall Defaults%RESET%
:: ============================================================
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI" /v "DisableAIDataAnalysis" /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI" /v "AllowRecallEnablement" /f >nul 2>&1
reg delete "HKCU\Software\Policies\Microsoft\Windows\WindowsAI" /v "DisableAIDataAnalysis" /f >nul 2>&1
sc query "CoreAIPlatform" >nul 2>&1
if !errorLevel! == 0 sc config "CoreAIPlatform" start=auto >nul 2>&1
powershell -NoProfile -NonInteractive -Command ^
    "Get-ScheduledTask -TaskName '*Recall*' -ErrorAction SilentlyContinue | Enable-ScheduledTask -ErrorAction SilentlyContinue" >nul 2>&1
echo  %GREEN%    [+]%RESET% Recall policy keys and scheduled tasks restored
echo.

:: ============================================================
echo  %CYAN%  [04] Restore Telemetry Defaults%RESET%
:: ============================================================
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection" /v "AllowTelemetry" /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\DataCollection" /v "AllowTelemetry" /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection" /v "DoNotShowFeedbackNotifications" /f >nul 2>&1
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Privacy" /v "TailoredExperiencesWithDiagnosticDataEnabled" /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Diagnostics\DiagTrack" /v "ShowedToastAtLevel" /f >nul 2>&1
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Diagnostics\DiagTrack" /v "ShowDiagTrackTelemetry" /f >nul 2>&1
reg add "HKLM\SOFTWARE\Microsoft\Windows\Windows Error Reporting" /v "Disabled" /t REG_DWORD /d 0 /f >nul 2>&1
powershell -NoProfile -NonInteractive -Command ^
    "$tasks = @('Microsoft\Windows\Application Experience\Microsoft Compatibility Appraiser', 'Microsoft\Windows\Application Experience\ProgramDataUpdater', 'Microsoft\Windows\Autochk\Proxy', 'Microsoft\Windows\Customer Experience Improvement Program\Consolidator', 'Microsoft\Windows\Customer Experience Improvement Program\UsbCeip', 'Microsoft\Windows\DiskDiagnostic\Microsoft-Windows-DiskDiagnosticDataCollector'); " ^
    "foreach ($t in $tasks) { try { $path = '\' + (Split-Path $t -Parent) + '\'; $name = Split-Path $t -Leaf; Enable-ScheduledTask -TaskPath $path -TaskName $name -ErrorAction SilentlyContinue | Out-Null } catch {} }" >nul 2>&1
echo  %GREEN%    [+]%RESET% Telemetry policies and scheduled tasks restored
echo.

:: ============================================================
echo  %CYAN%  [05] Restore Balanced Power Plan & Defaults%RESET%
:: ============================================================
powercfg /setactive 381b4222-f694-41f0-9685-ff5bb260df2e >nul 2>&1
powercfg /setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 1 >nul 2>&1
powercfg /setacvalueindex SCHEME_CURRENT 0012ee47-9041-4b5d-9b77-535fba8b1442 6738e2c4-e8a5-4a42-b16a-e040e769756e 1200 >nul 2>&1
powercfg /setactive SCHEME_CURRENT >nul 2>&1
reg add "HKLM\SYSTEM\CurrentControlSet\Control\Session Manager\Power" ^
    /v "HiberbootEnabled" /t REG_DWORD /d 1 /f >nul 2>&1
echo  %GREEN%    [+]%RESET% Balanced power plan, USB/Disk defaults, and Fast Startup restored
echo.

:: ============================================================
echo  %CYAN%  [06] Restore Visual Effects Defaults%RESET%
:: ============================================================
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\VisualEffects" /v "VisualFXSetting" /t REG_DWORD /d 0 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize" /v "EnableTransparency" /t REG_DWORD /d 1 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" /v "ListviewAlphaSelect" /t REG_DWORD /d 1 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" /v "ListviewShadow" /t REG_DWORD /d 1 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" /v "TaskbarAnimations" /t REG_DWORD /d 1 /f >nul 2>&1
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" /v "ExtendedUIHoverTime" /f >nul 2>&1
reg add "HKCU\Control Panel\Desktop" /v "MenuShowDelay" /t REG_SZ /d "400" /f >nul 2>&1
reg add "HKCU\Control Panel\Desktop" /v "CursorBlinkRate" /t REG_SZ /d "530" /f >nul 2>&1
reg add "HKCU\Control Panel\Desktop\WindowMetrics" /v "MinAnimate" /t REG_SZ /d "1" /f >nul 2>&1
powershell -NoProfile -NonInteractive -Command ^
    "$p = 'HKCU:\Control Panel\Desktop'; $n = 'UserPreferencesMask'; $m = (Get-ItemProperty $p -Name $n -ErrorAction SilentlyContinue).$n; if ($m -and $m.Length -gt 0) { $m[0] = [byte]($m[0] -bor 0x9E); Set-ItemProperty $p -Name $n -Value $m -Type Binary }; " ^
    "Add-Type -TypeDefinition 'using System; using System.Runtime.InteropServices; public static class WinNotifyUndo { [DllImport(\"user32.dll\", SetLastError=true, CharSet=CharSet.Auto)] public static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint Msg, UIntPtr wParam, string lParam, uint fuFlags, uint uTimeout, out UIntPtr lpdwResult); }'; $res = [UIntPtr]::Zero; [WinNotifyUndo]::SendMessageTimeout([IntPtr]0xFFFF, 0x001A, [UIntPtr]::Zero, 'ImmersiveColorSet', 2, 1000, [ref]$res) | Out-Null" >nul 2>&1
echo  %GREEN%    [+]%RESET% Visual effects restored to Windows defaults
echo.

:: ============================================================
echo  %CYAN%  [07 & 19] Restore Network & Ethernet Defaults%RESET%
:: ============================================================
netsh int tcp set global autotuninglevel=normal >nul 2>&1
netsh int tcp set global ecncapability=enabled >nul 2>&1
reg add "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile" /v "NetworkThrottlingIndex" /t REG_DWORD /d 10 /f >nul 2>&1
reg add "HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile" /v "SystemResponsiveness" /t REG_DWORD /d 20 /f >nul 2>&1
reg delete "HKLM\SYSTEM\CurrentControlSet\Services\Dnscache\Parameters" /v "CacheHashTableBucketSize" /f >nul 2>&1
reg delete "HKLM\SYSTEM\CurrentControlSet\Services\Dnscache\Parameters" /v "CacheHashTableSize" /f >nul 2>&1
reg delete "HKLM\SYSTEM\CurrentControlSet\Services\Dnscache\Parameters" /v "MaxCacheEntryTtlLimit" /f >nul 2>&1
reg delete "HKLM\SYSTEM\CurrentControlSet\Services\Dnscache\Parameters" /v "MaxSOACacheEntryTtlLimit" /f >nul 2>&1
powershell -NoProfile -NonInteractive -Command ^
    "$ifaces = Get-ChildItem 'HKLM:\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces' -ErrorAction SilentlyContinue; " ^
    "foreach ($i in $ifaces) { Remove-ItemProperty $i.PSPath -Name 'TcpAckFrequency' -ErrorAction SilentlyContinue; Remove-ItemProperty $i.PSPath -Name 'TCPNoDelay' -ErrorAction SilentlyContinue }; " ^
    "$adapters = Get-NetAdapter -Physical -ErrorAction SilentlyContinue | Where-Object { $_.PhysicalMediaType -match '802\.3|Ethernet' -or $_.MediaType -match '802\.3|Ethernet' }; " ^
    "foreach ($nic in $adapters) { " ^
    "  Enable-NetAdapterPowerManagement -Name $nic.Name -NoRestart -ErrorAction SilentlyContinue; " ^
    "  foreach ($prop in @('*EEE','EEELinkAdvertisement','*GreenEthernet','PowerSavingMode','EnablePME','*WakeOnPattern','*WakeOnMagicPacket')) { " ^
    "    $existing = Get-NetAdapterAdvancedProperty -Name $nic.Name -RegistryKeyword $prop -ErrorAction SilentlyContinue; " ^
    "    if ($existing) { Set-NetAdapterAdvancedProperty -Name $nic.Name -RegistryKeyword $prop -RegistryValue 1 -NoRestart -ErrorAction SilentlyContinue } " ^
    "  } " ^
    "  $regPath = Get-ChildItem 'HKLM:\SYSTEM\CurrentControlSet\Control\Class\{4D36E972-E325-11CE-BFC1-08002BE10318}' -ErrorAction SilentlyContinue | Where-Object { (Get-ItemProperty $_.PSPath -ErrorAction SilentlyContinue).NetCfgInstanceId -eq $nic.InterfaceGuid }; " ^
    "  foreach ($r in $regPath) { Remove-ItemProperty $r.PSPath -Name 'PnPCapabilities' -ErrorAction SilentlyContinue } " ^
    "}" >nul 2>&1
echo  %GREEN%    [+]%RESET% Network stack, DNS cache, and Ethernet power management restored
echo.

:: ============================================================
echo  %CYAN%  [08 & 13] Restore Privacy, Biometrics & Win11 Policies%RESET%
:: ============================================================
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo" /v "Enabled" /t REG_DWORD /d 1 /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Windows\AdvertisingInfo" /v "DisabledByGroupPolicy" /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Input\TIPC" /v "Enabled" /t REG_DWORD /d 1 /f >nul 2>&1
reg add "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\location" /v "Value" /t REG_SZ /d "Allow" /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Windows\LocationAndSensors" /v "DisableLocation" /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Biometrics" /v "Enabled" /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Windows\System" /v "EnableActivityFeed" /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Windows\System" /v "PublishUserActivities" /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Windows\System" /v "UploadUserActivities" /f >nul 2>&1
reg delete "HKCU\Software\Microsoft\Siuf\Rules" /v "NumberOfSIUFInPeriod" /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Windows\Windows Search" /v "AllowCortana" /f >nul 2>&1
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Search" /v "CortanaConsent" /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" /v "SubscribedContent-338387Enabled" /t REG_DWORD /d 1 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" /v "SubscribedContent-338388Enabled" /t REG_DWORD /d 1 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" /v "SubscribedContent-338389Enabled" /t REG_DWORD /d 1 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" /v "SubscribedContent-353698Enabled" /t REG_DWORD /d 1 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" /v "SystemPaneSuggestionsEnabled" /t REG_DWORD /d 1 /f >nul 2>&1
reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager" /v "SilentInstalledAppsEnabled" /t REG_DWORD /d 1 /f >nul 2>&1
:: Undo 13_win11_debloat.bat policies
reg delete "HKCU\Software\Policies\Microsoft\Windows\WindowsCopilot" /v "TurnOffWindowsCopilot" /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsCopilot" /v "TurnOffWindowsCopilot" /f >nul 2>&1
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" /v "ShowCopilotButton" /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Dsh" /v "AllowNewsAndInterests" /f >nul 2>&1
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" /v "TaskbarDa" /f >nul 2>&1
reg delete "HKCU\Software\Policies\Microsoft\Windows\Explorer" /v "DisableSearchBoxSuggestions" /f >nul 2>&1
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Search" /v "BingSearchEnabled" /f >nul 2>&1
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Search" /v "ConnectedSearchUseWeb" /f >nul 2>&1
reg delete "HKLM\SOFTWARE\Policies\Microsoft\Windows\CloudContent" /v "DisableWindowsConsumerFeatures" /f >nul 2>&1
reg delete "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" /v "TaskbarMn" /f >nul 2>&1
echo  %GREEN%    [+]%RESET% Privacy, Windows Hello Biometrics, Copilot, Widgets, and Search defaults restored
echo.

echo  %MAGENTA%  ====================================================%RESET%
echo  %GREEN%  [+] All reversible BitShift changes reverted to defaults.%RESET%
echo  %YELLOW%      A system restart is recommended to complete restoration.%RESET%
echo  %MAGENTA%  ====================================================%RESET%
echo.
if not defined NON_INTERACTIVE pause
exit /b 0
