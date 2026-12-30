using System;
using System.Management;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services.Optimization
{
    internal interface IWindowsServiceController
    {
        bool IsRunning(string serviceName);
        Task StopAsync(string serviceName, CancellationToken cancellationToken = default);
        Task StartAsync(string serviceName, CancellationToken cancellationToken = default);
    }

    [SupportedOSPlatform("windows")]
    internal sealed class WindowsServiceController : IWindowsServiceController
    {
        private readonly IBatchExecutionService _batchService;

        public WindowsServiceController(IBatchExecutionService batchService)
        {
            _batchService = batchService;
        }

        public bool IsRunning(string serviceName)
        {
            if (string.IsNullOrWhiteSpace(serviceName)) return false;

            string escaped = serviceName.Replace("'", "''", StringComparison.Ordinal);
            try
            {
                using var searcher = new ManagementObjectSearcher(
                    $"SELECT State FROM Win32_Service WHERE Name = '{escaped}'");
                using ManagementObjectCollection results = searcher.Get();
                foreach (ManagementBaseObject obj in results)
                {
                    using (obj)
                    {
                        string? state = obj["State"]?.ToString();
                        return string.Equals(state, "Running", StringComparison.OrdinalIgnoreCase);
                    }
                }
            }
            catch
            {
                // Ignore WMI failure and avoid forcibly restarting unknown service states
            }

            return false;
        }

        public Task StopAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            return _batchService.ExecuteCommandAsync(
                "net",
                $"stop {serviceName}",
                broadcastOutput: false,
                cancellationToken: cancellationToken);
        }

        public Task StartAsync(string serviceName, CancellationToken cancellationToken = default)
        {
            return _batchService.ExecuteCommandAsync(
                "net",
                $"start {serviceName}",
                broadcastOutput: false,
                cancellationToken: cancellationToken);
        }
    }
}
