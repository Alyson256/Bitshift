using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Bitshift.Services.Native
{
    [SupportedOSPlatform("windows")]
    internal static partial class NativeMethods
    {
        [LibraryImport("user32.dll")]
        internal static partial IntPtr GetForegroundWindow();

        [LibraryImport("user32.dll", SetLastError = true)]
        internal static partial uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [LibraryImport("dwmapi.dll")]
        internal static partial int DwmGetColorizationColor(
            out uint pcrColorization,
            [MarshalAs(UnmanagedType.Bool)] out bool pfOpaqueBlend);
    }
}
