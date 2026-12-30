using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    public class OptimizationService : IOptimizationService
    {
        private const string EcoPlanGuid = "a1841308-3541-4fab-bc81-f71556f20b4a";
        private const string BalancedPlanGuid = "381b4222-f694-41f0-9685-ff5bb260df2e";
        private const string HighPerfPlanGuid = "8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c";
        private const string UltimatePerfPlanGuid = "e9a42b02-d5df-448d-aa00-03f14749eb61";

        // Strictly limited to temporary / incomplete browser download artifacts (never .bak/.old/.log/.dmp)
        private static readonly HashSet<string> SafeDownloadTempExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".crdownload", ".opdownload", ".part", ".tmp", ".temp"
        };

        private static readonly HashSet<string> ProtectedTempFolderNames = new(StringComparer.OrdinalIgnoreCase)
        {
            ".net", "Bitshift"
        };

        // Never trim critical OS compositor/audio processes or kernel anti-cheat clients
        private static readonly HashSet<string> ExcludedTrimProcessNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "System", "Idle", "Registry", "Memory Compression", "smss", "csrss", "wininit",
            "services", "lsass", "winlogon", "dwm", "audiodg", "explorer", "svchost", "MsMpEng",
            "vgc", "vgtray", "EasyAntiCheat", "EasyAntiCheat_EOS", "BEService", "BEDaisy",
            "FACEITClient", "FACEITService", "RiotClientServices", "PnkBstrA", "PnkBstrB"
        };

        private static readonly Regex GuidRegex = new(
            @"[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}",
            RegexOptions.Compiled);

        private readonly IBatchExecutionService _batchService;
        private readonly ILocalizationService? _localizationService;

        private const int SystemMemoryListInformation = 80;
        private const int MemoryFlushModifiedList = 3;
        private const int MemoryPurgeStandbyList = 4;
        private const int MemoryPurgeLowPriorityStandbyList = 5;
        private const uint TokenAdjustPrivileges = 0x0020;
        private const uint TokenQuery = 0x0008;
        private const uint SePrivilegeEnabled = 0x00000002;
        private const uint SePrivilegeDisabled = 0x00000000;
        private const uint ProcessSetQuota = 0x0100;
        private const uint ProcessQueryLimitedInformation = 0x1000;

        private const uint FoDelete = 0x0003;
        private const ushort FofSilent = 0x0004;
        private const ushort FofNoConfirmation = 0x0010;
        private const ushort FofAllowUndo = 0x0040;
        private const ushort FofNoErrorUi = 0x0400;

        private const uint SherbNoConfirmation = 0x00000001;
        private const uint SherbNoProgressUi = 0x00000002;
        private const uint SherbNoSound = 0x00000004;

        [StructLayout(LayoutKind.Sequential)]
        private struct LUID
        {
            public uint LowPart;
            public int HighPart;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct TOKEN_PRIVILEGES
        {
            public uint PrivilegeCount;
            public LUID Luid;
            public uint Attributes;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SHFILEOPSTRUCTW
        {
            public IntPtr hwnd;
            public uint wFunc;
            public string pFrom;
            public string? pTo;
            public ushort fFlags;
            [MarshalAs(UnmanagedType.Bool)]
            public bool fAnyOperationsAborted;
            public IntPtr hNameMappings;
            public string? lpszProgressTitle;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SHQUERYRBINFO
        {
            public uint cbSize;
            public long i64Size;
            public long i64NumItems;
        }

        [DllImport("psapi.dll", SetLastError = true)]
        private static extern int EmptyWorkingSet(IntPtr hwProc);

        [DllImport("ntdll.dll")]
        private static extern int NtSetSystemInformation(
            int systemInformationClass,
            ref int systemInformation,
            int systemInformationLength);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint desiredAccess, [MarshalAs(UnmanagedType.Bool)] bool inheritHandle, int processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetSystemFileCacheSize(
            IntPtr minimumFileCacheSize,
            IntPtr maximumFileCacheSize,
            uint flags);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CloseHandle(IntPtr hObject);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool OpenProcessToken(
            IntPtr processHandle,
            uint desiredAccess,
            out IntPtr tokenHandle);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool LookupPrivilegeValueW(
            string? lpSystemName,
            string lpName,
            out LUID lpLuid);

        [DllImport("advapi32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool AdjustTokenPrivileges(
            IntPtr tokenHandle,
            [MarshalAs(UnmanagedType.Bool)] bool disableAllPrivileges,
            ref TOKEN_PRIVILEGES newState,
            uint bufferLength,
            IntPtr previousState,
            IntPtr returnLength);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHFileOperationW(ref SHFILEOPSTRUCTW lpFileOp);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHQueryRecycleBinW(string? pszRootPath, ref SHQUERYRBINFO pSHQueryRBInfo);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHEmptyRecycleBinW(IntPtr hwnd, string? pszRootPath, uint dwFlags);

        public OptimizationService(IBatchExecutionService batchService, ILocalizationService? localizationService = null)
        {
            _batchService = batchService;
            _localizationService = localizationService;
        }

        public async Task<bool> OptimizeRamAsync()
        {
            var result = await OptimizeRamDetailedAsync();
            return result.Success;
        }

        public async Task<RamOptimizationResult> OptimizeRamDetailedAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    ulong availBefore = ReadAvailablePhysicalBytes();
                    long workingSetBefore = Environment.WorkingSet;

                    // 1. Compact managed heap and safely trim non-critical background working sets first
                    GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
                    GC.WaitForPendingFinalizers();
                    GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);

                    int trimmed = TrimAccessibleProcessWorkingSets();

                    // 2. Purge Windows Standby List and System File Cache AFTER trimming working sets
                    //    so trimmed pages are also released from the Standby list (requires Admin)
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

                    string processUnit = _localizationService?.Get(trimmed == 1 ? "boostProcessSingular" : "boostProcessPlural")
                        ?? (trimmed == 1 ? "process" : "processes");

                    string statusMsg = systemCacheCleared
                        ? (_localizationService?.Format("boostRamResultFormat", timestamp, freedMb, trimmed, processUnit)
                            ?? $"System RAM cache cleared ({timestamp}): {freedMb:F1} MB freed ({trimmed} {processUnit}).")
                        : (_localizationService?.Format("boostRamPartialResultFormat", timestamp, freedMb, trimmed, processUnit)
                            ?? $"User working sets trimmed ({timestamp}): {freedMb:F1} MB freed ({trimmed} {processUnit}). Run as Admin to clear global Standby cache.");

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
                    Debug.WriteLine($"[OptimizationService] OptimizeRamDetailedAsync failed: {ex.Message}");
                    return new RamOptimizationResult
                    {
                        Success = false,
                        Timestamp = DateTime.Now.ToString("HH:mm:ss", CultureInfo.CurrentCulture)
                    };
                }
            });
        }

        public async Task<Dictionary<string, double>> ScanCleanerCategoriesAsync(
            int unusedDaysThreshold = 30,
            CancellationToken cancellationToken = default)
        {
            int clampedDays = Math.Clamp(unusedDaysThreshold, 7, 120);

            return await Task.Run(() =>
            {
                var results = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
                {
                    ["win_cache"] = 0,
                    ["temp_files"] = 0,
                    ["update_cache"] = 0,
                    ["old_logs"] = 0,
                    ["unused_files"] = 0,
                    ["recycle_bin"] = 0
                };

                try
                {
                    results["win_cache"] = BytesToMb(CalculateTargetBytes("win_cache", clampedDays, cancellationToken));
                    results["temp_files"] = BytesToMb(CalculateTargetBytes("temp_files", clampedDays, cancellationToken));
                    results["update_cache"] = BytesToMb(CalculateTargetBytes("update_cache", clampedDays, cancellationToken));
                    results["old_logs"] = BytesToMb(CalculateTargetBytes("old_logs", clampedDays, cancellationToken));
                    results["unused_files"] = BytesToMb(CalculateTargetBytes("unused_files", clampedDays, cancellationToken));
                    results["recycle_bin"] = BytesToMb(QueryRecycleBinSizeBytes());
                }
                catch (OperationCanceledException)
                {
                    // Cancelled cleanly
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[OptimizationService] ScanCleanerCategoriesAsync error: {ex.Message}");
                }

                return results;
            }, cancellationToken);
        }

        public async Task<CleanerExecutionResult> CleanSelectedCategoriesAsync(
            IReadOnlyCollection<string> categories,
            int unusedDaysThreshold = 30,
            CancellationToken cancellationToken = default)
        {
            int clampedDays = Math.Clamp(unusedDaysThreshold, 7, 120);
            var selected = new HashSet<string>(categories ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);

            long freedBytes = 0;
            int deletedCount = 0;
            bool requiresAdminSkipped = false;

            bool wantsUpdateCache = selected.Contains("update_cache");
            bool isAdmin = _batchService.IsAdministrator();
            bool canCleanUpdateCache = wantsUpdateCache && isAdmin;

            if (wantsUpdateCache && !isAdmin)
            {
                requiresAdminSkipped = true;
                selected.Remove("update_cache");
            }

            bool wuauservWasRunning = false;
            bool bitsWasRunning = false;

            try
            {
                if (canCleanUpdateCache)
                {
                    wuauservWasRunning = IsWindowsServiceRunning("wuauserv");
                    bitsWasRunning = IsWindowsServiceRunning("bits");

                    if (wuauservWasRunning)
                    {
                        await _batchService.ExecuteCommandAsync("net", "stop wuauserv", cancellationToken: cancellationToken, broadcastOutput: false);
                    }
                    if (bitsWasRunning)
                    {
                        await _batchService.ExecuteCommandAsync("net", "stop bits", cancellationToken: cancellationToken, broadcastOutput: false);
                    }
                }

                await Task.Run(() =>
                {
                    foreach (string category in selected)
                    {
                        if (cancellationToken.IsCancellationRequested) break;

                        if (string.Equals(category, "recycle_bin", StringComparison.OrdinalIgnoreCase))
                        {
                            var (rbBytes, rbItems) = EmptyRecycleBinSafe();
                            freedBytes += rbBytes;
                            deletedCount += rbItems;
                            continue;
                        }

                        var (bytes, files) = CleanCategoryInternal(category, clampedDays, cancellationToken);
                        freedBytes += bytes;
                        deletedCount += files;
                    }
                }, cancellationToken);
            }
            finally
            {
                if (canCleanUpdateCache)
                {
                    if (wuauservWasRunning)
                    {
                        await _batchService.ExecuteCommandAsync("net", "start wuauserv", cancellationToken: CancellationToken.None, broadcastOutput: false);
                    }
                    if (bitsWasRunning)
                    {
                        await _batchService.ExecuteCommandAsync("net", "start bits", cancellationToken: CancellationToken.None, broadcastOutput: false);
                    }
                }
            }

            var updatedScan = await ScanCleanerCategoriesAsync(clampedDays, cancellationToken);

            return new CleanerExecutionResult
            {
                Success = !requiresAdminSkipped || selected.Count > 0,
                FreedMb = BytesToMb(freedBytes),
                DeletedFilesCount = deletedCount,
                ScannedSizesMb = updatedScan,
                RequiresAdminSkipped = requiresAdminSkipped,
                Timestamp = DateTime.Now.ToString("HH:mm:ss", CultureInfo.CurrentCulture)
            };
        }

        public async Task<PowerProfileExecutionResult> ApplyPowerProfileAsync(
            string profileId,
            string? requestedGuid = null,
            CancellationToken cancellationToken = default)
        {
            string normalizedProfile = string.IsNullOrWhiteSpace(profileId)
                ? "balanced"
                : profileId.Trim().ToLowerInvariant();

            string targetGuid = normalizedProfile switch
            {
                "eco" => EcoPlanGuid,
                "balanced" => BalancedPlanGuid,
                "performance" => HighPerfPlanGuid,
                _ => BalancedPlanGuid
            };

            if (!string.IsNullOrWhiteSpace(requestedGuid) && Guid.TryParse(requestedGuid, out Guid parsed))
            {
                targetGuid = parsed.ToString("D");
            }

            var res = await _batchService.ExecuteCommandAsync("powercfg", $"/setactive {targetGuid}", cancellationToken: cancellationToken, broadcastOutput: false);
            if (!res.Success)
            {
                // Duplicate using the exact destination GUID so repeated clicks NEVER accumulate orphaned schemes
                await _batchService.ExecuteCommandAsync("powercfg", $"-duplicatescheme {targetGuid} {targetGuid}", cancellationToken: cancellationToken, broadcastOutput: false);
                res = await _batchService.ExecuteCommandAsync("powercfg", $"/setactive {targetGuid}", cancellationToken: cancellationToken, broadcastOutput: false);

                if (!res.Success && normalizedProfile == "performance")
                {
                    await _batchService.ExecuteCommandAsync("powercfg", $"-duplicatescheme {UltimatePerfPlanGuid} {UltimatePerfPlanGuid}", cancellationToken: cancellationToken, broadcastOutput: false);
                    var ultRes = await _batchService.ExecuteCommandAsync("powercfg", $"/setactive {UltimatePerfPlanGuid}", cancellationToken: cancellationToken, broadcastOutput: false);
                    if (ultRes.Success)
                    {
                        targetGuid = UltimatePerfPlanGuid;
                        res = ultRes;
                    }
                }
            }

            return new PowerProfileExecutionResult
            {
                Success = res.Success,
                Profile = normalizedProfile,
                ActiveGuid = targetGuid,
                Message = res.Success
                    ? (_localizationService?.Format("boostPowerAppliedFormat", targetGuid) ?? $"Power plan applied ({targetGuid}).")
                    : (string.IsNullOrWhiteSpace(res.Error) ? res.Output : res.Error)
            };
        }

        public async Task<string> DetectActivePowerProfileAsync(CancellationToken cancellationToken = default)
        {
            var res = await _batchService.ExecuteCommandAsync("powercfg", "/getactivescheme", cancellationToken: cancellationToken, broadcastOutput: false);
            if (!res.Success || string.IsNullOrWhiteSpace(res.Output))
            {
                return "balanced";
            }

            Match match = GuidRegex.Match(res.Output);
            if (!match.Success) return "balanced";

            string guid = match.Value.ToLowerInvariant();
            return guid switch
            {
                EcoPlanGuid => "eco",
                HighPerfPlanGuid or UltimatePerfPlanGuid => "performance",
                _ => "balanced"
            };
        }

        private static IEnumerable<(string DirectoryPath, Func<FileInfo, bool>? Predicate, bool Recursive, bool SendToRecycleBin)> GetCategoryTargets(
            string category,
            int unusedDaysThreshold)
        {
            string windowsDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            DateTime cutoffUtc = DateTime.UtcNow.AddDays(-unusedDaysThreshold);
            DateTime logsCutoffUtc = DateTime.UtcNow.AddDays(-7);

            return category.ToLowerInvariant() switch
            {
                "win_cache" => new (string, Func<FileInfo, bool>?, bool, bool)[]
                {
                    (Path.Combine(localAppData, "D3DSCache"), null, true, false),
                    (Path.Combine(localAppData, "Microsoft", "Windows", "Explorer"),
                        f => f.Name.StartsWith("thumbcache_", StringComparison.OrdinalIgnoreCase) ||
                             f.Name.StartsWith("iconcache_", StringComparison.OrdinalIgnoreCase),
                        false,
                        false)
                },
                "temp_files" => new (string, Func<FileInfo, bool>?, bool, bool)[]
                {
                    (Path.GetTempPath(), null, true, false),
                    (Path.Combine(windowsDir, "Temp"), null, true, false)
                },
                "update_cache" => new (string, Func<FileInfo, bool>?, bool, bool)[]
                {
                    (Path.Combine(windowsDir, "SoftwareDistribution", "Download"), null, true, false)
                },
                "old_logs" => new (string, Func<FileInfo, bool>?, bool, bool)[]
                {
                    (Path.Combine(windowsDir, "Logs"),
                        f => f.Extension.Equals(".log", StringComparison.OrdinalIgnoreCase) &&
                             f.LastWriteTimeUtc < logsCutoffUtc,
                        true,
                        false),
                    (Path.Combine(localAppData, "CrashDumps"), null, true, false),
                    (Path.Combine(programData, "Microsoft", "Windows", "WER"), null, true, false)
                },
                // Opt-in category: only targets incomplete/temp download artifacts using local CreationTimeUtc
                // and sends removed files to the Windows Recycle Bin instead of permanent deletion.
                "unused_files" => new (string, Func<FileInfo, bool>?, bool, bool)[]
                {
                    (Path.Combine(userProfile, "Downloads"),
                        f => SafeDownloadTempExtensions.Contains(f.Extension) &&
                             f.CreationTimeUtc < cutoffUtc &&
                             f.LastWriteTimeUtc < cutoffUtc,
                        false,
                        true)
                },
                _ => Array.Empty<(string, Func<FileInfo, bool>?, bool, bool)>()
            };
        }

        private static long CalculateTargetBytes(string category, int unusedDaysThreshold, CancellationToken ct)
        {
            long total = 0;
            foreach (var (dirPath, predicate, recursive, _) in GetCategoryTargets(category, unusedDaysThreshold))
            {
                if (ct.IsCancellationRequested || string.IsNullOrWhiteSpace(dirPath) || !Directory.Exists(dirPath))
                {
                    continue;
                }

                total += EnumerateFilesSafe(dirPath, recursive, ct)
                    .Where(f => predicate == null || predicate(f))
                    .Sum(f =>
                    {
                        try { return f.Length; } catch { return 0L; }
                    });
            }
            return total;
        }

        private static (long FreedBytes, int DeletedFiles) CleanCategoryInternal(
            string category,
            int unusedDaysThreshold,
            CancellationToken ct)
        {
            long freedBytes = 0;
            int deletedCount = 0;

            foreach (var (dirPath, predicate, recursive, sendToRecycleBin) in GetCategoryTargets(category, unusedDaysThreshold))
            {
                if (ct.IsCancellationRequested || string.IsNullOrWhiteSpace(dirPath) || !Directory.Exists(dirPath))
                {
                    continue;
                }

                foreach (var file in EnumerateFilesSafe(dirPath, recursive, ct))
                {
                    if (ct.IsCancellationRequested) break;
                    if (predicate != null && !predicate(file)) continue;
                    if ((file.Attributes & FileAttributes.ReparsePoint) != 0) continue;

                    try
                    {
                        long len = file.Length;
                        if (sendToRecycleBin)
                        {
                            // Respect user ReadOnly flags in Downloads and always send to Recycle Bin
                            if (file.IsReadOnly) continue;
                            if (!TryMoveToRecycleBin(file.FullName)) continue;
                        }
                        else
                        {
                            file.IsReadOnly = false;
                            file.Delete();
                        }

                        freedBytes += len;
                        deletedCount++;
                    }
                    catch
                    {
                        // Locked by active Windows process — skip safely
                    }
                }

                if (recursive && predicate == null && !sendToRecycleBin)
                {
                    TryDeleteEmptySubdirectories(dirPath);
                }
            }

            return (freedBytes, deletedCount);
        }

        private static IEnumerable<FileInfo> EnumerateFilesSafe(string rootDir, bool recursive, CancellationToken ct)
        {
            // Block NTFS Junction / Symlink (ReparsePoint) on the target root or any ancestor (CWE-59)
            if (UserStorageSecurity.IsPathOrAncestorReparsePoint(rootDir))
            {
                yield break;
            }

            string normalizedTempRoot = Path.GetFullPath(Path.GetTempPath())
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string normalizedRoot = Path.GetFullPath(rootDir)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            bool isTempRoot = string.Equals(normalizedRoot, normalizedTempRoot, StringComparison.OrdinalIgnoreCase);

            var stack = new Stack<string>();
            stack.Push(rootDir);

            while (stack.Count > 0)
            {
                if (ct.IsCancellationRequested) yield break;
                string current = stack.Pop();

                if (UserStorageSecurity.IsReparsePoint(current)) continue;

                FileInfo[] files;
                try
                {
                    files = new DirectoryInfo(current).GetFiles();
                }
                catch
                {
                    continue;
                }

                foreach (var file in files)
                {
                    if ((file.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                    yield return file;
                }

                if (!recursive) continue;

                try
                {
                    bool atTempRoot = isTempRoot && string.Equals(
                        Path.GetFullPath(current).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                        normalizedTempRoot,
                        StringComparison.OrdinalIgnoreCase);

                    foreach (var subDir in new DirectoryInfo(current).GetDirectories())
                    {
                        if ((subDir.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                        if (atTempRoot && ProtectedTempFolderNames.Contains(subDir.Name)) continue;
                        stack.Push(subDir.FullName);
                    }
                }
                catch
                {
                    // Access denied on protected subdirectory
                }
            }
        }

        private static void TryDeleteEmptySubdirectories(string rootDir)
        {
            if (UserStorageSecurity.IsPathOrAncestorReparsePoint(rootDir)) return;

            string normalizedTempRoot = Path.GetFullPath(Path.GetTempPath())
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            bool isTempRoot = string.Equals(
                Path.GetFullPath(rootDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                normalizedTempRoot,
                StringComparison.OrdinalIgnoreCase);

            try
            {
                foreach (var sub in Directory.GetDirectories(rootDir))
                {
                    string name = Path.GetFileName(sub);
                    if (isTempRoot && ProtectedTempFolderNames.Contains(name)) continue;
                    if (UserStorageSecurity.IsReparsePoint(sub)) continue;

                    try
                    {
                        if (!Directory.EnumerateFileSystemEntries(sub).Any())
                        {
                            Directory.Delete(sub, false);
                        }
                    }
                    catch
                    {
                        // Directory non-empty or locked
                    }
                }
            }
            catch
            {
                // Ignore root enumeration restrictions
            }
        }

        private static bool TryMoveToRecycleBin(string filePath)
        {
            var op = new SHFILEOPSTRUCTW
            {
                hwnd = IntPtr.Zero,
                wFunc = FoDelete,
                pFrom = filePath + "\0\0",
                fFlags = (ushort)(FofAllowUndo | FofNoConfirmation | FofNoErrorUi | FofSilent)
            };

            return SHFileOperationW(ref op) == 0 && !op.fAnyOperationsAborted;
        }

        private static long QueryRecycleBinSizeBytes()
        {
            try
            {
                var info = new SHQUERYRBINFO { cbSize = (uint)Marshal.SizeOf<SHQUERYRBINFO>() };
                int hr = SHQueryRecycleBinW(null, ref info);
                return hr == 0 && info.i64Size > 0 ? info.i64Size : 0L;
            }
            catch
            {
                return 0L;
            }
        }

        private static (long FreedBytes, int DeletedItems) EmptyRecycleBinSafe()
        {
            try
            {
                var info = new SHQUERYRBINFO { cbSize = (uint)Marshal.SizeOf<SHQUERYRBINFO>() };
                long sizeBefore = 0;
                int itemsBefore = 0;
                if (SHQueryRecycleBinW(null, ref info) == 0)
                {
                    sizeBefore = Math.Max(0, info.i64Size);
                    itemsBefore = (int)Math.Clamp(info.i64NumItems, 0, int.MaxValue);
                }

                if (itemsBefore == 0 && sizeBefore == 0)
                {
                    return (0, 0);
                }

                int hr = SHEmptyRecycleBinW(IntPtr.Zero, null, SherbNoConfirmation | SherbNoProgressUi | SherbNoSound);
                return hr == 0 ? (sizeBefore, itemsBefore) : (0, 0);
            }
            catch
            {
                return (0, 0);
            }
        }

        private static bool IsWindowsServiceRunning(string serviceName)
        {
            try
            {
                using var searcher = new ManagementObjectSearcher(
                    $"SELECT State FROM Win32_Service WHERE Name = '{serviceName}'");
                using ManagementObjectCollection results = searcher.Get();
                foreach (ManagementBaseObject obj in results)
                {
                    using (obj)
                    {
                        string? state = obj["State"]?.ToString();
                        return string.Equals(state, "Running", StringComparison.OrdinalIgnoreCase);
                    }
                }
            }
            catch
            {
                // Ignore WMI failure and avoid forcibly restarting unknown service states
            }

            return false;
        }

        private static double BytesToMb(long bytes)
        {
            return Math.Round(bytes / 1024.0 / 1024.0, 1);
        }

        private static bool TryPurgeSystemMemoryCache()
        {
            bool standbyPurged = false;
            bool profilePrivEnabled = TrySetPrivilege("SeProfileSingleProcessPrivilege", enable: true);
            bool quotaPrivEnabled = TrySetPrivilege("SeIncreaseQuotaPrivilege", enable: true);

            try
            {
                if (profilePrivEnabled)
                {
                    int flushModified = MemoryFlushModifiedList;
                    _ = NtSetSystemInformation(SystemMemoryListInformation, ref flushModified, sizeof(int));

                    int purgeStandby = MemoryPurgeStandbyList;
                    if (NtSetSystemInformation(SystemMemoryListInformation, ref purgeStandby, sizeof(int)) == 0)
                    {
                        standbyPurged = true;
                    }

                    int purgeLow = MemoryPurgeLowPriorityStandbyList;
                    if (NtSetSystemInformation(SystemMemoryListInformation, ref purgeLow, sizeof(int)) == 0)
                    {
                        standbyPurged = true;
                    }
                }

                if (quotaPrivEnabled)
                {
                    _ = SetSystemFileCacheSize(new IntPtr(-1), new IntPtr(-1), 0);
                }
            }
            finally
            {
                if (profilePrivEnabled)
                {
                    TrySetPrivilege("SeProfileSingleProcessPrivilege", enable: false);
                }
                if (quotaPrivEnabled)
                {
                    TrySetPrivilege("SeIncreaseQuotaPrivilege", enable: false);
                }
            }

            return standbyPurged;
        }

        private static int TrimAccessibleProcessWorkingSets()
        {
            int trimmed = 0;
            uint foregroundPid = 0;
            try
            {
                IntPtr fgHwnd = GetForegroundWindow();
                if (fgHwnd != IntPtr.Zero)
                {
                    _ = GetWindowThreadProcessId(fgHwnd, out foregroundPid);
                }
            }
            catch
            {
                // Ignore if no desktop foreground window
            }

            int currentPid = Environment.ProcessId;

            foreach (Process proc in Process.GetProcesses())
            {
                IntPtr hProc = IntPtr.Zero;
                try
                {
                    int pid = proc.Id;
                    if (pid <= 4) continue;
                    if (foregroundPid != 0 && pid == (int)foregroundPid && pid != currentPid) continue;
                    if (ExcludedTrimProcessNames.Contains(proc.ProcessName)) continue;

                    // Request ONLY minimum rights required by EmptyWorkingSet (never PROCESS_ALL_ACCESS)
                    // so kernel anti-cheats never observe invasive VM_WRITE / CREATE_THREAD handle probes.
                    hProc = OpenProcess(ProcessSetQuota | ProcessQueryLimitedInformation, false, pid);
                    if (hProc == IntPtr.Zero) continue;

                    if (EmptyWorkingSet(hProc) != 0)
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
                        CloseHandle(hProc);
                    }
                    proc.Dispose();
                }
            }

            return trimmed;
        }

        private static bool TrySetPrivilege(string privilegeName, bool enable)
        {
            IntPtr tokenHandle = IntPtr.Zero;
            try
            {
                using Process current = Process.GetCurrentProcess();
                if (!OpenProcessToken(current.Handle, TokenAdjustPrivileges | TokenQuery, out tokenHandle))
                {
                    return false;
                }

                if (!LookupPrivilegeValueW(null, privilegeName, out LUID luid))
                {
                    return false;
                }

                var tp = new TOKEN_PRIVILEGES
                {
                    PrivilegeCount = 1,
                    Luid = luid,
                    Attributes = enable ? SePrivilegeEnabled : SePrivilegeDisabled
                };

                if (!AdjustTokenPrivileges(tokenHandle, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero))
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
                    CloseHandle(tokenHandle);
                }
            }
        }

        private static ulong ReadAvailablePhysicalBytes()
        {
            var status = new WmiTelemetryService.MEMORYSTATUSEX
            {
                dwLength = (uint)Marshal.SizeOf(typeof(WmiTelemetryService.MEMORYSTATUSEX))
            };
            return WmiTelemetryService.GlobalMemoryStatusEx(ref status) ? status.ullAvailPhys : 0;
        }
    }
}
