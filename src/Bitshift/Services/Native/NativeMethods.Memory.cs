using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Bitshift.Services.Native
{
    [SupportedOSPlatform("windows")]
    internal static partial class NativeMethods
    {
        internal const int SystemMemoryListInformation = 80;
        internal const int MemoryFlushModifiedList = 3;
        internal const int MemoryPurgeStandbyList = 4;
        internal const int MemoryPurgeLowPriorityStandbyList = 5;

        internal const uint ProcessSetQuota = 0x0100;
        internal const uint ProcessQueryLimitedInformation = 0x1000;

        [LibraryImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static partial bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static partial bool GetSystemTimes(out long lpIdleTime, out long lpKernelTime, out long lpUserTime);

        [LibraryImport("psapi.dll", SetLastError = true)]
        internal static partial int EmptyWorkingSet(IntPtr hwProc);

        [LibraryImport("ntdll.dll")]
        internal static partial int NtSetSystemInformation(
            int systemInformationClass,
            ref int systemInformation,
            int systemInformationLength);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static partial bool SetSystemFileCacheSize(
            IntPtr minimumFileCacheSize,
            IntPtr maximumFileCacheSize,
            uint flags);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        internal static partial IntPtr OpenProcess(
            uint desiredAccess,
            [MarshalAs(UnmanagedType.Bool)] bool inheritHandle,
            int processId);

        [LibraryImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static partial bool CloseHandle(IntPtr hObject);
    }
}
