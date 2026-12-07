using System;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services.Mocks
{
    public sealed class MockBatchExecutionService : IBatchExecutionService
    {
        private readonly MockServiceOptions _options;
        private readonly ILocalizationService? _localizationService;

        public event Action<string>? OutputReceived;

        public MockBatchExecutionService(MockServiceOptions options, ILocalizationService? localizationService = null)
        {
            _options = options;
            _localizationService = localizationService;
        }

        public bool IsAdministrator() => false;

        public string GetScriptsDirectory() => "<mock-scripts>";

        public Task<ScriptExecutionResult> ExecuteScriptAsync(
            string scriptRelativeName,
            string? arguments = null,
            CancellationToken cancellationToken = default)
        {
            string op = _localizationService?.Format("mockScriptPrefixFormat", scriptRelativeName)
                ?? $"script {scriptRelativeName}";
            return SimulateAsync(op, runAsAdmin: false, cancellationToken);
        }

        public Task<ScriptExecutionResult> ExecuteBatchContentAsync(
            string batchContent,
            bool runAsAdmin = false,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(batchContent))
            {
                return Task.FromResult(new ScriptExecutionResult(
                    false,
                    -1,
                    string.Empty,
                    _localizationService?.Get("batchEmptyScript") ?? "[!] .BAT script content is empty."));
            }

            string op = _localizationService?.Get("mockInlineBat") ?? "inline .BAT script";
            return SimulateAsync(op, runAsAdmin, cancellationToken);
        }

        public Task<ScriptExecutionResult> ExecuteCommandAsync(
            string command,
            string? arguments = null,
            bool runAsAdmin = false,
            CancellationToken cancellationToken = default)
        {
            return SimulateAsync($"{command} {arguments}".Trim(), runAsAdmin, cancellationToken);
        }

        public Task<ScriptExecutionResult> ExecutePowerShellAsync(
            string powerShellScript,
            bool runAsAdmin = false,
            CancellationToken cancellationToken = default)
        {
            string op = _localizationService?.Get("mockPsScript") ?? "PowerShell script";
            return SimulateAsync(op, runAsAdmin, cancellationToken);
        }

        private async Task<ScriptExecutionResult> SimulateAsync(
            string operation,
            bool runAsAdmin,
            CancellationToken cancellationToken)
        {
            if (!_options.IsEmpty)
            {
                OutputReceived?.Invoke(
                    _localizationService?.Format("mockSimulatingFormat", operation)
                    ?? $"[MOCK] Simulating {operation}.");
            }

            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                await _options.SimulateDelayAsync(450, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();
            }
            catch (OperationCanceledException)
            {
                string cancelled = _localizationService?.Get("mockCancelledLog") ?? "[WARNING] Mock operation cancelled.";
                OutputReceived?.Invoke(cancelled);
                return new ScriptExecutionResult(
                    false,
                    -1,
                    cancelled,
                    _localizationService?.Get("batchCancelledErr") ?? "Operation cancelled.");
            }

            if (_options.IsUacDenied)
            {
                string denied = _localizationService?.Get("mockUacDeniedLog")
                    ?? "[ERROR] UAC denied (simulated); no command was executed.";
                OutputReceived?.Invoke(denied);
                return new ScriptExecutionResult(
                    false,
                    1223,
                    denied,
                    _localizationService?.Get("mockUacDeniedErr") ?? "UAC denied (simulated).");
            }

            if (_options.IsError)
            {
                string error = _localizationService?.Format("mockFailedLogFormat", operation)
                    ?? $"[ERROR] Simulated failure while running {operation}.";
                OutputReceived?.Invoke(error);
                return new ScriptExecutionResult(false, 1, error, error);
            }

            if (_options.IsEmpty)
            {
                return new ScriptExecutionResult(true, 0, string.Empty, string.Empty);
            }

            string output = _localizationService?.Format("mockOutputDoneFormat", operation)
                ?? $"[MOCK] {operation} completed without running real commands.";
            OutputReceived?.Invoke(output);
            OutputReceived?.Invoke(_localizationService?.Get("mockSimDoneLog") ?? "[OK] Simulation completed.");
            return new ScriptExecutionResult(true, 0, output, string.Empty);
        }
    }
}
