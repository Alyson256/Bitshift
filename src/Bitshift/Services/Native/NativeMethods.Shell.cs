using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Bitshift.Services.Native
{
    [SupportedOSPlatform("windows")]
    internal static partial class NativeMethods
    {
        internal const uint FoDelete = 0x0003;
        internal const ushort FofSilent = 0x0004;
        internal const ushort FofNoConfirmation = 0x0010;
        internal const ushort FofAllowUndo = 0x0040;
        internal const ushort FofNoErrorUi = 0x0400;

        internal const uint SherbNoConfirmation = 0x00000001;
        internal const uint SherbNoProgressUi = 0x00000002;
        internal const uint SherbNoSound = 0x00000004;

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        internal static extern int SHFileOperationW(ref SHFILEOPSTRUCTW lpFileOp);

        [LibraryImport("shell32.dll", StringMarshalling = StringMarshalling.Utf16)]
        internal static partial int SHQueryRecycleBinW(string? pszRootPath, ref SHQUERYRBINFO pSHQueryRBInfo);

        [LibraryImport("shell32.dll", StringMarshalling = StringMarshalling.Utf16)]
        internal static partial int SHEmptyRecycleBinW(IntPtr hwnd, string? pszRootPath, uint dwFlags);
    }
}
