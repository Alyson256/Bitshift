using System;

namespace Bitshift.Services
{
    public interface ILocalDevBridgeServer : IDisposable
    {
        bool IsRunning { get; }
        int Port { get; }
        void Start(int port = 38742);
        void Stop();
    }
}
