# Installation & Setup Tips

> Best practices for a clean Windows 10/11 installation before applying tweaks in BITSHIFT v4.5.

[🇺🇸 English](./TIPS.md) · [🇧🇷 Português (Brasil)](./TIPS_pt-BR.md)

---

## Install Windows Offline (Recommended)

When Windows 11 setup asks to connect to Wi-Fi or Ethernet, keep the machine offline if possible:

- Prevents forced Microsoft account login on Home editions
- Avoids automatic download of promotional/sponsored Microsoft Store bloatware
- Keeps activity syncing and advertising ID disabled from first boot

**Bypass options during Windows 11 OOBE:**

```text
On the "Let's connect you to a network" screen:
  1. Press Shift + F10 to open Command Prompt
  2. Windows 11 22H2/23H2:  OOBE\BYPASSNRO
  3. Windows 11 24H2+:       start ms-cxh:localonly
```

Use a short local username without spaces or accents (it becomes `C:\Users\<name>`).

---

## First-Boot Sequence

1. Pause Windows Update temporarily (**Settings → Windows Update → Pause updates**) before connecting to the internet.
2. Connect and install **hardware drivers first** directly from vendors instead of full telemetry-heavy suites:
   - **Chipset** (AMD or Intel)
   - **GPU** (NVIDIA / AMD / Intel bare driver via *Custom → Clean install* when available)
   - **Audio / Network** (only if needed beyond inbox drivers)
3. Open **BITSHIFT** as Administrator (**Mode chip** in the top bar → `Admin Active`):
   - Create a **System Restore Point** first in **System Tweaks** (`01_restore_point.bat`)
   - Review risks in [RISKS.md](./RISKS.md) and apply only the tweaks you need
   - Use **PC Boost** to select your preferred power plan and clean temporary caches
4. Resume Windows Update.

---

## Windows Defender, Third-Party AV & Essential Tools

- Keep **Windows Defender** active — none of BITSHIFT's privacy or telemetry tweaks weaken or disable Defender.
- If you run **24/7 behavioral antivirus or registry-monitoring suites** (such as Kaspersky, Bitdefender, or similar endpoint monitors), verify `SHA256SUMS.txt` first and inspect BITSHIFT's script console output in case registry/service writes were blocked or overwritten. Avoid stacking multiple system tweakers at the same time (see [RISKS.md](./RISKS.md)).
- Optional: disable *"Automatic sample submission"* in Windows Security if you prefer zero cloud sample uploads.
- Clean software installation via `winget`:

```powershell
winget install 7zip.7zip VideoLAN.VLC Mozilla.Firefox --accept-source-agreements --accept-package-agreements
```
