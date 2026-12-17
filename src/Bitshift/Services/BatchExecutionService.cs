using System;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    public class BatchExecutionService : IBatchExecutionService
    {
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

        public async Task<ScriptExecutionResult> ExecuteScriptAsync(string scriptRelativeName, string? arguments = null, CancellationToken cancellationToken = default)
        {
            string scriptsDir = GetScriptsDirectory();
            string scriptPath = Path.Combine(scriptsDir, scriptRelativeName);

            if (!File.Exists(scriptPath))
            {
                string errMsg = _localizationService?.Format("batchScriptNotFoundFormat", scriptPath)
                    ?? $"[ERROR] Script not found: {scriptPath}";
                OutputReceived?.Invoke(errMsg);
                return new ScriptExecutionResult(false, -1, string.Empty, errMsg);
            }

            ScriptIntegrityReport integrity = ScriptIntegrityGuard.VerifyScriptBeforeExecution(scriptsDir, scriptRelativeName);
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

            string scriptDir = Path.GetDirectoryName(scriptPath) ?? scriptsDir;
            string command = "cmd.exe";
            string args = $"/c \"\"{scriptPath}\" {arguments ?? string.Empty}\"";

            OutputReceived?.Invoke(
                _localizationService?.Format("batchRunningScriptFormat", scriptRelativeName, arguments ?? string.Empty)
                ?? $">> Running: {scriptRelativeName} {arguments ?? ""}");

            return await RunProcessInternalAsync(command, args, scriptDir, cancellationToken);
        }

        public async Task<ScriptExecutionResult> ExecuteBatchContentAsync(
            string batchContent,
            bool runAsAdmin = false,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(batchContent))
            {
                string emptyErr = _localizationService?.Get("batchEmptyScript") ?? "[!] .BAT script content is empty.";
                OutputReceived?.Invoke(emptyErr);
                return new ScriptExecutionResult(false, -1, string.Empty, emptyErr);
            }

            string tempFolder = Path.Combine(Path.GetTempPath(), "Bitshift");
            Directory.CreateDirectory(tempFolder);
            string tempScriptPath = Path.Combine(tempFolder, $"bitshift_exec_{Guid.NewGuid():N}.bat");

            try
            {
                string normalized = batchContent.Replace("\r\n", "\n", StringComparison.Ordinal)
                                                .Replace("\n", "\r\n", StringComparison.Ordinal);
                await File.WriteAllTextAsync(tempScriptPath, normalized, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), cancellationToken);

                OutputReceived?.Invoke(
                    _localizationService?.Format("batchRunningTempFormat", Path.GetFileName(tempScriptPath))
                    ?? $">> Running dynamic script ({Path.GetFileName(tempScriptPath)})...");
                if (runAsAdmin && !IsAdministrator())
                {
                    OutputReceived?.Invoke(
                        _localizationService?.Get("batchRequestingUac")
                        ?? "[INFO] Requesting UAC elevation (Administrator)...");
                }

                string args = $"/c \"\"{tempScriptPath}\"\"";
                return await RunProcessInternalAsync("cmd.exe", args, tempFolder, cancellationToken, runAsAdmin);
            }
            finally
            {
                try
                {
                    if (File.Exists(tempScriptPath))
                    {
                        File.Delete(tempScriptPath);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[BatchExecutionService] Temp script cleanup skipped: {ex.Message}");
                }
            }
        }

        public async Task<ScriptExecutionResult> ExecuteCommandAsync(string command, string? arguments = null, bool runAsAdmin = false, CancellationToken cancellationToken = default)
        {
            OutputReceived?.Invoke(
                _localizationService?.Format("batchRunningScriptFormat", command, arguments ?? string.Empty)
                ?? $">> Running: {command} {arguments ?? ""}");
            return await RunProcessInternalAsync(command, arguments ?? string.Empty, Directory.GetCurrentDirectory(), cancellationToken, runAsAdmin);
        }

        public async Task<ScriptExecutionResult> ExecutePowerShellAsync(string powerShellScript, bool runAsAdmin = false, CancellationToken cancellationToken = default)
        {
            OutputReceived?.Invoke(_localizationService?.Get("batchRunningPs") ?? ">> Running PowerShell script...");
            string command = "powershell.exe";
            string encodedScript = Convert.ToBase64String(Encoding.Unicode.GetBytes(powerShellScript));
            string args = $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -EncodedCommand {encodedScript}";
            return await RunProcessInternalAsync(command, args, Directory.GetCurrentDirectory(), cancellationToken, runAsAdmin);
        }

        private async Task<ScriptExecutionResult> RunProcessInternalAsync(
            string fileName,
            string arguments,
            string workingDirectory,
            CancellationToken cancellationToken,
            bool runAsAdmin = false)
        {
            var outputBuilder = new StringBuilder();
            var errorBuilder = new StringBuilder();
            bool shouldElevate = runAsAdmin && !IsAdministrator();

            var startInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                WorkingDirectory = workingDirectory,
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
            }

            Process? activeProcess = null;
            try
            {
                using var process = new Process { StartInfo = startInfo };
                activeProcess = process;

                if (!startInfo.UseShellExecute)
                {
                    process.OutputDataReceived += (s, e) =>
                    {
                        if (e.Data != null)
                        {
                            outputBuilder.AppendLine(e.Data);
                            OutputReceived?.Invoke(e.Data);
                        }
                    };

                    process.ErrorDataReceived += (s, e) =>
                    {
                        if (e.Data != null)
                        {
                            errorBuilder.AppendLine(e.Data);
                            OutputReceived?.Invoke($"[ERR] {e.Data}");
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
                string finalOutput = outputBuilder.ToString();
                string finalError = errorBuilder.ToString();

                OutputReceived?.Invoke(success
                    ? (_localizationService?.Format("batchExitSuccessFormat", process.ExitCode) ?? $"[OK] Completed successfully (Exit code {process.ExitCode})")
                    : (_localizationService?.Format("batchExitWarnFormat", process.ExitCode) ?? $"[WARNING] Completed with warning/exit code {process.ExitCode}"));

                return new ScriptExecutionResult(success, process.ExitCode, finalOutput, finalError);
            }
            catch (OperationCanceledException)
            {
                TryKillProcessTree(activeProcess);
                OutputReceived?.Invoke(_localizationService?.Get("batchCancelledLog") ?? "[WARNING] Operation cancelled by user.");
                return new ScriptExecutionResult(
                    false,
                    -1,
                    outputBuilder.ToString(),
                    _localizationService?.Get("batchCancelledErr") ?? "Operation cancelled.");
            }
            catch (Exception ex)
            {
                OutputReceived?.Invoke(_localizationService?.Format("batchExceptionFormat", ex.Message) ?? $"[ERROR] Execution exception: {ex.Message}");
                return new ScriptExecutionResult(false, -1, outputBuilder.ToString(), ex.Message);
            }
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
