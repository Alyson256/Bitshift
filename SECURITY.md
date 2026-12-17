# Security Policy

## Supported Versions

| Version | Supported |
| :--- | :---: |
| `4.5.x` (Beta) | ✅ |
| `< 4.5` | ❌ |

## Security Boundaries (Ring-3 Design)

BitShift operates strictly in **User-Mode (Ring-3)**:

* **Zero kernel drivers:** no `.sys` driver is bundled, extracted, or installed.
* **On-demand UAC elevation:** runs as `asInvoker` by default; Administrator privileges are requested only when explicitly triggered by the user for system tweaks or Standby List cleanup.
* **Zero external telemetry:** no analytics or crash uploads; unhandled exceptions are written locally to `%LocalAppData%\Bitshift\crash.log`.
* **Integrity verification:** always verify downloaded release archives against the published `SHA256SUMS.txt`.

## Reporting a Vulnerability

Please **do not** open public issues for security vulnerabilities, privilege-escalation bugs, or unsafe script behavior.

1. Use GitHub's **[Private Vulnerability Reporting](https://github.com/Alyson256/Bitshift/security/advisories/new)** in this repository.
2. Include the BitShift version, Windows build (`winver`), steps to reproduce, and affected component/script (if applicable).

Reports are acknowledged as soon as possible, and validated fixes are credited in the release notes unless you prefer to remain anonymous.
