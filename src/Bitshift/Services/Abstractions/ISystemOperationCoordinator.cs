using System;
using System.Threading;
using System.Threading.Tasks;

namespace Bitshift.Services.Abstractions
{
    /// <summary>
    /// Coordinates mutually exclusive system-modifying operations across ViewModels
    /// (PC Boost cleaner/power and System Tweaks) and exposes busy state for safe shutdown guards.
    /// </summary>
    public interface ISystemOperationCoordinator
    {
        bool IsBusy { get; }
        string? ActiveOperationName { get; }
        event Action<bool>? BusyStateChanged;

        Task<IDisposable?> TryAcquireAsync(string operationName, CancellationToken cancellationToken = default);
    }
}
