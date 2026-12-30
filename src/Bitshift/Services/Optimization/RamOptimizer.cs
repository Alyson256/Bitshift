using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;
using Bitshift.Services.Native;

namespace Bitshift.Services.Optimization
{
    internal interface IRamOptimizer
    {
        Task<RamOptimizationResult> OptimizeDetailedAsync();
    }

    /// <summary>
    /// Anti-cheat safe RAM optimizer: trims accessible background working sets using minimum
    /// OpenProcess rights (never PROCESS_ALL_ACCESS), excludes critical OS/audio/compositor/foreground
    /// processes, and purges the Windows Standby List and System File Cache when elevated.
    /// </summary>
    [SupportedOSPlatform("windows")]
    internal sealed class RamOptimizer : IRamOptimizer
    {
        private const string SeProfileSingleProcessPrivilege = "SeProfileSingleProcessPrivilege";
        private const string SeIncreaseQuotaPrivilege = "SeIncreaseQuotaPrivilege";

        private static readonly HashSet<string> ExcludedProcessNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "System", "Idle", "Registry", "Memory Compression", "smss", "csrss", "wininit",
            "services", "lsass", "winlogon", "dwm", "audiodg", "explorer", "svchost", "MsMpEng",
            "vgc", "vgtray", "EasyAntiCheat", "EasyAntiCheat_EOS", "BEService", "BEDaisy",
            "FACEITClient", "FACEITService", "RiotClientServices", "PnkBstrA", "PnkBstrB"
        };

        private readonly ILocalizationService? _localizationService;

        public RamOptimizer(ILocalizationService? localizationService = null)
        {
            _localizationService = localizationService;
        }

        public Task<RamOptimizationResult> OptimizeDetailedAsync()
        {
            return Task.Run(() =>
            {
                try
                {
                    ulong availBefore = ReadAvailablePhysicalBytes();
                    long workingSetBefore = Environment.WorkingSet;

                    // 1. Compact managed heap and trim background working sets BEFORE Standby purge
                    CompactManagedHeap();
                    int trimmed = TrimAccessibleProcessWorkingSets();

                    // 2. Purge Windows Standby List and System File Cache (Admin only)
                    bool systemCacheCleared = TryPurgeSystemMemoryCache();

                    ulong availAfter = ReadAvailablePhysicalBytes();
                    long workingSetAfter = Environment.WorkingSet;

                    double processFreedMb = workingSetBefore > workingSetAfter
                        ? (workingSetBefore - workingSetAfter) / 1024.0 / 1024.0
                        : 0.0;
                    double systemFreedMb = availAfter > availBefore
                        ? (availAfter - availBefore) / 1024.0 / 1024.0
                        : 0.0;

                    double freedMb = Math.Round(Math.Max(systemFreedMb, processFreedMb), 1);
                    string timestamp = DateTime.Now.ToString("HH:mm:ss", CultureInfo.CurrentCulture);
                    string statusMsg = BuildStatusMessage(systemCacheCleared, timestamp, freedMb, trimmed);

                    return new RamOptimizationResult
                    {
                        Success = systemCacheCleared || trimmed > 0,
                        FreedMb = freedMb,
                        TrimmedProcesses = trimmed,
                        SystemCacheCleared = systemCacheCleared,
                        Message = statusMsg,
                        Timestamp = timestamp
                    };
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[RamOptimizer] OptimizeDetailedAsync failed: {ex.Message}");
                    return new RamOptimizationResult
                    {
                        Success = false,
                        Timestamp = DateTime.Now.ToString("HH:mm:ss", CultureInfo.CurrentCulture)
                    };
                }
            });
        }

