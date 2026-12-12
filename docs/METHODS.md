# Engineering Methods & Architecture

> Design principles, low-overhead telemetry, and safety boundaries used in BITSHIFT v4.5.

[🇺🇸 English](./METHODS.md) · [🇧🇷 Português (Brasil)](./METHODS_pt-BR.md)

---

## 1. User-Mode (Ring-3) & Anti-Cheat Safe

BITSHIFT executes strictly in Windows user space (Ring-3):

- **Zero kernel drivers:** no `WinRing0.sys` or unsigned low-level drivers are installed or loaded.
- **Zero-disk-spike Standby RAM cleanup:** in Release builds, RAM optimization in **PC Boost** and the system tray calls `NtSetSystemInformation(SystemMemoryListInformation)` (`ntdll.dll`) strictly with `MemoryPurgeStandbyList` and `MemoryPurgeLowPriorityStandbyList` (`SeProfileSingleProcessPrivilege`), plus `GC.Collect()` and `EmptyWorkingSet` only on BITSHIFT's own process. It intentionally avoids `MemoryFlushModifiedList`, `SetSystemFileCacheSize`, and third-party `EmptyWorkingSet` calls so active apps, games, and anti-cheats are untouched and disk I/O does not spike. Disabled in Mock/Debug builds.
- **Explicit UAC elevation:** the app launches with `asInvoker` by default; elevation is requested only when the user clicks **Standard mode** in the top bar or runs privileged scripts in **System Tweaks**.

---

## 2. Lightweight UI & Zero-Animation Policy

- **No continuous animations or blur:** `WindowBackdropType.None` avoids DWM Mica/Acrylic composition cost, and controls use flat triggers without `Storyboard` animations or `SparklineChart` redraw loops.
- **Theme token system:** light (`Themes/Theme.Light.xaml`) and dark (`Themes/Theme.Dark.xaml`) palettes switch dynamically at runtime via `DynamicResource`, paired with WCAG AA text contrast and live Windows accent sync (`dwmapi.dll` `DwmGetColorizationColor`, Registry `DWM\AccentColor` / `AccentPalette`, and `SystemEvents.UserPreferenceChanged`).

---

## 3. Low-Overhead Telemetry & Smart Polling

`WmiTelemetryService` and `SystemSpecService` minimize CPU and memory footprint:

- **One-shot hardware scan:** static hardware specifications are queried once via WMI/Win32 APIs and cached in memory.
- **O(1) live counters:** CPU uses native `PerformanceCounter` with `Kernel32.GetSystemTimes` fallback; RAM uses `GlobalMemoryStatusEx`; GPU/Disk use native WDDM / `PhysicalDisk` performance counters.
- **Visibility-aware polling:** on **Overview**, a `PeriodicTimer` respects the user-configured interval (`1s`, `2s`, or `5s` in Settings) and stops automatically whenever the window is minimized, hidden to tray, or switched to another tab.

---

## 4. Native Win32 System Tray (`Shell_NotifyIconW`)

`TrayIconService` implements taskbar tray integration purely through Win32 P/Invoke (`Shell_NotifyIconW` with `NOTIFYICON_VERSION_4` and an `HwndSource` message-only sink window):

- Zero dependency on `System.Windows.Forms` or `System.Drawing`.
- Handles `TaskbarCreated` Explorer restarts, monitor DPI scaling, dark/light context menu styling, and deterministic `NIM_DELETE` handle cleanup on exit or unhandled termination.

---

## 5. Reversibility, Transparency & Diagnostics

- **Restore Points & Rollback:** `01_restore_point.bat` creates a native Windows Restore Point before applying tweaks, and `10_undo_all.bat` removes policy keys and restores Windows defaults cleanly.
- **User-controlled exports:** **Overview → Export** saves `.json` or `.txt` reports strictly to paths chosen by the user via `SaveFileDialog`.
- **Crash diagnostics:** unhandled exceptions are logged locally to `%LocalAppData%\Bitshift\crash.log` without transmitting telemetry externally.
- **Mock-first testing:** `App.xaml.cs` swaps real hardware/batch services for mock implementations in Debug builds (`BITSHIFT_MOCK_SCENARIO=normal|slow|empty|error|uac-denied`).
