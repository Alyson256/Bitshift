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

## Code Signing Policy

> **Status:** Code signing certificate application with the **SignPath Foundation** is currently **pending approval**. Until approved, release artifacts are distributed with CI-generated `SHA256SUMS.txt` checksums. Once approved, official releases will be signed with: *Free code signing provided by [SignPath.io](https://signpath.io/), certificate by [SignPath Foundation](https://signpath.org/).*

### Team Roles & Members

| Role | Member | Responsibility |
| :--- | :--- | :--- |
| **Committers & Reviewers** | [@Alyson256](https://github.com/Alyson256) (Alyson Araújo) | Authors, reviews, and tests source code changes before merging into `main`. |
| **Approvers** | [@Alyson256](https://github.com/Alyson256) (Alyson Araújo) | Authorizes release tags and approves signing requests for official builds. |

### Scope of Signed Artifacts

* **Signed (upon approval):** first-party Windows release binary (`Bitshift.exe`) built directly from this repository.
* **Not covered by the project certificate:** third-party Microsoft `.NET 10` runtime DLLs bundled in the self-contained package and standalone `.bat` scripts (which are instead protected by embedded SHA-256 verification via `ScriptIntegrityGuard` and published in `SHA256SUMS.txt`).

### Build Provenance & Pipeline Integrity

* Official binaries are compiled exclusively on GitHub-hosted `windows-latest` runners via [`.github/workflows/release-windows.yml`](./.github/workflows/release-windows.yml) from SemVer tags (`vX.Y.Z`) on `main`.
* The build workflow enforces `ContinuousIntegrationBuild=true`, `Deterministic=true`, `TreatWarningsAsErrors=true`, commit-SHA-pinned GitHub Actions, least-privilege `GITHUB_TOKEN` scopes, and automated xUnit verification (`dotnet test`) before packaging.
* Private code signing keys are never stored on local developer machines.

## Reporting a Vulnerability

Please **do not** open public issues for security vulnerabilities, privilege-escalation bugs, or unsafe script behavior.

1. Use GitHub's **[Private Vulnerability Reporting](https://github.com/Alyson256/Bitshift/security/advisories/new)** in this repository.
2. Include the BitShift version, Windows build (`winver`), steps to reproduce, and affected component/script (if applicable).

Reports are acknowledged as soon as possible, and validated fixes are credited in the release notes unless you prefer to remain anonymous.
