using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Bitshift.Services.Native;

namespace Bitshift.Services.Optimization
{
    /// <summary>
    /// Scoped Win32 process token privilege guard. Enables a named privilege on acquisition
    /// and automatically disables it on Dispose so elevated privileges are never left active.
    /// </summary>
    [SupportedOSPlatform("windows")]
    internal sealed class ProcessPrivilege : IDisposable
    {
        private readonly string _privilegeName;
        private bool _disposed;

        public bool IsEnabled { get; }

        private ProcessPrivilege(string privilegeName, bool isEnabled)
        {
            _privilegeName = privilegeName;
            IsEnabled = isEnabled;
        }

        public static ProcessPrivilege Acquire(string privilegeName)
        {
            bool enabled = TrySetPrivilege(privilegeName, enable: true);
            return new ProcessPrivilege(privilegeName, enabled);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            if (IsEnabled)
            {
                _ = TrySetPrivilege(_privilegeName, enable: false);
            }
        }

        private static bool TrySetPrivilege(string privilegeName, bool enable)
        {
            IntPtr tokenHandle = IntPtr.Zero;
            try
            {
                using Process current = Process.GetCurrentProcess();
                if (!NativeMethods.OpenProcessToken(
                        current.Handle,
                        NativeMethods.TokenAdjustPrivileges | NativeMethods.TokenQuery,
                        out tokenHandle))
                {
                    return false;
                }

                if (!NativeMethods.LookupPrivilegeValueW(null, privilegeName, out LUID luid))
                {
                    return false;
                }

                var tp = new TOKEN_PRIVILEGES
                {
                    PrivilegeCount = 1,
                    Luid = luid,
                    Attributes = enable ? NativeMethods.SePrivilegeEnabled : NativeMethods.SePrivilegeDisabled
                };

                if (!NativeMethods.AdjustTokenPrivileges(tokenHandle, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero))
                {
                    return false;
                }

                return Marshal.GetLastWin32Error() == 0;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (tokenHandle != IntPtr.Zero)
                {
                    NativeMethods.CloseHandle(tokenHandle);
                }
            }
        }
    }
}
