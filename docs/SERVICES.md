<p align="left">
  <a href="../README.md"><img src="https://img.shields.io/badge/%E2%86%90_Back_to-README-0B111E?style=flat-square&logoColor=38BDF8" alt="Back to README" /></a>
  <a href="./SERVICES.md"><img src="https://img.shields.io/badge/Lang-English-0078D4?style=flat-square" alt="English" /></a>
  <a href="./SERVICES_pt-BR.md"><img src="https://img.shields.io/badge/Idioma-Portugu%C3%AAs_(BR)-111A2E?style=flat-square" alt="Português (BR)" /></a>
</p>

# Services & Contracts Architecture — BitShift

> [!NOTE]
> The entire UI layer (WPF-UI / ViewModels) consumes **service contracts (interfaces)** registered via Dependency Injection (DI). No `View` performs direct system, WMI, or P/Invoke calls.

---

## 1. Core Services Catalog

| Service / Layer | Responsibility | APIs / Mechanism | Privilege |
| :--- | :--- | :--- | :--- |
| **Hardware Telemetry** | Collects CPU, GPU, RAM, and Storage metrics with visibility-aware polling that pauses when minimized or on another tab | Win32 / WMI / Performance Counters | Standard (User) |
| **PC Boost & Memory** | Modular facade (`OptimizationService` → `Services/Optimization/*`: `PowerPlanService`, `DiskCleaner`, `RamOptimizer`, `SafeFileEnumerator`) for power profiles, opt-in safe cleanup, and Standby List RAM purge | `powercfg`, Win32 File I/O (anti-symlink), `ntdll.dll` (`NtSetSystemInformation`) | On-demand (UAC) |
| **Tweaks Catalog** | Isolated execution, anti-TOCTOU SHA-256 verification of all 24 bundled `.bat` files (18 selectable tweaks, `00_run_all.bat`, `10_undo_all.bat`, and 4 `_lib/` helpers), and Restore Point support | Isolated `System32` process runner / WMI `SystemRestore` | Elevated (UAC) |
| **Native System Tray** | Tray icon, context menu, and minimize-to-tray with minimal RAM footprint and zero WinForms dependencies | `[LibraryImport]` P/Invoke (`Shell_NotifyIconW`) | Standard (User) |
| **Update & Optional Feedback** | Asynchronous GitHub Releases version check (`UpdateCheckService`) and strictly opt-in anonymous feedback (`FeedbackService`, zero PII) | `HttpClient` (GitHub Releases API / Supabase RPC) | Standard (User) |
| **Localization & Theme** | Live PT-BR / EN switching and dark/light Fluent theme synced to the Windows accent color | ResourceDictionaries / WPF-UI | Standard (User) |

---

## 2. Mock-First Strategy (Debug vs. Release)

> [!TIP]
> Run `mock.bat` at the repository root to safely validate every UI state without modifying Windows.

* **`Release` Mode (`release.bat`):** the DI container resolves real implementations (Win32, WMI, `ntdll.dll`, and script execution).
* **`Debug` Mode (`mock.bat`):** the DI container injects mock implementations so edge cases can be tested deterministically:
  * **Normal:** steady hardware readings and successful operations.
  * **Slow:** simulated latency to verify loading states and UI responsiveness.
  * **Empty:** missing sensors or unavailable metrics.
  * **Error:** read/execution failures and graceful exception handling.
  * **UAC-Denied:** user-canceled elevation with safe fallback behavior.

---

## 3. Security Guarantees (Ring-3)

> [!IMPORTANT]
> No service implementation loads `.sys` kernel drivers, hooks kernel syscalls, or leaves persistent background services running after BitShift exits.

1. **On-demand elevation:** read-only actions (live telemetry and `.json`/`.txt` export) run without administrator privileges.
2. **Transparency & reversibility:** system changes go through auditable contracts with rollback and Restore Point options before execution.
3. **Minimal background overhead:** sensor polling suspends automatically whenever the window is minimized to the tray or inactive on another tab.
