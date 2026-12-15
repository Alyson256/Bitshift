<p align="center">
  <img src="./assets/banner.svg" alt="BitShift — Modern Windows Telemetry & Optimization" width="100%" />
</p>

> A native Windows desktop application (v4.5) built with C# and WPF, featuring hardware telemetry, system optimization tools, and a bilingual English / Brazilian Portuguese interface.

[🇺🇸 English](./README.md) · [🇧🇷 Português (Brasil)](./README.pt-BR.md)

**Development:** [Alyson Araújo](https://github.com/Alyson256) · [Repository](https://github.com/Alyson256/Bitshift) · [Support via Ko-fi](https://ko-fi.com/alyson256)

## Documentation

> **Recommended reading:** Before running tweaks or cleanups in Release mode, read the [`docs/`](./docs/) guides for full details on engineering methods, script-by-script risks (including conflicts with 24/7 antivirus/registry monitors), and Windows setup tips.

- [Engineering Methods & Architecture](./docs/METHODS.md) · [Português](./docs/METHODS_pt-BR.md)
- [Tweaks & Operations Risks](./docs/RISKS.md) · [Português](./docs/RISKS_pt-BR.md)
- [Clean Windows Setup Tips](./docs/TIPS.md) · [Português](./docs/TIPS_pt-BR.md)

## About

BITSHIFT is a lightweight native WPF application organized with MVVM and dependency injection. The UI consumes service contracts; in Debug mode, mock implementations let you test normal, slow, empty, error, and UAC-denied states without executing scripts or modifying Windows.

The application runs strictly in user mode (Ring-3) without kernel drivers, continuous UI animations, or backdrop blur effects.

## Current features

- **Overview:** unified 2×2 hardware grid (CPU, GPU, RAM, Storage) with flat progress bars, expandable **General Specs**, **Copy specs** to clipboard, **Export** (`.json` / `.txt` chosen via Save dialog), and smart telemetry polling that pauses automatically when minimized or on another tab.
- **PC Boost:** Windows power profile switching (`Eco`, `Balanced`, `High Performance`), temporary/cache cleanup with configurable day threshold, and RAM working-set cleanup scoped strictly to BITSHIFT's own process.
- **System Tweaks:** categorized Windows optimization scripts (`01`–`13`, including Restore Point creation, Windows 11 debloat, and rollback via `10_undo_all.bat`) with real-time execution output.
- **Top Bar Controls:** instant `PT`/`EN` language switching, Dark/Light theme toggle, and `Admin Active` / `Standard mode` UAC chip directly in the `TitleBar`.
- **Settings:** Win32 system tray minimization, Windows 10/11 accent color sync or custom accent swatches, startup update check, and configurable telemetry refresh rate (`1s` / `2s` / `5s`).
- **About & Support:** displays platform details, v4.5 application version, execution privileges, MIT license, GitHub repository, and Ko-fi support links.

The telemetry service reports only real data exposed by Windows APIs/WMI and does not fabricate CPU/GPU temperatures or DPC/ISR latency metrics.

## Technology

- C# 13 and .NET 10 (`net10.0-windows10.0.19041.0`)
- WPF, XAML, and WPF-UI (`4.3.0`)
- MVVM with `CommunityToolkit.Mvvm` and `Microsoft.Extensions.DependencyInjection`
- Native Win32 interop (`Shell_NotifyIconW`, `HwndSource`, `dwmapi.dll`, `kernel32.dll`, `psapi.dll`) and one-shot WMI hardware inspection
- Local runtime settings in `%LocalAppData%\Bitshift\bitshift_settings.json` and unhandled error logs in `%LocalAppData%\Bitshift\crash.log`

## Requirements

- Windows 10 (build 19041 or later) or Windows 11
- .NET 10 SDK
- Visual Studio 2022/2026 (with .NET desktop workload) or VS Code with the .NET 10 SDK installed

## Build and run

Run these commands from the repository root in PowerShell:

```powershell
dotnet restore .\Bitshift.slnx
dotnet build .\Bitshift.slnx --configuration Debug
dotnet run --project .\src\Bitshift\Bitshift.csproj --configuration Debug
```

A Debug build uses mock services by default. Release uses real services by default; operations in **PC Boost** and **System Tweaks** can inspect or modify Windows settings.

## Download and verification

The release workflow produces `Bitshift-win-x64-portable.zip` and `SHA256SUMS.txt`. Download both files from the Releases page or from the `Bitshift-win-x64` artifact of a manual workflow run, and keep them in the same folder.

To verify the ZIP's SHA-256 hash in PowerShell:

```powershell
$checksum = Select-String -Path .\SHA256SUMS.txt -Pattern '^\s*([0-9a-fA-F]{64})\s+Bitshift-win-x64-portable\.zip$' | Select-Object -First 1
if (-not $checksum) { throw "ZIP hash not found in SHA256SUMS.txt." }
$expected = $checksum.Matches[0].Groups[1].Value
$actual = (Get-FileHash .\Bitshift-win-x64-portable.zip -Algorithm SHA256).Hash
if ($actual -ne $expected) { throw "The hash does not match; do not run the file." }
"SHA-256 verified."
```

The executable is not digitally signed yet. SmartScreen or antivirus software may show a warning; verify the download source and hash before running it.

### Test the workflow without publishing a release

On GitHub, open **Actions → Build and Release Windows Desktop App → Run workflow**, select the target branch (e.g., `Interface-UIUX`), and keep the `0.0.0-dev` test version (or enter another valid version). This run builds and uploads the `Bitshift-win-x64` artifact but does not create or publish a GitHub Release.

## Mock mode

Mocks provide sample data and simulate telemetry, specifications, optimizations, tweaks, updates, script output, and UAC outcomes. The mock script executor never runs commands. Settings, localization, Windows theme/accent sync, Win32 tray, and WPF dialogs remain real.

Set environment variables in PowerShell before starting the application (or run `.\test.bat`):

```powershell
$env:BITSHIFT_MOCK_SCENARIO = "slow"
$env:BITSHIFT_MOCK_DELAY_MS = "1000"
$env:BITSHIFT_MOCK_UPDATE_AVAILABLE = "true"
dotnet run --project .\src\Bitshift\Bitshift.csproj --configuration Debug
```

| Variable | Values | Purpose |
|---|---|---|
| `BITSHIFT_USE_MOCK_SERVICES` | `true` or `false` | Overrides the default (mock in Debug, real in Release). |
| `BITSHIFT_MOCK_SCENARIO` | `normal`, `slow`, `empty`, `error`, `uac-denied` | Simulates common UI states. |
| `BITSHIFT_MOCK_DELAY_MS` | `0` to `30000` | Sets the simulated delay in milliseconds. |
| `BITSHIFT_MOCK_UPDATE_AVAILABLE` | `true` or `false` | Simulates an available update. |

The `slow` scenario enforces a delay of at least 2.5 seconds. To avoid real system operations, keep `BITSHIFT_USE_MOCK_SERVICES=true` and run a Debug build.

## Project structure

```text
├── docs/                   # Engineering methods, tweak risks, and Windows setup tips
├── src/Bitshift/
│   ├── Models/             # Data and result models used by services and UI
│   ├── Services/
│   │   ├── Abstractions/   # Contracts consumed by ViewModels
│   │   ├── Localization/   # English and Portuguese translation dictionaries
│   │   └── Mocks/          # Simulated implementations for development
│   ├── Scripts/            # .BAT scripts used by System Tweaks
│   ├── Themes/             # Dark/Light ResourceDictionaries, typography, and controls
│   ├── ViewModels/         # UI state and commands
│   └── Views/              # WPF screens
```

Dependency registration and mock/real service selection live in `src\Bitshift\App.xaml.cs`.

## UI languages

The `en` language code represents English; `pt` represents Brazilian Portuguese. Translations live in `src\Bitshift\Services\Localization\`. When adding UI text, provide both languages and register new keys in the appropriate translation class.

## Responsible use

Real services and scripts can inspect or change Windows settings. Always review actions in [docs/RISKS.md](./docs/RISKS.md), create a Restore Point before applying tweaks, avoid running multiple system optimizers or registry guards simultaneously (including 24/7 behavioral shields like Kaspersky that may block or revert registry/service writes), and grant UAC elevation only when needed. Debug mocks do not execute scripts.
