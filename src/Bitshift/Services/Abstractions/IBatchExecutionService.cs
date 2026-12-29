using System;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;

namespace Bitshift.Services.Abstractions
{
    public interface IBatchExecutionService
    {
        event Action<string>? OutputReceived;
        Task<ScriptExecutionResult> ExecuteScriptAsync(string scriptRelativeName, string? arguments = null, CancellationToken cancellationToken = default);
        Task<ScriptExecutionResult> ExecuteCommandAsync(string command, string? arguments = null, bool runAsAdmin = false, CancellationToken cancellationToken = default, bool broadcastOutput = true);
        Task<ScriptExecutionResult> ExecutePowerShellAsync(string powerShellScript, bool runAsAdmin = false, CancellationToken cancellationToken = default, bool broadcastOutput = true);
        string GetScriptsDirectory();
        bool IsAdministrator();
    }
}
