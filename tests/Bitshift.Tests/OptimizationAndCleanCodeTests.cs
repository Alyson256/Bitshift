using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Bitshift.Models;
using Bitshift.Services;
using Bitshift.Services.Abstractions;
using Bitshift.Services.Optimization;
using Bitshift.ViewModels;
using Bitshift.ViewModels.Dashboard;
using Bitshift.ViewModels.Shared;
using Xunit;

namespace Bitshift.Tests
{
    public sealed class OptimizationAndCleanCodeTests
    {
        private static string GetRepoRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 8 && dir != null; i++)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Directory.Build.props")))
                {
                    return dir.FullName;
                }
                dir = dir.Parent;
            }

            throw new DirectoryNotFoundException("Could not locate Directory.Build.props from test output directory.");
        }

        [Fact]
        public void DynamicVersion_AppVersionProviderMatchesDirectoryBuildProps()
        {
            string propsPath = Path.Combine(GetRepoRoot(), "Directory.Build.props");
            var doc = XDocument.Load(propsPath);
            string? configured = doc.Descendants("BitshiftVersion").FirstOrDefault()?.Value.Trim();

            Assert.False(string.IsNullOrWhiteSpace(configured));
            Assert.Equal(configured, AppVersionProvider.Version);
            Assert.Equal($"v{configured}", AppVersionProvider.DisplayVersion);
        }

        [Fact]
        public void TypedMappers_RoundTripAllEnumValues()
        {
            foreach (CleanerCategory cat in CleanerCategoryMapper.All)
            {
                string key = CleanerCategoryMapper.ToKey(cat);
                Assert.True(CleanerCategoryMapper.TryParse(key, out CleanerCategory parsed));
                Assert.Equal(cat, parsed);
            }

            foreach (PowerProfile profile in Enum.GetValues<PowerProfile>())
            {
                string key = PowerProfileMapper.ToKey(profile);
                Assert.Equal(profile, PowerProfileMapper.Parse(key));
                string guid = PowerProfileMapper.ToGuid(profile);
                Assert.Equal(profile, PowerProfileMapper.FromGuid(guid));
            }

            Assert.Equal(PowerProfile.Performance, PowerProfileMapper.FromGuid(PowerPlanGuids.UltimatePerformance));

            foreach (AppView view in Enum.GetValues<AppView>())
            {
                string key = AppViewMapper.ToKey(view);
                Assert.True(AppViewMapper.TryParse(key, out AppView parsed));
                Assert.Equal(view, parsed);
            }

            foreach (BoostSubTab tab in Enum.GetValues<BoostSubTab>())
            {
                string key = BoostSubTabMapper.ToKey(tab);
                Assert.True(BoostSubTabMapper.TryParse(key, out BoostSubTab parsed));
                Assert.Equal(tab, parsed);
            }
        }

        [Fact]
        public void CleanerTargetCatalog_UnusedDownloads_UsesRecycleBinAndOnlySafeExtensions()
        {
            CleanerTarget[] targets = CleanerTargetCatalog.GetTargets(CleanerCategory.UnusedDownloads, 30);

            Assert.Single(targets);
            Assert.True(targets[0].SendToRecycleBin);
            Assert.False(targets[0].Recursive);

            Assert.Contains(".crdownload", CleanerTargetCatalog.SafeDownloadTempExtensions);
            Assert.Contains(".tmp", CleanerTargetCatalog.SafeDownloadTempExtensions);
            Assert.DoesNotContain(".bak", CleanerTargetCatalog.SafeDownloadTempExtensions);
            Assert.DoesNotContain(".old", CleanerTargetCatalog.SafeDownloadTempExtensions);
            Assert.DoesNotContain(".log", CleanerTargetCatalog.SafeDownloadTempExtensions);
            Assert.DoesNotContain(".dmp", CleanerTargetCatalog.SafeDownloadTempExtensions);
        }

        [Fact]
        public void SafeFileEnumerator_SkipsNestedNtfsJunctions()
        {
            string baseTemp = Path.Combine(Path.GetTempPath(), $"BitshiftEnumTest_{Guid.NewGuid():N}");
            string scanRoot = Path.Combine(baseTemp, "ScanRoot");
            string secretOutside = Path.Combine(baseTemp, "SecretOutside");
            string nestedJunction = Path.Combine(scanRoot, "LinkedDir");

            try
            {
                Directory.CreateDirectory(scanRoot);
                Directory.CreateDirectory(secretOutside);
                File.WriteAllText(Path.Combine(scanRoot, "safe.tmp"), "ok");
                File.WriteAllText(Path.Combine(secretOutside, "do_not_touch.txt"), "protected");

                using var proc = Process.Start(new ProcessStartInfo
                {
                    FileName = Path.Combine(Environment.SystemDirectory, "cmd.exe"),
                    Arguments = $"/c mklink /J \"{nestedJunction}\" \"{secretOutside}\"",
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
                proc?.WaitForExit(5000);

                var enumerated = SafeFileEnumerator.EnumerateFiles(scanRoot, recursive: true, CancellationToken.None)
                    .Select(f => f.Name)
                    .ToList();

                Assert.Contains("safe.tmp", enumerated);
                Assert.DoesNotContain("do_not_touch.txt", enumerated);
            }
            finally
            {
                try { if (Directory.Exists(nestedJunction)) Directory.Delete(nestedJunction, false); } catch { }
                try { if (Directory.Exists(baseTemp)) Directory.Delete(baseTemp, true); } catch { }
            }
        }

        [Fact]
        public async Task PowerPlanService_DuplicatesSchemeWithExplicitDestinationGuid()
        {
            var fakeBatch = new FakeBatchExecutionService();
            var service = new PowerPlanService(fakeBatch);

            PowerProfileExecutionResult result = await service.ApplyProfileAsync("performance");

            Assert.True(result.Success);
            Assert.Equal("performance", result.Profile);
            Assert.Equal(PowerPlanGuids.HighPerformance, result.ActiveGuid);
            Assert.Contains(
                fakeBatch.ExecutedCommands,
                c => c.Command == "powercfg" &&
                     c.Arguments == $"-duplicatescheme {PowerPlanGuids.HighPerformance} {PowerPlanGuids.HighPerformance}");
        }

        [Fact]
        public void SpecsReportBuilder_FormatsPlainTextAndJsonWithoutPii()
        {
            var data = new SpecsReportData(
                TitleLabel: "Overview",
                CpuCardTitle: "CPU", CpuModel: "AMD Ryzen 7", CpuUsage: 12.5, CpuManufacturer: "AMD", CpuCoresThreads: "8C / 16T", CpuBaseBoost: "4.20 GHz", CpuCacheL3: "32 MB", CpuSocket: "AM5", CpuVirtualization: "Active",
                GpuCardTitle: "GPU", GpuModel: "RTX 4070", GpuUsage: 40, GpuVramUsedGb: 3.2, GpuVramTotalGb: 12.0, GpuVram: "12.0 GB", GpuDirectX: "DirectX 12", GpuDriver: "560.0", GpuMonitor: "Monitor", GpuResolution: "1920x1080 @ 144 Hz",
                RamCardTitle: "RAM", RamSummary: "8.0 / 32.0 GB", RamUsagePercentage: 25, RamUsedGb: 8.0, RamTotalGb: 32.0, RamTotalCapacity: "32 GB", RamType: "DDR5", RamSpeed: "6000 MT/s", RamSlots: "2 / 4", RamPartNumber: "TEST-RAM",
                DiskCardTitle: "Storage", DiskActiveTime: 5.0, DiskActivityLabel: "Activity", NoDisksLabel: "None", StorageItems: [new OverviewSpecEntry("Disk 1 (C:)", "100 / 1000 GB (NTFS)")],
                GeneralSpecsSectionLabel: "General", GeneralSpecCategories: [],
                CurrentLoadLabel: "Load", ManufacturerLabel: "Mfr", CoresThreadsLabel: "Cores", BaseBoostLabel: "Clock", CacheL3Label: "L3", SocketLabel: "Socket", VirtualizationLabel: "Virt",
                GpuVramLabel: "VRAM", GpuDirectXLabel: "DX", GpuDriverLabel: "Driver", GpuMonitorLabel: "Monitor", GpuDisplayLabel: "Display",
                TotalCapacityLabel: "Total", MemTypeLabel: "Type", MemSpeedLabel: "Speed", MemSlotsLabel: "Slots", MemPartNoLabel: "PartNo");

            string txt = SpecsReportBuilder.BuildPlainText(data, CultureInfo.InvariantCulture);
            string json = SpecsReportBuilder.BuildJson(data);

            Assert.Contains("AMD Ryzen 7", txt);
            Assert.Contains("RTX 4070", json);
            Assert.DoesNotContain(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), txt, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), json, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task TelemetryPollingScope_TicksAndStopsCleanly()
        {
            using var scope = new TelemetryPollingScope();
            int ticks = 0;
            var firstTick = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            scope.Start(
                TimeSpan.FromMilliseconds(25),
                _ =>
                {
                    if (Interlocked.Increment(ref ticks) >= 1) firstTick.TrySetResult();
                    return Task.CompletedTask;
                });

            Assert.True(scope.IsRunning);
            await firstTick.Task.WaitAsync(TimeSpan.FromSeconds(2));
            scope.Stop();
            Assert.False(scope.IsRunning);
        }

        private sealed class FakeBatchExecutionService : IBatchExecutionService
        {
            private int _setActiveCalls;
            public List<(string Command, string? Arguments)> ExecutedCommands { get; } = [];
#pragma warning disable CS0067
            public event Action<string>? OutputReceived;
#pragma warning restore CS0067

            public bool IsAdministrator() => true;
            public string GetScriptsDirectory() => string.Empty;

            public Task<ScriptExecutionResult> ExecuteScriptAsync(string scriptRelativeName, string? arguments = null, CancellationToken cancellationToken = default)
                => Task.FromResult(new ScriptExecutionResult(true, 0, string.Empty, string.Empty));

            public Task<ScriptExecutionResult> ExecuteCommandAsync(string command, string? arguments = null, bool runAsAdmin = false, bool broadcastOutput = true, CancellationToken cancellationToken = default)
            {
                ExecutedCommands.Add((command, arguments));
                if (arguments != null && arguments.StartsWith("/setactive", StringComparison.Ordinal))
                {
                    _setActiveCalls++;
                    bool success = _setActiveCalls >= 2;
                    return Task.FromResult(new ScriptExecutionResult(success, success ? 0 : 1, string.Empty, success ? string.Empty : "not found"));
                }

                return Task.FromResult(new ScriptExecutionResult(true, 0, string.Empty, string.Empty));
            }

            public Task<ScriptExecutionResult> ExecutePowerShellAsync(string powerShellScript, bool runAsAdmin = false, bool broadcastOutput = true, CancellationToken cancellationToken = default)
                => Task.FromResult(new ScriptExecutionResult(true, 0, string.Empty, string.Empty));
        }
    }
}