        private string BuildStatusMessage(bool systemCacheCleared, string timestamp, double freedMb, int trimmed)
        {
            string processUnit = _localizationService?.Get(trimmed == 1 ? "boostProcessSingular" : "boostProcessPlural")
                ?? (trimmed == 1 ? "process" : "processes");

            return systemCacheCleared
                ? (_localizationService?.Format("boostRamResultFormat", timestamp, freedMb, trimmed, processUnit)
                    ?? $"System RAM cache cleared ({timestamp}): {freedMb:F1} MB freed ({trimmed} {processUnit}).")
                : (_localizationService?.Format("boostRamPartialResultFormat", timestamp, freedMb, trimmed, processUnit)
                    ?? $"User working sets trimmed ({timestamp}): {freedMb:F1} MB freed ({trimmed} {processUnit}). Run as Admin to clear global Standby cache.");
        }

        private static void CompactManagedHeap()
        {
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
            GC.WaitForPendingFinalizers();
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
        }

        private static bool TryPurgeSystemMemoryCache()
        {
            bool standbyPurged = false;

            using var profilePriv = ProcessPrivilege.Acquire(SeProfileSingleProcessPrivilege);
            using var quotaPriv = ProcessPrivilege.Acquire(SeIncreaseQuotaPrivilege);

            if (profilePriv.IsEnabled)
            {
                int flushModified = NativeMethods.MemoryFlushModifiedList;
                _ = NativeMethods.NtSetSystemInformation(NativeMethods.SystemMemoryListInformation, ref flushModified, sizeof(int));

                int purgeStandby = NativeMethods.MemoryPurgeStandbyList;
                if (NativeMethods.NtSetSystemInformation(NativeMethods.SystemMemoryListInformation, ref purgeStandby, sizeof(int)) == 0)
                {
                    standbyPurged = true;
                }

                int purgeLow = NativeMethods.MemoryPurgeLowPriorityStandbyList;
                if (NativeMethods.NtSetSystemInformation(NativeMethods.SystemMemoryListInformation, ref purgeLow, sizeof(int)) == 0)
                {
                    standbyPurged = true;
                }
            }

            if (quotaPriv.IsEnabled)
            {
                _ = NativeMethods.SetSystemFileCacheSize(new IntPtr(-1), new IntPtr(-1), 0);
            }

            return standbyPurged;
        }

        private static int TrimAccessibleProcessWorkingSets()
        {
            int trimmed = 0;
            uint foregroundPid = GetForegroundProcessId();
            int currentPid = Environment.ProcessId;

            foreach (Process proc in Process.GetProcesses())
            {
                IntPtr hProc = IntPtr.Zero;
                try
                {
                    int pid = proc.Id;
                    if (pid <= 4) continue;
                    if (foregroundPid != 0 && pid == (int)foregroundPid && pid != currentPid) continue;
                    if (ExcludedProcessNames.Contains(proc.ProcessName)) continue;

                    hProc = NativeMethods.OpenProcess(
                        NativeMethods.ProcessSetQuota | NativeMethods.ProcessQueryLimitedInformation,
                        false,
                        pid);
                    if (hProc == IntPtr.Zero) continue;

                    if (NativeMethods.EmptyWorkingSet(hProc) != 0)
                    {
                        trimmed++;
                    }
                }
                catch
                {
                    // Protected system or anti-cheat processes deny handle access; skip safely
                }
                finally
                {
                    if (hProc != IntPtr.Zero)
                    {
                        NativeMethods.CloseHandle(hProc);
                    }
                    proc.Dispose();
                }
            }

            return trimmed;
        }

        private static uint GetForegroundProcessId()
        {
            try
            {
                IntPtr fgHwnd = NativeMethods.GetForegroundWindow();
                if (fgHwnd != IntPtr.Zero)
                {
                    _ = NativeMethods.GetWindowThreadProcessId(fgHwnd, out uint pid);
                    return pid;
                }
            }
            catch
            {
            }

            return 0;
        }

        private static ulong ReadAvailablePhysicalBytes()
        {
            var status = new MEMORYSTATUSEX
            {
                dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>()
            };
            return NativeMethods.GlobalMemoryStatusEx(ref status) ? status.ullAvailPhys : 0;
        }
    }
}
