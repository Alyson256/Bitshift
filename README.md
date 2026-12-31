<a id="top"></a>

<p align="center">
  <img src="./assets/banner.svg" alt="BitShift – Modern Windows Telemetry & Optimization" width="100%" />
</p>

<p align="center">
  <a href="https://github.com/Alyson256/Bitshift/releases/latest"><img src="https://img.shields.io/badge/Download-v4.5_Beta-0078D4?style=flat-square&logo=windows&logoColor=white" alt="Download Latest Release" /></a>
  <img src="https://img.shields.io/badge/.NET-10-0B111E?style=flat-square&logo=dotnet&logoColor=38BDF8" alt=".NET 10" />
  <img src="https://img.shields.io/badge/Architecture-User--Mode_(Ring--3)-0B111E?style=flat-square&logo=shield&logoColor=10B981" alt="User-Mode Ring-3" />
  <a href="./LICENSE.md"><img src="https://img.shields.io/badge/License-MIT-0B111E?style=flat-square&logoColor=38BDF8" alt="MIT License" /></a>
  <a href="./docs/DONATE.md"><img src="https://img.shields.io/badge/Support-Project-111A2E?style=flat-square&logo=githubsponsors&logoColor=38BDF8" alt="Support BitShift" /></a>
</p>

<p align="center">
  <a href="./README.md"><img src="https://img.shields.io/badge/Lang-English-0078D4?style=flat-square" alt="English" /></a>
  <a href="./README.pt-BR.md"><img src="https://img.shields.io/badge/Idioma-Portugu%C3%AAs_(BR)-111A2E?style=flat-square" alt="Português (Brasil)" /></a>
</p>

<p align="center">
  <a href="#documentation">Documentation</a> ·
  <a href="./SECURITY.md#code-signing-policy">Security &amp; Signing</a> ·
  <a href="https://github.com/Alyson256/Bitshift/releases/latest">Releases</a> ·
  <a href="https://github.com/Alyson256/Bitshift/issues">Issues</a> ·
  <a href="./LICENSE.md">License</a>
</p>

> [!NOTE]
> **BitShift (v4.5)** is a lightweight, native Windows 10/11 desktop utility built with **C#, .NET 10, WPF-UI, and Win32/WMI APIs** — combining live hardware telemetry, 1-click PC Boost, and modular reversible system tweaks inside a bilingual (EN / PT-BR) interface.

---

## Documentation

> [!IMPORTANT]
> **Strictly User-Mode (Ring-3):** BitShift installs **zero kernel drivers** and avoids anti-cheat conflicts. Elevated privileges (UAC) are requested strictly on demand for system-level tweaks or Standby List memory cleanup.

> [!NOTE]
> **Windows SmartScreen Notice (Unsigned Open-Source Build):** Because BitShift is an independent open-source project still building public adoption (a requirement for free open-source code signing certificates such as SignPath Foundation), Windows may display a **SmartScreen** warning on first launch. Verify `SHA256SUMS.txt` from the GitHub Release (or build locally from source via `dotnet publish`), then click **More info → Run anyway** — see [`SECURITY.md`](./SECURITY.md#code-signing--windows-smartscreen-notice).

> [!WARNING]
> **Before running tweaks or cleanups in Release mode:** review [`docs/RISKS.md`](./docs/RISKS.md) for script-by-script impact (including potential conflicts with 24/7 antivirus/registry monitors) and create a Windows Restore Point (`01_restore_point.bat`).

> [!TIP]
> Want to test the UI without touching your system? Run `mock.bat` (or launch in **Debug** mode) to simulate normal, slow, empty, error, and UAC-denied states safely.

| Guide | Focus | English | Português (BR) |
| :--- | :--- | :---: | :---: |
| **Services & Contracts** | DI container, service interfaces, Win32/WMI & Mock-First layer | [`SERVICES.md`](./docs/SERVICES.md) | [`SERVICES_pt-BR.md`](./docs/SERVICES_pt-BR.md) |
| **Engineering Methods** | MVVM architecture, Ring-3 design & telemetry polling | [`METHODS.md`](./docs/METHODS.md) | [`METHODS_pt-BR.md`](./docs/METHODS_pt-BR.md) |
| **Tweaks & Risks** | Script-by-script impact, rollback & antivirus/registry notes | [`RISKS.md`](./docs/RISKS.md) | [`RISKS_pt-BR.md`](./docs/RISKS_pt-BR.md) |
| **Windows Setup Tips** | Clean OS baseline, maintenance habits & power tuning | [`TIPS.md`](./docs/TIPS.md) | [`TIPS_pt-BR.md`](./docs/TIPS_pt-BR.md) |
| **Security & Signing** | Ring-3 security boundaries, privacy & Code Signing Policy | [`SECURITY.md`](./SECURITY.md) | [`SECURITY.md`](./SECURITY.md) |


---


<p align="center">
  <a href="#top"><img src="./assets/footer.svg" alt="BitShift – Transparent, Reversible, and User-Mode Safe" width="100%" /></a>
</p>

<p align="center">
  <a href="https://github.com/Alyson256/Bitshift/releases/latest"><img src="https://img.shields.io/badge/Latest_Release-v4.5_Beta-0078D4?style=flat-square" alt="Latest Release" /></a>
  <a href="https://github.com/Alyson256/Bitshift/issues/new"><img src="https://img.shields.io/badge/Report-Bug_%2F_Idea-111A2E?style=flat-square&logoColor=38BDF8" alt="Report Bug or Idea" /></a>
  <a href="./docs/DONATE.md"><img src="https://img.shields.io/badge/Support-Project-111A2E?style=flat-square&logo=githubsponsors&logoColor=38BDF8" alt="Support BitShift" /></a>
  <a href="#top"><img src="https://img.shields.io/badge/%E2%86%91_Back_to-Top-0B111E?style=flat-square" alt="Back to Top" /></a>
</p>

<p align="center">
  Developed by <a href="https://github.com/Alyson256"><strong>Alyson Araújo</strong></a> · Released under the <a href="./LICENSE.md">MIT License</a>
</p>
