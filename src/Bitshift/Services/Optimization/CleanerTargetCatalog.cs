using System;
using System.Collections.Generic;
using System.IO;
using Bitshift.Models;

namespace Bitshift.Services.Optimization
{
    internal sealed record CleanerTarget(
        string DirectoryPath,
        Func<FileInfo, bool>? Predicate,
        bool Recursive,
        bool SendToRecycleBin);

    internal static class CleanerTargetCatalog
    {
        internal const int MinUnusedDaysThreshold = 7;
        internal const int MaxUnusedDaysThreshold = 120;
        internal const int OldLogsCutoffDays = 7;

        // Strictly limited to temporary / incomplete browser download artifacts (never .bak/.old/.log/.dmp)
        internal static readonly HashSet<string> SafeDownloadTempExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".crdownload", ".opdownload", ".part", ".tmp", ".temp"
        };

        public static CleanerTarget[] GetTargets(CleanerCategory category, int unusedDaysThreshold)
        {
            string windowsDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string programData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            DateTime cutoffUtc = DateTime.UtcNow.AddDays(-unusedDaysThreshold);
            DateTime logsCutoffUtc = DateTime.UtcNow.AddDays(-OldLogsCutoffDays);

            return category switch
            {
                CleanerCategory.WindowsCache =>
                [
                    new CleanerTarget(Path.Combine(localAppData, "D3DSCache"), null, Recursive: true, SendToRecycleBin: false),
                    new CleanerTarget(
                        Path.Combine(localAppData, "Microsoft", "Windows", "Explorer"),
                        f => f.Name.StartsWith("thumbcache_", StringComparison.OrdinalIgnoreCase) ||
                             f.Name.StartsWith("iconcache_", StringComparison.OrdinalIgnoreCase),
                        Recursive: false,
                        SendToRecycleBin: false)
                ],
                CleanerCategory.TempFiles =>
                [
                    new CleanerTarget(Path.GetTempPath(), null, Recursive: true, SendToRecycleBin: false),
                    new CleanerTarget(Path.Combine(windowsDir, "Temp"), null, Recursive: true, SendToRecycleBin: false)
                ],
                CleanerCategory.WindowsUpdateCache =>
                [
                    new CleanerTarget(Path.Combine(windowsDir, "SoftwareDistribution", "Download"), null, Recursive: true, SendToRecycleBin: false)
                ],
                CleanerCategory.OldLogs =>
                [
                    new CleanerTarget(
                        Path.Combine(windowsDir, "Logs"),
                        f => f.Extension.Equals(".log", StringComparison.OrdinalIgnoreCase) &&
                             f.LastWriteTimeUtc < logsCutoffUtc,
                        Recursive: true,
                        SendToRecycleBin: false),
                    new CleanerTarget(Path.Combine(localAppData, "CrashDumps"), null, Recursive: true, SendToRecycleBin: false),
                    new CleanerTarget(Path.Combine(programData, "Microsoft", "Windows", "WER"), null, Recursive: true, SendToRecycleBin: false)
                ],
                CleanerCategory.UnusedDownloads =>
                [
                    new CleanerTarget(
                        Path.Combine(userProfile, "Downloads"),
                        f => SafeDownloadTempExtensions.Contains(f.Extension) &&
                             f.CreationTimeUtc < cutoffUtc &&
                             f.LastWriteTimeUtc < cutoffUtc,
                        Recursive: false,
                        SendToRecycleBin: true)
                ],
                _ => Array.Empty<CleanerTarget>()
            };
        }
    }
}
