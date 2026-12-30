using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Bitshift.ViewModels.Shared
{
    /// <summary>
    /// Encapsulates cancellable PeriodicTimer polling tied to window/tab visibility.
    /// </summary>
    internal sealed class TelemetryPollingScope : IDisposable
    {
        private readonly CancellationTokenSource _lifetimeCts = new();
        private CancellationTokenSource? _loopCts;
        private bool _disposed;

        public bool IsRunning => _loopCts != null && !_loopCts.IsCancellationRequested;

        public void Start(
            TimeSpan interval,
            Func<CancellationToken, Task> onTickAsync,
            Action<Exception>? onError = null)
        {
            Stop();
            if (_disposed) return;

            _loopCts = CancellationTokenSource.CreateLinkedTokenSource(_lifetimeCts.Token);
            CancellationToken token = _loopCts.Token;
            _ = RunLoopAsync(interval, onTickAsync, onError, token);
        }

        public void Stop()
        {
            if (_loopCts == null) return;
            _loopCts.Cancel();
            _loopCts.Dispose();
            _loopCts = null;
        }

        private static async Task RunLoopAsync(
            TimeSpan interval,
            Func<CancellationToken, Task> onTickAsync,
            Action<Exception>? onError,
            CancellationToken token)
        {
            try
            {
                using var timer = new PeriodicTimer(interval);
                while (await timer.WaitForNextTickAsync(token))
                {
                    if (token.IsCancellationRequested) break;
                    await onTickAsync(token);
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[TelemetryPollingScope] Loop stopped due to error: {ex.Message}");
                onError?.Invoke(ex);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Stop();
            _lifetimeCts.Cancel();
            _lifetimeCts.Dispose();
        }
    }
}
