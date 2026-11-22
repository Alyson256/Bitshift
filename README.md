<<<<<<< HEAD
<div align="center">

# windows-optimizer( new Bitshift) 

**Post-install Windows 11 optimization scripts — safe, documented, and fully reversible.**

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Windows 11](https://img.shields.io/badge/Windows-11-0078D4?logo=windows)](https://www.microsoft.com/windows/windows-11)
[![Batch + PowerShell](https://img.shields.io/badge/Batch_%2B_PowerShell-hybrid-5391FE?logo=powershell)](scripts/)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](CONTRIBUTING.md)

** Language / Idioma:** &nbsp; [🇺🇸 English](README.md) &nbsp;|&nbsp; [🇧🇷 Português](docs/pt-BR.md)

</div>

---

> ** MAJOR UPDATE IN PROGRESS **  
>  * i will keep studying ways to connect the front end and back end and solve some memory leaks, until all is fixed i will test and send a beta branch to test...
> * **Next Steps:** finish the interface, connect data to the backend and finalizing the documentation to reflect the new API integrations and workflow automation. The legacy scripts remain functional during this transition phase.
> * what can you expect from this major update?
> * - new interface, new features and revamp code
>   - new project stack: xaml + c#
>   - less memory usage
> * * - soon...

---
##  What it does

A collection of `.bat` scripts (with inline PowerShell for system ops) designed to make a clean Windows 11 install feel faster, quieter, and more private — **without touching anything that would break your system**.

Every script is:
-  **Safe** — targets only non-essential services and policy registry keys
-  **Reversible** — `10_undo_all.bat` restores Windows defaults
-  **Transparent** — each change is logged with a timestamp
-  **Documented** — see [docs/RISKS.md](docs/RISKS.md) for a full breakdown

---

## Quick Start

> **Requires:** Windows 11, Administrator privileges.

```batch
git clone https://github.com/YOUR_USER/win-optimizer.git
cd win-optimizer\scripts

:: Right-click > Run as administrator
00_run_all.bat
```

You can also run each script **individually** — they work standalone.

---

## Project Structure

```
win-optimizer/
├── scripts/
│   ├── 00_run_all.bat          ← Master launcher (admin auto-elevation)
│   ├── 01_restore_point.bat    ← Creates restore point FIRST
│   ├── 02_services_manual.bat  ← Non-essential services → Manual
│   ├── 03_disable_recall.bat   ← Disable Windows Recall (AI snapshots)
│   ├── 04_disable_telemetry.bat← Telemetry + DiagTrack off
│   ├── 05_power_plan.bat       ← High Performance plan
│   ├── 06_visual_tweaks.bat    ← Disable animations/transparency
│   ├── 07_network_tweaks.bat   ← Nagle off, TCP tuning, DNS cache
│   ├── 08_privacy_tweaks.bat   ← Ads ID, location, activity history
│   ├── 09_startup_cleanup.bat  ← Startup audit (read-only)
│   ├── 10_undo_all.bat         ← Revert EVERYTHING to defaults
│   ├── 11_remove_bloatware.bat ← Remove non-essential UWP apps
│   ├── 12_system_cleanup.bat   ← Clear DNS cache, Temp, and Recycle Bin
│   └── _lib/                   ← Shared: colors, logger, admin-check
├── tools/
│   └── check_status.bat        ← Audit current state (no changes)
└── docs/
    ├── TIPS.md                 ← Clean install tips & best practices
    ├── RISKS.md                ← Risk breakdown per script
    └── pt-BR.md                ← Portuguese documentation
```

---

## Scripts Reference ( more will be add)

| Script | Category | Risk | Reversible |
|--------|----------|------|-----------|
| `01_restore_point` | Safety | None | — |
| `02_services_manual` | Performance | 🟢 Low | ✓ |
| `03_disable_recall` | Privacy | 🟢 Low | ✓ |
| `04_disable_telemetry` | Privacy | 🟢 Low | ✓ |
| `05_power_plan` | Performance | 🟢 Low | ✓ |
| `06_visual_tweaks` | Performance | 🟢 Low | ✓ |
| `07_network_tweaks` | Performance | 🟡 Medium | ✓ |
| `08_privacy_tweaks` | Privacy | 🟢 Low | ✓ |
| `09_startup_cleanup` | Audit | None (read-only) | — |
| `10_undo_all` | Revert | None | — |
| `11_remove_bloatware` | Cleanup | 🟢 Low | ✓ Store |
| `12_system_cleanup` | Cleanup | None | — |
| `check_status` | Audit | None (read-only) | — |

> Full risk description for each script: [docs/RISKS.md](docs/RISKS.md)  
> Clean install tips and best practices: [docs/TIPS.md](docs/TIPS.md)

---

## Reverting Changes

Run `10_undo_all.bat` as Administrator to restore all settings to Windows defaults.
Alternatively, use the System Restore point created in step 01.

---

## What is NOT changed

To avoid any chance of breaking your system, these are intentionally left alone:

-  No hosts file modifications (see [docs/RISKS.md](docs/RISKS.md) for optional extra steps)
-  No Windows Defender / Security Center changes
-  No core Windows Update policy changes
-  No hardware driver tweaks
-  No CPU/GPU overclocking

---

## Português

Documentação em PT-BR disponível em [docs/pt-BR.md](docs/pt-BR.md).

---

## Contributing

Issues and PRs are welcome! Please read [docs/RISKS.md](docs/RISKS.md) before submitting new tweaks.
New scripts must follow the `_lib/` conventions (admin check, logger, colors) and must include a corresponding undo step in `10_undo_all.bat`.

---

## License

MIT — see [LICENSE](LICENSE).

## Author

**Alyson** · [github.com/Alyson256](https://github.com/Alyson256)

=======
# Vantage OS - Core Engine

> Introducing the brand new Vantage OS, featuring an upgraded interface and advanced tools. The next major update is just around the corner!

**Author:** **Alyson** · [github.com/Alyson256](https://github.com/Alyson256) 
**License:** MIT License | Licença MIT  
**Language:**  [PT-BR](./assets/docs/pt-br.md)  

---

![Vantage OS Dashboard](./assets/dashboard.png)

## The Vision
Vantage OS is not just a cleaning script. It is a low-level telemetry and optimization dashboard featuring a next-generation interface, designed to monitor hardware in real-time (CPU, GPU, DPC Latency) and apply surgical optimizations without system overhead.

*Note: The UI/UX foundation and component architecture were accelerated and structured utilizing AI tools. This approach allowed for rapid prototyping, ensuring a premium visual experience while maintaining absolute focus on the core engine's performance and low-level integrations.*

## Key Features
- **Real-Time Telemetry:** Monitor usage, temperature, and power consumption.
- **Latency Analysis:** Track DPC and ISR to ensure zero FPS drops in real-time tasks.
- **One-Click Optimization:** Safely clean RAM cache and system junk.
- **Modern UI/UX:** Clean, performance-focused desktop design with native Dark Mode support.

## Project Status: Active Development
**Current Phase:** UI/UX Refactoring & Backend Integration

The visual foundation is deployed, and I am currently running a sprint focused on stability and WebSocket integration to bind the React frontend with the C/Python hardware telemetry backend.

- **Hotfixes:** Resolving React component lifecycle issues, reorganizing component architecture, and isolating data states.
- **Code Cleanup:** Stripping redundant mobile-responsive CSS classes to ensure a strictly lightweight desktop experience.
- **Up Next:** Building the local Python/C core engine to feed the `ws://localhost:3000` telemetry stream.
>>>>>>> 4c999db (update: some hotfixes and more to the frontend)
