<p align="left">
  <a href="../README.md"><img src="https://img.shields.io/badge/%E2%86%90_Back_to-README-0B111E?style=flat-square&logoColor=38BDF8" alt="Back to README" /></a>
  <a href="./METHODS.md"><img src="https://img.shields.io/badge/Lang-English-0078D4?style=flat-square" alt="English" /></a>
  <a href="./METHODS_pt-BR.md"><img src="https://img.shields.io/badge/Idioma-Portugu%C3%AAs_(BR)-111A2E?style=flat-square" alt="Português (BR)" /></a>
</p>

# Engineering Methods & Architecture

> [!NOTE]
> Design principles, low-overhead telemetry, and security boundaries adopted in **BitShift v4.5**.

---

## 1. User-Mode Operation (Ring-3) & Anti-Cheat Safe

> [!IMPORTANT]
> BitShift operates strictly in user space (**Ring-3**). No unsigned kernel drivers (`WinRing0.sys`, etc.) are ever loaded, extracted, or installed on Windows.

* **Safe User-Mode RAM cache cleanup:** in **Release** builds, RAM cleanup in **PC Boost** and the system tray relies exclusively on official Windows APIs:
  * `NtSetSystemInformation(SystemMemoryListInformation)` (`ntdll.dll`) to purge Modified and Standby page lists when elevated (`SeProfileSingleProcessPrivilege`);
  * `SetSystemFileCacheSize` (`kernel32.dll`, `SeIncreaseQuotaPrivilege`) to trim the system file cache;
  * `GC.Collect()` and `EmptyWorkingSet` (`psapi.dll`) on accessible user processes, safely skipping protected, system, and anti-cheat processes.
  * Disabled in **Mock / Debug** builds.
* **Explicit UAC elevation:** the application manifest defaults to `asInvoker`; Administrator privileges are requested only when the user clicks the **Standard mode** chip or runs elevated scripts under **System Tweaks**.

---

## 2. Lightweight UI & Zero Animations

* **No continuous animations or backdrop blur:** `WindowBackdropType.None` avoids DWM composition overhead (Mica/Acrylic), and controls use instant state transitions with no `Storyboard` loops or continuous charts.
* **Dynamic theme tokens:** light (`Themes/Theme.Light.xaml`) and dark (`Themes/Theme.Dark.xaml`) palettes switch live via `DynamicResource`, maintaining readable text contrast and syncing with the Windows accent color (`DwmGetColorizationColor`, `DWM\AccentColor` / `AccentPalette`, and `SystemEvents.UserPreferenceChanged`).

---

## 3. O(1) Telemetry & Visibility-Aware Polling

`WmiTelemetryService` and `SystemSpecService` are built to keep CPU and memory usage minimal:

| Component / Metric | Strategy / API | Behavior |
| :--- | :--- | :--- |
| **Hardware Specs (`SystemSpecService`)** | WMI / Win32 | Single static scan on tab open, cached in memory. |
| **CPU** | Native `PerformanceCounter` (fallback: `Kernel32.GetSystemTimes`) | Direct O(1) sampling without heavy process enumeration. |
| **RAM** | `GlobalMemoryStatusEx` | Direct query to the native Windows memory status structure. |
| **GPU & Storage** | WDDM / `PhysicalDisk` counters | Usage and disk metrics collected through native counters. |
| **Scheduler (`PeriodicTimer`)** | Configurable interval (`1s`, `2s`, or `5s`) | Automatically pauses when minimized, sent to tray, or on another tab. |

---

## 4. Native Win32 System Tray (`Shell_NotifyIconW`)

`TrayIconService` implements the system tray icon through pure P/Invoke (`Shell_NotifyIconW` with `NOTIFYICON_VERSION_4` and a hidden message window via `HwndSource`):

* **Zero legacy dependencies:** no `System.Windows.Forms` or `System.Drawing` assemblies are loaded.
* **Session resilience:** handles taskbar recreation (`TaskbarCreated`), per-monitor DPI scaling, light/dark context menu styling, and deterministic cleanup (`NIM_DELETE`) on exit.

---

## 5. Reversibility, Transparency & Diagnostics

* **Restore Points & Rollback:** `01_restore_point.bat` creates a native Windows Restore Point prior to modifications, and `10_undo_all.bat` removes policy keys to restore Windows defaults.
* **User-controlled export:** **Overview → Export** writes `.json` or `.txt` files only to the location chosen via `SaveFileDialog`.
* **Local crash logging:** unhandled exceptions are logged locally to `%LocalAppData%\Bitshift\crash.log`, with zero external telemetry or data transmission.

> [!TIP]
> **Safe Mock-First development:** in **Debug** mode, `App.xaml.cs` enables mock services by default. Set `BITSHIFT_MOCK_SCENARIO=normal|slow|empty|error|uac-denied` (or run `mock.bat`) to exercise every UI state without modifying Windows.
