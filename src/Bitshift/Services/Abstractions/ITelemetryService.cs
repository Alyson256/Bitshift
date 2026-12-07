using System;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;

namespace Bitshift.Services.Abstractions
{
    public interface ITelemetryService
    {
        Task<TelemetrySnapshot> GetSnapshotAsync();
        
        // Subscribes a callback to receive continuous telemetry updates
        void StartMonitoring(Action<TelemetrySnapshot> onSnapshotUpdated, CancellationToken token);
    }
}
