using System;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    public sealed class SystemOperationCoordinator : ISystemOperationCoordinator, IDisposable
    {
        private readonly SemaphoreSlim _gate = new(1, 1);
        private readonly object _stateLock = new();
        private bool _isBusy;
        private string? _activeOperationName;
        private bool _disposed;

        public bool IsBusy
        {
            get
            {
                lock (_stateLock) return _isBusy;
            }
        }

        public string? ActiveOperationName
        {
            get
            {
                lock (_stateLock) return _activeOperationName;
            }
        }

        public event Action<bool>? BusyStateChanged;

        public Task<IDisposable?> TryAcquireAsync(string operationName, CancellationToken cancellationToken = default)
        {
            if (_disposed || cancellationToken.IsCancellationRequested)
            {
                return Task.FromResult<IDisposable?>(null);
            }

            if (!_gate.Wait(0, CancellationToken.None))
            {
                return Task.FromResult<IDisposable?>(null);
            }

            lock (_stateLock)
            {
                _isBusy = true;
                _activeOperationName = operationName;
            }

            BusyStateChanged?.Invoke(true);
            return Task.FromResult<IDisposable?>(new Lease(this));
        }

        private void Release()
        {
            lock (_stateLock)
            {
                _isBusy = false;
                _activeOperationName = null;
            }

            try
            {
                _gate.Release();
            }
            catch (ObjectDisposedException)
            {
            }

            BusyStateChanged?.Invoke(false);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _gate.Dispose();
        }

        private sealed class Lease : IDisposable
        {
            private SystemOperationCoordinator? _owner;

            public Lease(SystemOperationCoordinator owner) => _owner = owner;

            public void Dispose()
            {
                SystemOperationCoordinator? owner = Interlocked.Exchange(ref _owner, null);
                owner?.Release();
            }
        }
    }
}
