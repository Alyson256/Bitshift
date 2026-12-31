<p align="left">
  <a href="../README.md"><img src="https://img.shields.io/badge/%E2%86%90_Back_to-README-0B111E?style=flat-square&logoColor=38BDF8" alt="Back to README" /></a>
  <a href="./RISKS.md"><img src="https://img.shields.io/badge/Lang-English-0078D4?style=flat-square" alt="English" /></a>
  <a href="./RISKS_pt-BR.md"><img src="https://img.shields.io/badge/Idioma-Portugu%C3%AAs_(BR)-111A2E?style=flat-square" alt="Português (BR)" /></a>
</p>

# Risks & Operations Details

> [!NOTE]
> Transparent breakdown of what each **PC Boost** action and **System Tweaks** script (`01`–`19`) modifies on Windows, which system areas it touches, and its associated risk level.

| Risk Level | Meaning |
| :--- | :--- |
| 🟢 **None** | Read-only diagnostics, official repair/flush commands, or rollback actions. |
| 🟢 **Low** | Reversible settings, temporary cleanup, or demand-start service changes with minimal side effects. |
| 🟡 **Medium** | Multi-feature changes, network stack tuning, or operations sensitive to 24/7 security monitors. |

---

## Antivirus, 24/7 Registry Monitors & Competing Optimizers

**Risk: 🟡 Medium (Operational / Partial State)**

