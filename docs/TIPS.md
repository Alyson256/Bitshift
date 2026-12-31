<p align="left">
  <a href="../README.md"><img src="https://img.shields.io/badge/%E2%86%90_Back_to-README-0B111E?style=flat-square&logoColor=38BDF8" alt="Back to README" /></a>
  <a href="./TIPS.md"><img src="https://img.shields.io/badge/Lang-English-0078D4?style=flat-square" alt="English" /></a>
  <a href="./TIPS_pt-BR.md"><img src="https://img.shields.io/badge/Idioma-Portugu%C3%AAs_(BR)-111A2E?style=flat-square" alt="Português (BR)" /></a>
</p>

# Clean Windows Setup Tips

> [!NOTE]
> Best practices for a clean Windows 10/11 installation before applying tweaks and optimizations in **BitShift v4.5**.

---

## 1. Install Windows Offline (Recommended)

When the Windows 11 installer prompts for Wi-Fi or Ethernet, complete the initial setup offline whenever possible:

* Avoids mandatory Microsoft Account sign-in on **Home** editions.
* Prevents automatic background downloads of sponsored Microsoft Store apps and bloatware.
* Keeps activity syncing and Advertising ID disabled on first boot.

**How to bypass the network screen (OOBE) on Windows 11:**

On the *"Let's connect you to a network"* screen, press `Shift + F10` to open Command Prompt and run the command matching your build:

| Windows 11 Version | Command Prompt (`Shift + F10`) |
| :--- | :--- |
| **22H2 / 23H2** | `OOBE\BYPASSNRO` |
| **24H2+** | `start ms-cxh:localonly` |

> [!TIP]
> Pick a short local username **without spaces or accented characters** — it permanently sets your profile folder path (`C:\Users\<name>`), avoiding path issues with scripts, compilers, and CLI tools later.

---

## 2. Recommended First-Boot Sequence

1. **Pause Windows Update temporarily** under **Settings → Windows Update → Pause updates** before connecting to the internet.
2. **Connect and install hardware drivers first**, preferring clean vendor packages:
   * **Chipset:** AMD or Intel.
   * **Graphics (GPU):** NVIDIA / AMD / Intel driver via *Custom / Clean installation* to avoid heavy background suites.
   * **Audio & Network:** only if needed beyond standard inbox drivers.
3. **Launch BitShift as Administrator** (click the **Standard mode** chip in the top bar → `Admin Active`):
   * Create a **System Restore Point** first under **System Tweaks** (`01_restore_point.bat`).
   * Review script-by-script impacts in [`RISKS.md`](./RISKS.md) and apply only the tweaks you want.
   * Use **PC Boost** to select your power profile and clean temporary caches.
4. **Resume Windows Update** so security patches install normally.

---

## 3. Windows Defender, 24/7 Antivirus & Essential Tools

> [!IMPORTANT]
> **Keep Windows Defender enabled:** no privacy or telemetry tweak in BitShift disables, pauses, or weakens native Defender protection.

> [!WARNING]
> **Windows SmartScreen & 24/7 antivirus suites:** because BitShift is currently an unsigned open-source build (still building community adoption for free code signing), Windows SmartScreen may prompt on first run (**More info → Run anyway** after verifying `SHA256SUMS.txt` — see [`SECURITY.md`](../SECURITY.md#code-signing--windows-smartscreen-notice)). If you use 24/7 behavioral shields or registry guards (such as Kaspersky, Bitdefender, or similar), watch the live BitShift console for blocked writes and never run competing optimizers simultaneously (see [`RISKS.md`](./RISKS.md)).

* **Optional:** turn off *"Automatic sample submission"* in **Windows Security** if you prefer to avoid automatic uploads.
* **Fast, clean install of essential utilities via `winget`:**

```powershell
winget install 7zip.7zip VideoLAN.VLC Mozilla.Firefox --accept-source-agreements --accept-package-agreements
```
