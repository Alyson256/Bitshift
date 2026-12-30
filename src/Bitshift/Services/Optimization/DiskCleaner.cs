using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services.Optimization
{
    internal interface IDiskCleaner
    {
        Task<Dictionary<string, double>> ScanCategoriesAsync(int unusedDaysThreshold = 30, CancellationToken cancellationToken = default);
        Task<CleanerExecutionResult> CleanSelectedCategoriesAsync(IReadOnlyCollection<string> categories, int unusedDaysThreshold = 30, CancellationToken cancellationToken = default);
    }

    [SupportedOSPlatform("windows")]
    internal sealed class DiskCleaner : IDiskCleaner
    {
        private readonly IBatchExecutionService _batchService;
        private readonly IRecycleBinService _recycleBinService;
        private readonly IWindowsServiceController _serviceController;

        public DiskCleaner(
            IBatchExecutionService batchService,
            IRecycleBinService recycleBinService,
            IWindowsServiceController serviceController)
        {
            _batchService = batchService;
            _recycleBinService = recycleBinService;
            _serviceController = serviceController;
        }

        public Task<Dictionary<string, double>> ScanCategoriesAsync(
            int unusedDaysThreshold = 30,
            CancellationToken cancellationToken = default)
        {
            int clampedDays = Math.Clamp(
                unusedDaysThreshold,
                CleanerTargetCatalog.MinUnusedDaysThreshold,
                CleanerTargetCatalog.MaxUnusedDaysThreshold);

            return Task.Run(() =>
            {
                var results = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
                foreach (CleanerCategory category in CleanerCategoryMapper.All)
                {
                    results[CleanerCategoryMapper.ToKey(category)] = 0;
                }

                try
                {
                    foreach (CleanerCategory category in CleanerCategoryMapper.All)
                    {
                        if (cancellationToken.IsCancellationRequested) break;
                        long bytes = category == CleanerCategory.RecycleBin
                            ? _recycleBinService.QuerySizeBytes()
                            : CalculateTargetBytes(category, clampedDays, cancellationToken);
                        results[CleanerCategoryMapper.ToKey(category)] = BytesToMb(bytes);
                    }
                }
                catch (OperationCanceledException)
                {
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[DiskCleaner] ScanCategoriesAsync error: {ex.Message}");
                }

                return results;
            }, cancellationToken);
        }

        public async Task<CleanerExecutionResult> CleanSelectedCategoriesAsync(
            IReadOnlyCollection<string> categories,
            int unusedDaysThreshold = 30,
            CancellationToken cancellationToken = default)
        {
            int clampedDays = Math.Clamp(
                unusedDaysThreshold,
                CleanerTargetCatalog.MinUnusedDaysThreshold,
                CleanerTargetCatalog.MaxUnusedDaysThreshold);

            var selected = ParseCategories(categories);
            bool wantsUpdateCache = selected.Contains(CleanerCategory.WindowsUpdateCache);
            bool isAdmin = _batchService.IsAdministrator();
            bool canCleanUpdateCache = wantsUpdateCache && isAdmin;
            bool requiresAdminSkipped = wantsUpdateCache && !isAdmin;

            if (requiresAdminSkipped)
            {
                selected.Remove(CleanerCategory.WindowsUpdateCache);
            }

            long freedBytes = 0;
            int deletedCount = 0;
            bool wuauservWasRunning = false;
            bool bitsWasRunning = false;

            try
            {
                if (canCleanUpdateCache)
                {
                    (wuauservWasRunning, bitsWasRunning) = await StopWindowsUpdateServicesAsync(cancellationToken);
                }

                await Task.Run(() =>
                {
                    foreach (CleanerCategory category in selected)
                    {
                        if (cancellationToken.IsCancellationRequested) break;
                        var (bytes, files) = CleanSingleCategory(category, clampedDays, cancellationToken);
                        freedBytes += bytes;
                        deletedCount += files;
                    }
                }, cancellationToken);
            }
            finally
            {
                if (canCleanUpdateCache)
                {
                    await RestoreWindowsUpdateServicesAsync(wuauservWasRunning, bitsWasRunning);
                }
            }

            var updatedScan = await ScanCategoriesAsync(clampedDays, cancellationToken);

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

        private async Task<(bool WuauservWasRunning, bool BitsWasRunning)> StopWindowsUpdateServicesAsync(CancellationToken ct)
        {
            bool wu = _serviceController.IsRunning("wuauserv");
            bool bits = _serviceController.IsRunning("bits");

            if (wu) await _serviceController.StopAsync("wuauserv", ct);
            if (bits) await _serviceController.StopAsync("bits", ct);
            return (wu, bits);
        }

        private async Task RestoreWindowsUpdateServicesAsync(bool wuauservWasRunning, bool bitsWasRunning)
        {
            if (wuauservWasRunning) await _serviceController.StartAsync("wuauserv", CancellationToken.None);
            if (bitsWasRunning) await _serviceController.StartAsync("bits", CancellationToken.None);
        }

        private (long FreedBytes, int DeletedFiles) CleanSingleCategory(
            CleanerCategory category,
            int unusedDaysThreshold,
            CancellationToken ct)
        {
            if (category == CleanerCategory.RecycleBin)
            {
                return _recycleBinService.EmptySafe();
            }

            long freedBytes = 0;
            int deletedCount = 0;

            foreach (CleanerTarget target in CleanerTargetCatalog.GetTargets(category, unusedDaysThreshold))
            {
                if (ct.IsCancellationRequested || string.IsNullOrWhiteSpace(target.DirectoryPath) || !Directory.Exists(target.DirectoryPath))
                {
                    continue;
                }

                var (bytes, files) = CleanTarget(target, ct);
                freedBytes += bytes;
                deletedCount += files;
            }

            return (freedBytes, deletedCount);
        }

        private (long FreedBytes, int DeletedFiles) CleanTarget(CleanerTarget target, CancellationToken ct)
        {
            long freedBytes = 0;
            int deletedCount = 0;

            foreach (var file in SafeFileEnumerator.EnumerateFiles(target.DirectoryPath, target.Recursive, ct))
            {
                if (ct.IsCancellationRequested) break;
                if (target.Predicate != null && !target.Predicate(file)) continue;
                if ((file.Attributes & FileAttributes.ReparsePoint) != 0) continue;

                try
                {
                    long len = file.Length;
                    if (target.SendToRecycleBin)
                    {
                        if (file.IsReadOnly) continue;
                        if (!_recycleBinService.TryMoveToRecycleBin(file.FullName)) continue;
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

            if (target.Recursive && target.Predicate == null && !target.SendToRecycleBin)
            {
                SafeFileEnumerator.DeleteEmptySubdirectories(target.DirectoryPath);
            }

            return (freedBytes, deletedCount);
        }

        private static long CalculateTargetBytes(CleanerCategory category, int unusedDaysThreshold, CancellationToken ct)
        {
            long total = 0;
            foreach (CleanerTarget target in CleanerTargetCatalog.GetTargets(category, unusedDaysThreshold))
            {
                if (ct.IsCancellationRequested || string.IsNullOrWhiteSpace(target.DirectoryPath) || !Directory.Exists(target.DirectoryPath))
                {
                    continue;
                }

                total += SafeFileEnumerator.EnumerateFiles(target.DirectoryPath, target.Recursive, ct)
                    .Where(f => target.Predicate == null || target.Predicate(f))
                    .Sum(f =>
                    {
                        try { return f.Length; } catch { return 0L; }
                    });
            }
            return total;
        }

        private static HashSet<CleanerCategory> ParseCategories(IReadOnlyCollection<string>? rawCategories)
        {
            var set = new HashSet<CleanerCategory>();
            if (rawCategories == null) return set;

            foreach (string raw in rawCategories)
            {
                if (CleanerCategoryMapper.TryParse(raw, out CleanerCategory parsed))
                {
                    set.Add(parsed);
                }
            }

            return set;
        }

        private static double BytesToMb(long bytes) => Math.Round(bytes / 1024.0 / 1024.0, 1);
    }
}