> [!WARNING]
> Because BitShift is currently an unsigned open-source build (still building the public adoption required for free code signing via SignPath Foundation — see [`SECURITY.md`](../SECURITY.md#code-signing--windows-smartscreen-notice)), Windows may display a **SmartScreen** warning on first launch. In addition, because **System Tweaks** invokes native Windows tools (`cmd.exe`, `reg.exe`, `sc.exe`, `powershell.exe`, `powercfg.exe`) from `System32` to modify `HKLM`/`HKCU` keys and services, **24/7 behavioral monitors and HIPS engines** (such as **Kaspersky System Watcher**, Bitdefender Advanced Threat Defense, or other endpoint/registry-guard tools) may intercept or revert changes mid-run.

* **Blocked or quarantined actions:** behavioral shields may block specific registry writes or script steps mid-execution, leaving a tweak **partially applied**.
* **24/7 silent overwrites:** companion optimizers, OEM suites, or policy-enforcing security agents may reset power plans, network parameters, or telemetry keys on schedule or reboot.
* **Rollback interference:** `10_undo_all.bat` also deletes `HKLM` Group Policy keys and resets services; if an antivirus blocks it, settings remain unchanged until allowed.

> [!TIP]
> **Safe practices before applying changes:**
> 1. Never run multiple Windows optimizers or registry-tweaking utilities simultaneously.
> 2. Verify the release ZIP against `SHA256SUMS.txt` before approving prompts in your antivirus.
> 3. Run `01_restore_point.bat` first and inspect the live console output in **System Tweaks** for `Access denied` or non-zero exit codes.

---

## PC Boost Actions

### System RAM & Standby Cache Cleanup
**Risk: 🟢 Low**

In **Release** builds, requests `SeProfileSingleProcessPrivilege` and `SeIncreaseQuotaPrivilege` to purge Windows Standby and Modified page lists via `NtSetSystemInformation` (`ntdll.dll`), trims the system file cache via `SetSystemFileCacheSize`, runs `GC.Collect()`, and calls `EmptyWorkingSet` (`psapi.dll`) on accessible user processes (protected, system, and anti-cheat processes are skipped safely on access denial).

* Without Administrator privileges, only accessible user working sets are trimmed.
* Disabled in **Mock / Debug** builds.
* Causes brief page-in disk reads as active apps reload needed pages.

### Dated Files & Safe System Cleanup
**Risk: 🟢 Low**

Scans and cleans user-selected opt-in categories: temporary caches (`%TEMP%`, `C:\Windows\Temp`), Windows graphics/Explorer icon & thumbnail caches, Windows Update download cache, old `.log` / crash dump files, and — exclusively when opted in — incomplete temporary download artifacts in `Downloads` (`.crdownload`, `.opdownload`, `.part`, `.tmp`, `.temp` older than the selected threshold of `7`, `15`, `30`, or `90` days, sent safely to the **Recycle Bin** rather than permanently deleted). Personal documents are never targeted, NTFS junctions/symlinks are skipped, and locked files currently in use by Windows are ignored safely.

### System Power Modes (`Eco` / `Balanced` / `High Performance`)
**Risk: 🟢 Low**

Switches the active Windows power scheme via `powercfg`. Higher performance plans may increase power draw and fan noise on laptops running on battery; switching back to **Balanced** or **Eco** takes effect immediately.

---

## System Tweaks Scripts (`src/Bitshift/Scripts/`)

> [!IMPORTANT]
> Always start with **`01_restore_point.bat`** before combining multiple tweaks. Most registry, service, power, and visual adjustments can be reverted anytime via **`10_undo_all.bat`**.

### 01 — Create System Restore Point (`01_restore_point.bat`)
**Risk: 🟢 None**

Creates a native Windows System Restore checkpoint (`WMI` / `Checkpoint-Computer`) before applying registry or service modifications. Requires Administrator privileges and System Protection enabled on the system drive.

### 02 — Services → Manual (`02_services_manual.bat`)
**Risk: 🟢 Low**

Sets `start=demand` (Manual), **not** `start=disabled`. Services still launch on demand whenever Windows or an application explicitly requests them.

| Service | Default | Changed to | Impact if stopped |
| :--- | :--- | :--- | :--- |
| `SysMain` | Automatic | Manual | No background disk pre-caching (negligible on NVMe/SATA SSDs). |
| `WSearch` | Automatic | Manual | Background search indexing paused; file search still works. |
| `DiagTrack` | Automatic | Manual | Stops background telemetry uploads. |
| `XblAuthManager` | Automatic | Manual | Xbox Live sign-in may prompt or take a moment on first launch. |
| `RemoteRegistry` | Automatic | Manual | Disables remote registry editing. |

### 03 — Disable Windows Recall (`03_disable_recall.bat`)
**Risk: 🟢 Low**

Writes `DisableAIDataAnalysis = 1` to Group Policy keys:
* `HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsAI`
* `HKCU\Software\Policies\Microsoft\Windows\WindowsAI`

These policy keys can be deleted cleanly via `10_undo_all.bat`. Affects Windows 11 24H2+ builds (`>= 26100`).

### 04 — Disable Telemetry (`04_disable_telemetry.bat`)
**Risk: 🟢 Low**

* Sets `AllowTelemetry = 0` in Windows `DataCollection` policy paths.
* On Windows 11 **Home**, Microsoft enforces a minimum of level `1` (Basic) even when set to `0`.
* Does **not** edit `C:\Windows\System32\drivers\etc\hosts`, avoiding accidental blocks on Windows Update or Microsoft Store CDNs.

### 05 — High Performance Power Plan (`05_power_plan.bat`)
**Risk: 🟢 Low**

* Activates the canonical High Performance scheme without creating orphaned duplicate power plans, and reduces AC USB/disk sleep latency (increases idle power draw on battery-powered laptops).
* **Hibernation is preserved by default** in automated/UI runs (`AUTO_CONFIRM`) to protect laptops on battery; it is disabled (`hiberfil.sys` removed) only if explicitly confirmed, and can be re-enabled anytime via `10_undo_all.bat` or `powercfg /h on`.
* Disabling Fast Startup produces slightly slower cold shutdowns in exchange for cleaner kernel/driver initialization on boot.

### 06 — Visual Tweaks (`06_visual_tweaks.bat`)
**Risk: 🟢 Low**

All modifications target `HKCU` (current user only). ClearType font smoothing is preserved. Windows Explorer may restart briefly so taskbar and menu delay changes apply immediately.

### 07 — Network Tweaks (`07_network_tweaks.bat`)
**Risk: 🟡 Medium**

* **Nagle's Algorithm disabled (`TcpNoDelay` / `TcpAckFrequency`):** lowers latency in games, voice calls, and SSH, with slightly higher small-packet overhead.
* **ECN disabled:** avoids packet drops on older consumer routers that mishandle ECN flags.
* **`NetworkThrottlingIndex = 0xFFFFFFFF`:** removes Windows multimedia background network throttling.

### 08 — Privacy Tweaks (`08_privacy_tweaks.bat`)
**Risk: 🟢 None**

Targets `HKCU` and Group Policy keys for Advertising ID, Start suggestions, and typing telemetry. Camera and microphone permissions remain unchanged under **Windows Settings → Privacy**.

### 09 — Startup Cleanup (`09_startup_cleanup.bat`)
**Risk: 🟢 Low**

Removes artificial startup delay keys (`Serialize\StartupDelayInMSec`) and audits startup entries cleanly without deleting user applications.

### 10 — Undo All (`10_undo_all.bat`)
**Risk: 🟢 None**

Reverts tweaks by deleting added Group Policy keys, restoring Windows 11 default service startup types (`auto` / `demand`), restoring Balanced power defaults, and returning visual effects to *"Let Windows decide"*.

### 11 — Remove Bloatware (`11_remove_bloatware.bat`)
**Risk: 🟢 Low**

Removes only pure promotional/Bing UWP bloatware via PowerShell while explicitly preserving productivity, work, media, and gaming apps (Teams Work/School, Outlook, OneDrive, Xbox/Game Pass, Clipchamp, Spotify, Media Player, To Do, Power Automate). Removed Store apps can be reinstalled anytime via the Microsoft Store.

### 12 — Deep Cache & Temp Cleanup (`12_system_cleanup.bat`)
**Risk: 🟢 None**

Clears official Windows temporary folders (`%TEMP%`, `C:\Windows\Temp`), flushes the DNS resolver cache, clears old Windows Update download caches, and empties temporary dumps safely.

### 13 — Complete Windows 11 Debloat (`13_win11_debloat.bat`)
**Risk: 🟡 Medium**

Combines pure promotional UWP bloatware removal with reversible policy keys disabling Copilot, Recall, taskbar Widgets, and sponsored Start/Search suggestions — while preserving Teams (Work/School), Outlook, OneDrive, Xbox/Game Pass, Clipchamp, and user media apps.

> [!CAUTION]
> Because multiple consumer features are disabled together, create a System Restore Point (`01_restore_point.bat`) beforehand. Individual Store apps remain reinstallable from the Microsoft Store.

### 14 — System File Checker (`14_repair_sfc.bat`)
**Risk: 🟢 None (Read/Repair)**

Runs native `sfc /scannow` to verify and repair protected Windows system binaries. Safe diagnostic/repair pass; may take several minutes.

### 15 — DISM System Image Repair (`15_repair_dism.bat`)
**Risk: 🟢 Low**

Runs `DISM /Online /Cleanup-Image /CheckHealth` and `/RestoreHealth` to repair the Windows Component Store using Windows Update or local component sources cleanly.

### 16 — Online Disk Integrity Scan (`16_repair_chkdsk.bat`)
**Risk: 🟢 None (Online Read/Scan)**

Runs `chkdsk %SystemDrive% /scan` cleanly without locking the drive or forcing a reboot prompt. If corruption is found, reports an exit code indicating an offline `/f` scan on reboot is advised.

### 17 — Repair Windows Update Components (`17_repair_wu_reset.bat`)
**Risk: 🟢 Low**

Temporarily stops `wuauserv`, `bits`, and `cryptsvc`, clears `SoftwareDistribution\Download` and `catroot2` caches, and restarts the services cleanly. Does not delete installed updates.

### 18 — Flush DNS & Network Cache (`18_network_flush_dns.bat`)
**Risk: 🟢 None**

Executes `ipconfig /flushdns`, `ipconfig /registerdns`, `netsh interface ip delete arpcache`, and `nbtstat -R` without dropping active network connections.

### 19 — Disable Ethernet Power Saving & EEE (`19_network_disable_eee.bat`)
**Risk: 🟢 Low**

Disables Energy-Efficient Ethernet (`*EEE` / `EEELinkAdvertisement`), Green Ethernet, `PowerSavingMode`, and device power-off (`PnPCapabilities = 24`) on physical Ethernet adapters via PowerShell to prevent micro-disconnects or sleep latency spikes. Slightly increases idle NIC power draw; reversible via `10_undo_all.bat`.
