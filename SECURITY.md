# Security Policy

## Supported Versions

| Version | Supported |
| :--- | :---: |
| `4.5.x` | ✅ |
| `< 4.5` | ❌ |

## Security Boundaries (Ring-3 Design)

BitShift operates strictly in **User-Mode (Ring-3)**:

* **Zero kernel drivers:** no `.sys` driver is bundled, extracted, or installed.
* **On-demand UAC elevation:** runs as `asInvoker` by default; Administrator privileges are requested only when explicitly triggered by the user for system tweaks or Standby List memory cleanup.
* **Script integrity (anti-TOCTOU):** all 24 bundled `.bat` scripts are verified against hardcoded SHA-256 hashes before execution and copied into an ACL-isolated per-user staging directory.
* **Per-user data isolation & local crash logs:** user settings, logs, and temporary staging folders live strictly under per-user ACL-protected `%LocalAppData%\Bitshift` (NTFS junctions/symlinks blocked), and crash logs redact user profile paths.
* **Release verification:** always verify downloaded release archives against the published `SHA256SUMS.txt`.

## Privacy Policy

BitShift is 100% open-source (MIT License) with **zero background telemetry, zero analytics, and zero personal data (PII) collection**:

* Hardware telemetry (CPU, RAM, GPU, disk, network) is read and displayed strictly locally on your machine.
* The optional in-app feedback form is triggered solely by explicit user action and transmits only the star rating, optional text message, UI language, and app version — never usernames, file paths, or hardware identifiers.
* The optional update check performs a read-only request to the public GitHub Releases API for `Alyson256/Bitshift`.

## Code Signing & Windows SmartScreen Notice

> [!NOTE]
> **Unsigned Open-Source Releases (SmartScreen Warning):** Official BitShift releases are currently **not digitally signed**, so Windows may display a **Microsoft Defender SmartScreen** prompt (*"Windows protected your PC"*) on first launch. This is **not** a malware detection — it happens solely because BitShift is an independent open-source project still building the public adoption and community visibility required for a free **SignPath Foundation** certificate (or equivalent open-source CA).

### How to Verify Before Running

1. **Verify checksums:** compare the downloaded archive and `Bitshift.exe` against the CI-generated `SHA256SUMS.txt` attached to every GitHub Release.
2. **Audit the CI build:** inspect the public build logs in [GitHub Actions](https://github.com/Alyson256/Bitshift/actions) (`release-windows.yml`) confirming all automated xUnit tests and script SHA-256 checks passed.
3. **Or build from source:** clone this repository and run `dotnet publish src/Bitshift/Bitshift.csproj -c Release -r win-x64 --self-contained true` locally.

Once verified, you can proceed through the SmartScreen prompt via **More info → Run anyway**.

## Code Signing Policy

> **Status:** Currently distributing unsigned reproducible CI builds with `SHA256SUMS.txt`. BitShift intends to reapply for free **SignPath Foundation** code signing once the project reaches broader public community adoption.

### Team Roles & Members

| Role | Member | Responsibility |
| :--- | :--- | :--- |
| **Committers & Reviewers** | [@Alyson256](https://github.com/Alyson256) (Alyson Araújo) | Authors, reviews, and tests source code changes before merging into `main`. |
| **Approvers** | [@Alyson256](https://github.com/Alyson256) (Alyson Araújo) | Authorizes release tags and approves signing requests for official builds. |

### Scope of Signed Artifacts

* **Target artifact (once code signing is enabled):** first-party Windows release binary (`Bitshift.exe`) built directly from this repository.
* **Not covered by the project certificate:** third-party Microsoft `.NET 10` runtime DLLs bundled in the self-contained package and standalone `.bat` scripts (which are instead protected by embedded SHA-256 verification via `ScriptIntegrityGuard` and published in `SHA256SUMS.txt`).

### Build Provenance & Pipeline Integrity

* Official binaries are compiled exclusively on GitHub-hosted `windows-latest` runners via [`.github/workflows/release-windows.yml`](./.github/workflows/release-windows.yml) from SemVer tags (`vX.Y.Z`) on `main`.
* The build workflow enforces `ContinuousIntegrationBuild=true`, `Deterministic=true`, `TreatWarningsAsErrors=true`, commit-SHA-pinned GitHub Actions, least-privilege `GITHUB_TOKEN` scopes, and automated xUnit verification (`dotnet test`) before packaging.
* Private code signing keys will never be stored on local developer machines.

## Reporting a Vulnerability

Please **do not** open public issues for security vulnerabilities, privilege-escalation bugs, or unsafe script behavior.

1. Use GitHub's **[Private Vulnerability Reporting](https://github.com/Alyson256/Bitshift/security/advisories/new)** in this repository.
2. Include the BitShift version, Windows build (`winver`), steps to reproduce, and affected component/script (if applicable).

Reports are acknowledged as soon as possible, and validated fixes are credited in the release notes unless you prefer to remain anonymous.
