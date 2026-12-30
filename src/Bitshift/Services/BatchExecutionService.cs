using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.Versioning;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    [SupportedOSPlatform("windows")]
    public sealed class BatchExecutionService : IBatchExecutionService
    {
        private static readonly Regex SafeScriptArgsRegex = new(@"^[a-zA-Z0-9/\-_\s]*$", RegexOptions.Compiled);
        private readonly ILocalizationService? _localizationService;

        public event Action<string>? OutputReceived;

        public BatchExecutionService(ILocalizationService? localizationService = null)
        {
            _localizationService = localizationService;
        }

        public bool IsAdministrator()
        {
            try
            {
                using var identity = WindowsIdentity.GetCurrent();
                var principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch
            {
                return false;
            }
        }

        public string GetScriptsDirectory() => ScriptIntegrityGuard.ResolveScriptsDirectory();

        public async Task<ScriptExecutionResult> ExecuteScriptAsync(
            string scriptRelativeName,
            string? arguments = null,
            CancellationToken cancellationToken = default)
        {
            if (!string.IsNullOrEmpty(arguments) && !SafeScriptArgsRegex.IsMatch(arguments))
            {
                string invalidArgMsg = "[SECURITY] Execution blocked: invalid characters in script arguments.";
                OutputReceived?.Invoke(invalidArgMsg);
                return new ScriptExecutionResult(false, -2, string.Empty, invalidArgMsg);
            }

            string scriptsDir = GetScriptsDirectory();
            string scriptPath = Path.Combine(scriptsDir, scriptRelativeName);

            if (!File.Exists(scriptPath))
            {
                string errMsg = _localizationService?.Format("batchScriptNotFoundFormat", scriptPath)
                    ?? $"[ERROR] Script not found: {scriptPath}";
                OutputReceived?.Invoke(errMsg);
                return new ScriptExecutionResult(false, -1, string.Empty, errMsg);
            }

            // Hold shared read locks across verification and execution to eliminate TOCTOU tampering
            using ScriptIntegrityLease integrityLease = ScriptIntegrityGuard.VerifyAndLockScriptBeforeExecution(scriptsDir, scriptRelativeName);
            ScriptIntegrityReport integrity = integrityLease.Report;
            if (!integrity.IsValid)
            {
                string failedTarget = integrity.FailedScript ?? scriptRelativeName;
                string securityErr = integrity.Reason switch
                {
                    ScriptIntegrityFailureReason.HashMismatch =>
                        _localizationService?.Format("batchIntegrityMismatchFormat", failedTarget)
                        ?? $"[SECURITY] Execution blocked: SHA-256 hash mismatch in '{failedTarget}' (modified or tampered file).",
                    ScriptIntegrityFailureReason.UnregisteredScript or ScriptIntegrityFailureReason.PathTraversalBlocked =>
                        _localizationService?.Format("batchIntegrityUntrustedFormat", failedTarget)
                        ?? $"[SECURITY] Execution blocked: '{failedTarget}' is not in the official BitShift SHA-256 manifest.",
                    _ =>
                        _localizationService?.Format("batchIntegrityMissingFormat", failedTarget)
                        ?? $"[SECURITY] Execution blocked: required dependency '{failedTarget}' could not be verified."
                };

                OutputReceived?.Invoke(securityErr);
                return new ScriptExecutionResult(false, -2, string.Empty, securityErr);
            }

            string safeArgs = string.IsNullOrWhiteSpace(arguments) ? string.Empty : $" {arguments.Trim()}";
            string args = $"/c \"\"{scriptPath}\"{safeArgs}\"";

            OutputReceived?.Invoke(
                _localizationService?.Format("batchRunningScriptFormat", scriptRelativeName, arguments ?? string.Empty)
                ?? $">> Running: {scriptRelativeName} {arguments ?? ""}");

            // Use System32 as WorkingDirectory so cmd.exe never resolves system commands from the user-writable Scripts folder
            return await RunProcessInternalAsync(
                ResolveSystemBinary("cmd.exe"),
                args,
                Environment.SystemDirectory,
                runAsAdmin: false,
                broadcastOutput: true,
                cancellationToken);
        }

        public async Task<ScriptExecutionResult> ExecuteCommandAsync(
            string command,
            string? arguments = null,
            bool runAsAdmin = false,
            bool broadcastOutput = true,
            CancellationToken cancellationToken = default)
        {
            if (broadcastOutput)
            {
                OutputReceived?.Invoke(
                    _localizationService?.Format("batchRunningScriptFormat", command, arguments ?? string.Empty)
                    ?? $">> Running: {command} {arguments ?? ""}");
            }

            return await RunProcessInternalAsync(
                ResolveSystemBinary(command),
                arguments ?? string.Empty,
                Environment.SystemDirectory,
                runAsAdmin,
                broadcastOutput,
                cancellationToken);
        }

        public async Task<ScriptExecutionResult> ExecutePowerShellAsync(
            string powerShellScript,
            bool runAsAdmin = false,
            bool broadcastOutput = true,
            CancellationToken cancellationToken = default)
        {
            if (broadcastOutput)
            {
                OutputReceived?.Invoke(_localizationService?.Get("batchRunningPs") ?? ">> Running PowerShell script...");
            }

            string encodedScript = Convert.ToBase64String(Encoding.Unicode.GetBytes(powerShellScript));
            string args = $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -EncodedCommand {encodedScript}";
            return await RunProcessInternalAsync(
                ResolveSystemBinary("powershell.exe"),
                args,
                Environment.SystemDirectory,
                runAsAdmin,
                broadcastOutput,
                cancellationToken);
        }

        /// <summary>
        /// Resolves well-known Windows system binaries to absolute System32 paths so CreateProcess
        /// never searches the portable app folder (e.g. Downloads) before C:\Windows\System32 (CWE-426/427).
        /// </summary>
        internal static string ResolveSystemBinary(string command)
        {
            if (string.IsNullOrWhiteSpace(command)) return command;

            string trimmed = command.Trim();
            if (Path.IsPathRooted(trimmed)) return trimmed;

            string sysDir = Environment.SystemDirectory;
            return trimmed.ToLowerInvariant() switch
            {
                "cmd" or "cmd.exe" => Path.Combine(sysDir, "cmd.exe"),
                "net" or "net.exe" => Path.Combine(sysDir, "net.exe"),
                "powercfg" or "powercfg.exe" => Path.Combine(sysDir, "powercfg.exe"),
                "powershell" or "powershell.exe" => Path.Combine(sysDir, "WindowsPowerShell", "v1.0", "powershell.exe"),
                "reg" or "reg.exe" => Path.Combine(sysDir, "reg.exe"),
                "sc" or "sc.exe" => Path.Combine(sysDir, "sc.exe"),
                "ipconfig" or "ipconfig.exe" => Path.Combine(sysDir, "ipconfig.exe"),
                "netsh" or "netsh.exe" => Path.Combine(sysDir, "netsh.exe"),
                "fltmc" or "fltmc.exe" => Path.Combine(sysDir, "fltmc.exe"),
                _ => trimmed
            };
        }

        private async Task<ScriptExecutionResult> RunProcessInternalAsync(
            string fileName,
            string arguments,
            string workingDirectory,
            bool runAsAdmin = false,
            bool broadcastOutput = true,
            CancellationToken cancellationToken = default)
        {
            var outputLock = new object();
            var outputBuilder = new StringBuilder();
            var errorBuilder = new StringBuilder();
            bool shouldElevate = runAsAdmin && !IsAdministrator();

            string safeWorkingDir = Directory.Exists(workingDirectory)
                ? workingDirectory
                : Environment.SystemDirectory;

            var startInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                WorkingDirectory = safeWorkingDir,
            };

            if (shouldElevate)
            {
                startInfo.UseShellExecute = true;
                startInfo.Verb = "runas";
                startInfo.WindowStyle = ProcessWindowStyle.Hidden;
            }
            else
            {
                startInfo.UseShellExecute = false;
                startInfo.CreateNoWindow = true;
                startInfo.RedirectStandardOutput = true;
                startInfo.RedirectStandardError = true;
                startInfo.StandardOutputEncoding = Encoding.UTF8;
                startInfo.StandardErrorEncoding = Encoding.UTF8;
                startInfo.EnvironmentVariables["AUTO_CONFIRM"] = "1";
                startInfo.EnvironmentVariables["NON_INTERACTIVE"] = "1";
                startInfo.EnvironmentVariables["CI"] = "1";

                // Prepend trusted Windows system directories to PATH so batch scripts resolve native tools from System32 first
                string sysDir = Environment.SystemDirectory;
                string psDir = Path.Combine(sysDir, "WindowsPowerShell", "v1.0");
                string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
                string existingPath = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
                startInfo.EnvironmentVariables["PATH"] = $"{sysDir};{psDir};{winDir};{existingPath}";
            }

            Process? activeProcess = null;
            try
            {
                using var process = new Process { StartInfo = startInfo };
                activeProcess = process;

                if (!startInfo.UseShellExecute)
                {
                    process.OutputDataReceived += (_, e) =>
                    {
                        if (e.Data == null) return;
                        string clean = SanitizeStreamLine(e.Data);
                        if (clean.Length == 0 && e.Data.Contains('\0')) return;

                        lock (outputLock)
                        {
                            outputBuilder.AppendLine(clean);
                        }

                        if (broadcastOutput)
                        {
                            OutputReceived?.Invoke(clean);
                        }
                    };

                    process.ErrorDataReceived += (_, e) =>
                    {
                        if (e.Data == null) return;
                        string clean = SanitizeStreamLine(e.Data);
                        if (clean.Length == 0 && e.Data.Contains('\0')) return;

                        lock (outputLock)
                        {
                            errorBuilder.AppendLine(clean);
                        }

                        if (broadcastOutput)
                        {
                            OutputReceived?.Invoke($"[ERR] {clean}");
                        }
                    };
                }

                if (!process.Start())
                {
                    return new ScriptExecutionResult(
                        false,
                        -1,
                        string.Empty,
                        _localizationService?.Get("batchStartFailed") ?? "Failed to start process.");
                }

                if (!startInfo.UseShellExecute)
                {
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();
                }

                await process.WaitForExitAsync(cancellationToken);

                bool success = process.ExitCode == 0;
                string finalOutput;
                string finalError;
                lock (outputLock)
                {
                    finalOutput = outputBuilder.ToString();
                    finalError = errorBuilder.ToString();
                }

                if (broadcastOutput)
                {
                    OutputReceived?.Invoke(success
                        ? (_localizationService?.Format("batchExitSuccessFormat", process.ExitCode) ?? $"[OK] Completed successfully (Exit code {process.ExitCode})")
                        : (_localizationService?.Format("batchExitWarnFormat", process.ExitCode) ?? $"[WARNING] Completed with warning/exit code {process.ExitCode}"));
                }

                return new ScriptExecutionResult(success, process.ExitCode, finalOutput, finalError);
            }
            catch (OperationCanceledException)
            {
                TryKillProcessTree(activeProcess);
                if (activeProcess != null)
                {
                    try
                    {
                        await Task.WhenAny(activeProcess.WaitForExitAsync(CancellationToken.None), Task.Delay(500, CancellationToken.None));
                    }
                    catch
                    {
                    }
                }

                if (broadcastOutput)
                {
                    OutputReceived?.Invoke(_localizationService?.Get("batchCancelledLog") ?? "[WARNING] Operation cancelled by user.");
                }

                string partialOutput;
                lock (outputLock)
                {
                    partialOutput = outputBuilder.ToString();
                }

                return new ScriptExecutionResult(
                    false,
                    -1,
                    partialOutput,
                    _localizationService?.Get("batchCancelledErr") ?? "Operation cancelled.");
            }
            catch (Exception ex)
            {
                if (broadcastOutput)
                {
                    OutputReceived?.Invoke(_localizationService?.Format("batchExceptionFormat", ex.Message) ?? $"[ERROR] Execution exception: {ex.Message}");
                }

                string partialOutput;
                lock (outputLock)
                {
                    partialOutput = outputBuilder.ToString();
                }

                return new ScriptExecutionResult(false, -1, partialOutput, ex.Message);
            }
        }

        private static string SanitizeStreamLine(string raw)
        {
            // Tools like sfc.exe emit UTF-16LE bytes over redirected stdout pipes, inserting '\0' characters
            return raw.Contains('\0') ? raw.Replace("\0", string.Empty, StringComparison.Ordinal) : raw;
        }

        private static void TryKillProcessTree(Process? process)
        {
            if (process == null) return;
            try
            {
                if (!process.HasExited)
                {
                    process.Kill(entireProcessTree: true);
                }
            }
            catch
            {
                // Ignore if process already exited or elevation boundary blocks termination
            }
        }
    }
}
