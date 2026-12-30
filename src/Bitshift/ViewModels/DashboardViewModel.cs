using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.ViewModels
{
    public partial class DashboardViewModel : ObservableObject, IDisposable
    {
        private static readonly JsonSerializerOptions IndentedJsonOptions = new() { WriteIndented = true };

        private readonly ITelemetryService _telemetryService;
        private readonly ISystemSpecService _specService;
        private readonly IClipboardService _clipboardService;
        private readonly IFileSaveService _fileSaveService;
        private readonly ISettingsService _settingsService;
        private readonly ILocalizationService _localizationService;

        private readonly CancellationTokenSource _disposeCts = new();
        private CancellationTokenSource? _pollingCts;
        private SystemSpecInfo? _lastSpecs;
        private bool _isWindowActive = true;
        private bool _disposed;

        // ── Header & Action Labels ──
        [ObservableProperty] private string titleLabel = string.Empty;
        [ObservableProperty] private string descriptionLabel = string.Empty;
        [ObservableProperty] private string copySpecsBtnLabel = string.Empty;
        [ObservableProperty] private string exportSpecsBtnLabel = string.Empty;
        [ObservableProperty] private string retryBtnLabel = string.Empty;
        [ObservableProperty] private string loadingMessage = string.Empty;
        [ObservableProperty] private string generalSpecsSectionLabel = string.Empty;
        [ObservableProperty] private string generalSpecsSummaryLabel = string.Empty;
        [ObservableProperty] private string generalSpecsToggleLabel = string.Empty;
        [ObservableProperty] private string actionFeedback = string.Empty;

        // ── States ──
        [ObservableProperty] private bool isLoading = true;
        [ObservableProperty] private bool hasError;
        [ObservableProperty] private string errorMessage = string.Empty;
        [ObservableProperty] private bool showGeneralSpecs;
        [ObservableProperty] private bool hasNoStorage = true;
        [ObservableProperty] private bool isTelemetryLive;

        // ── Localized Card Headers & Field Labels ──
        [ObservableProperty] private string cpuCardTitle = string.Empty;
        [ObservableProperty] private string gpuCardTitle = string.Empty;
        [ObservableProperty] private string ramCardTitle = string.Empty;
        [ObservableProperty] private string diskCardTitle = string.Empty;
        [ObservableProperty] private string currentLoadLabel = string.Empty;

        [ObservableProperty] private string manufacturerLabel = string.Empty;
        [ObservableProperty] private string coresThreadsLabel = string.Empty;
        [ObservableProperty] private string baseBoostLabel = string.Empty;
        [ObservableProperty] private string cacheL3Label = string.Empty;
        [ObservableProperty] private string socketLabel = string.Empty;
        [ObservableProperty] private string virtualizationLabel = string.Empty;

        [ObservableProperty] private string gpuVramLabel = string.Empty;
        [ObservableProperty] private string gpuDirectXLabel = string.Empty;
        [ObservableProperty] private string gpuDriverLabel = string.Empty;
        [ObservableProperty] private string gpuMonitorLabel = string.Empty;
        [ObservableProperty] private string gpuDisplayLabel = string.Empty;

        [ObservableProperty] private string totalCapacityLabel = string.Empty;
        [ObservableProperty] private string memTypeLabel = string.Empty;
        [ObservableProperty] private string memSpeedLabel = string.Empty;
        [ObservableProperty] private string memSlotsLabel = string.Empty;
        [ObservableProperty] private string memPartNoLabel = string.Empty;

        [ObservableProperty] private string diskActivityLabel = string.Empty;
        [ObservableProperty] private string noDisksLabel = string.Empty;

        // ── 1. CPU Data ──
        [ObservableProperty] private double cpuUsage;
        [ObservableProperty] private string cpuModel = "—";
        [ObservableProperty] private string cpuManufacturer = "—";
        [ObservableProperty] private string cpuCoresThreads = "—";
        [ObservableProperty] private string cpuBaseBoost = "—";
        [ObservableProperty] private string cpuCacheL3 = "—";
        [ObservableProperty] private string cpuSocket = "—";
        [ObservableProperty] private string cpuVirtualization = "—";

        // ── 2. GPU Data ──
        [ObservableProperty] private double gpuUsage;
        [ObservableProperty] private double gpuVramUsedGB;
        [ObservableProperty] private double gpuVramTotalGB;
        [ObservableProperty] private double gpuVramUsagePercentage;
        [ObservableProperty] private string gpuModel = "—";
        [ObservableProperty] private string gpuVram = "—";
        [ObservableProperty] private string gpuDirectX = "—";
        [ObservableProperty] private string gpuDriver = "—";
        [ObservableProperty] private string gpuMonitor = "—";
        [ObservableProperty] private string gpuResolution = "—";

        // ── 3. RAM Data ──
        [ObservableProperty] private double ramUsagePercentage;
        [ObservableProperty] private double ramUsedGB;
        [ObservableProperty] private double ramTotalGB;
        [ObservableProperty] private string ramSummary = "—";
        [ObservableProperty] private string ramTotalCapacity = "—";
        [ObservableProperty] private string ramType = "—";
        [ObservableProperty] private string ramSpeed = "—";
        [ObservableProperty] private string ramSlots = "—";
        [ObservableProperty] private string ramPartNumber = "—";

        // ── 4. Storage Data ──
        [ObservableProperty] private double diskActiveTime;
        [ObservableProperty] private string primaryDiskSummary = "—";
        public ObservableCollection<OverviewSpecEntry> StorageItems { get; } = new();

        // ── Subcategory: General System Specifications ──
        public ObservableCollection<OverviewCategoryGroup> GeneralSpecCategories { get; } = new();

        public DashboardViewModel(
            ITelemetryService telemetryService,
            ISystemSpecService specService,
            IClipboardService clipboardService,
            IFileSaveService fileSaveService,
            ISettingsService settingsService,
            ILocalizationService localizationService)
        {
            _telemetryService = telemetryService;
            _specService = specService;
            _clipboardService = clipboardService;
            _fileSaveService = fileSaveService;
            _settingsService = settingsService;
            _localizationService = localizationService;

            _localizationService.LanguageChanged += OnLanguageChanged;
            _settingsService.SettingsChanged += OnSettingsChanged;

            UpdateLocalizedTexts();
            _ = LoadOverviewAsync();
            RestartPollingLoop();
        }

        public void SetWindowActive(bool isActive)
        {
            if (_disposed || _isWindowActive == isActive) return;
            _isWindowActive = isActive;

            if (_isWindowActive)
            {
                RestartPollingLoop();
            }
            else
            {
                StopPollingLoop();
            }
        }

        [RelayCommand]
        private void ToggleGeneralSpecs()
        {
            ShowGeneralSpecs = !ShowGeneralSpecs;
        }

        partial void OnShowGeneralSpecsChanged(bool value)
        {
            UpdateGeneralSpecsToggleLabel();
        }

        private void UpdateGeneralSpecsToggleLabel()
        {
            GeneralSpecsToggleLabel = _localizationService.Get(ShowGeneralSpecs ? "generalSpecsCollapse" : "generalSpecsExpand");
        }

        [RelayCommand]
        private async Task RetryAsync()
        {
            if (IsLoading || _disposed) return;
            await LoadOverviewAsync();
            if (_isWindowActive && !_disposed)
            {
                RestartPollingLoop();
            }
        }

        [RelayCommand]
        private void CopySpecs()
        {
            string report = BuildPlainTextReport();
            ActionFeedback = _clipboardService.TryCopy(report)
                ? _localizationService.Get("specsCopiedMsg")
                : _localizationService.Get("specsCopyFailedMsg");
        }

        [RelayCommand]
        private async Task ExportSpecsAsync()
        {
            string defaultName = $"bitshift-specs-{DateTime.Now.ToString("yyyyMMdd-HHmm", CultureInfo.InvariantCulture)}.json";
            string? path = _fileSaveService.PickSavePath(
                defaultName,
                _localizationService.Get("exportDialogFilter"),
                _localizationService.Get("exportDialogTitle"));

            if (string.IsNullOrWhiteSpace(path)) return;
            if (File.Exists(path) && Services.UserStorageSecurity.IsReparsePoint(path)) return;

            try
            {
                string content = string.Equals(Path.GetExtension(path), ".txt", StringComparison.OrdinalIgnoreCase)
                    ? BuildPlainTextReport()
                    : BuildJsonReport();

                await File.WriteAllTextAsync(path, content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                ActionFeedback = _localizationService.Format("specsExportedFormat", Path.GetFileName(path));
            }
            catch (Exception ex)
            {
                ActionFeedback = ex.Message;
            }
        }

        private async Task LoadOverviewAsync()
        {
            IsLoading = true;
            HasError = false;
            ErrorMessage = string.Empty;

            try
            {
                var specsTask = _specService.GetSpecsAsync();
                var snapTask = _telemetryService.GetSnapshotAsync();
                await Task.WhenAll(specsTask, snapTask);

                if (_disposeCts.IsCancellationRequested) return;

                _lastSpecs = await specsTask;
                ApplySpecs(_lastSpecs);
                ApplySnapshot(await snapTask);
            }
            catch (Exception ex)
            {
                if (_disposeCts.IsCancellationRequested) return;
                HasError = true;
                ErrorMessage = _localizationService.Format("errorOverviewFormat", ex.Message);
                ResetSpecsToEmpty();
                Debug.WriteLine($"[DashboardViewModel] LoadOverviewAsync error: {ex.Message}");
            }
            finally
            {
                if (!_disposeCts.IsCancellationRequested)
                {
                    IsLoading = false;
                }
            }
        }

        private void RestartPollingLoop()
        {
            StopPollingLoop();
            if (_disposed || !_isWindowActive) return;

            _pollingCts = CancellationTokenSource.CreateLinkedTokenSource(_disposeCts.Token);
            int intervalSeconds = GetRefreshIntervalSeconds();
            _lastRefreshIntervalSeconds = intervalSeconds;
            IsTelemetryLive = true;
            _ = RunTelemetryLoopAsync(intervalSeconds, _pollingCts.Token);
        }

        private void StopPollingLoop()
        {
            if (_pollingCts != null)
            {
                _pollingCts.Cancel();
                _pollingCts.Dispose();
                _pollingCts = null;
            }

            IsTelemetryLive = false;
        }

        private async Task RunTelemetryLoopAsync(int intervalSeconds, CancellationToken token)
        {
            try
            {
                using var timer = new PeriodicTimer(TimeSpan.FromSeconds(intervalSeconds));
                while (await timer.WaitForNextTickAsync(token))
                {
                    if (token.IsCancellationRequested || !_isWindowActive) break;

                    var snapshot = await _telemetryService.GetSnapshotAsync();
                    if (token.IsCancellationRequested) break;

                    var dispatcher = Application.Current?.Dispatcher;
                    if (dispatcher == null || dispatcher.HasShutdownStarted) break;

                    _ = dispatcher.BeginInvoke(() =>
                    {
                        if (!token.IsCancellationRequested)
                        {
                            ApplySnapshot(snapshot);
                        }
                    });
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[DashboardViewModel] Telemetry loop paused due to error: {ex.Message}");
                var dispatcher = Application.Current?.Dispatcher;
                if (dispatcher != null && !dispatcher.HasShutdownStarted)
                {
                    _ = dispatcher.BeginInvoke(() =>
                    {
                        IsTelemetryLive = false;
                    });
                }
            }
        }

        private int _lastRefreshIntervalSeconds;

        private int GetRefreshIntervalSeconds()
        {
            int raw = _settingsService.Current.TelemetryRefreshIntervalSeconds;
            return raw is 1 or 2 or 5 ? raw : 1;
        }

        private void OnSettingsChanged(AppSettings _)
        {
            if (_disposed) return;
            int newInterval = GetRefreshIntervalSeconds();
            if (newInterval == _lastRefreshIntervalSeconds) return;
            _lastRefreshIntervalSeconds = newInterval;

            if (_isWindowActive)
            {
                RestartPollingLoop();
            }
        }

        private void OnLanguageChanged()
        {
            UpdateLocalizedTexts();
            if (_lastSpecs != null)
            {
                ApplySpecs(_lastSpecs);
            }

            OnPropertyChanged(nameof(CpuUsage));
            OnPropertyChanged(nameof(RamUsedGB));
            OnPropertyChanged(nameof(RamTotalGB));
            OnPropertyChanged(nameof(RamUsagePercentage));
            OnPropertyChanged(nameof(GpuVramUsedGB));
            OnPropertyChanged(nameof(GpuVramTotalGB));
            OnPropertyChanged(nameof(GpuVramUsagePercentage));
            OnPropertyChanged(nameof(GpuUsage));
            OnPropertyChanged(nameof(DiskActiveTime));
        }

        private void UpdateLocalizedTexts()
        {
            TitleLabel = _localizationService.Get("dashboard");
            DescriptionLabel = _localizationService.Get("dashDesc");
            CopySpecsBtnLabel = _localizationService.Get("copySpecsBtn");
            ExportSpecsBtnLabel = _localizationService.Get("exportSpecsBtn");
            RetryBtnLabel = _localizationService.Get("retryBtn");
            LoadingMessage = _localizationService.Get("loadingOverview");
            GeneralSpecsSectionLabel = _localizationService.Get("generalSpecsSection");
            GeneralSpecsSummaryLabel = _localizationService.Get("generalSpecsSummary");
            UpdateGeneralSpecsToggleLabel();

            CpuCardTitle = _localizationService.Get("cpuCardTitle");
            GpuCardTitle = _localizationService.Get("gpuCardTitle");
            RamCardTitle = _localizationService.Get("ramCardTitle");
            DiskCardTitle = _localizationService.Get("diskCardTitle");
            CurrentLoadLabel = _localizationService.Get("currentLoad");

            ManufacturerLabel = _localizationService.Get("manufacturerLabel");
            CoresThreadsLabel = _localizationService.Get("coresThreadsLabel");
            BaseBoostLabel = _localizationService.Get("baseBoostLabel");
            CacheL3Label = _localizationService.Get("cacheL3");
            SocketLabel = _localizationService.Get("socket");
            VirtualizationLabel = _localizationService.Get("virtualizationLabel");

            GpuVramLabel = _localizationService.Get("gpuVram");
            GpuDirectXLabel = _localizationService.Get("gpuDirectX");
            GpuDriverLabel = _localizationService.Get("gpuDriver");
            GpuMonitorLabel = _localizationService.Get("gpuMonitor");
            GpuDisplayLabel = _localizationService.Get("gpuDisplay");

            TotalCapacityLabel = _localizationService.Get("totalCapacityLabel");
            MemTypeLabel = _localizationService.Get("memType");
            MemSpeedLabel = _localizationService.Get("memSpeed");
            MemSlotsLabel = _localizationService.Get("memSlots");
            MemPartNoLabel = _localizationService.Get("memPartNo");

            DiskActivityLabel = _localizationService.Get("diskActivity");
            NoDisksLabel = _localizationService.Get("noDisksDetected");
        }

        private void ApplySpecs(SystemSpecInfo specs)
        {
            if (specs.Categories.Count == 0)
            {
                ResetSpecsToEmpty();
                return;
            }

            ApplyCpuSpecs(specs);
            ApplyGpuSpecs(specs);
            ApplyRamSpecs(specs);
            ApplyStorageSpecs(specs);
            ApplyGeneralCategories(specs);
        }

        private void ApplyCpuSpecs(SystemSpecInfo specs)
        {
            var cpu = FindCategoryItems(specs, "processor");
            if (cpu != null)
            {
                CpuModel = GetSpec(cpu, "lblModel");
                CpuManufacturer = GetSpec(cpu, "lblManufacturer");
                CpuCoresThreads = GetSpec(cpu, "lblCores");
                string baseClk = GetSpec(cpu, "lblBaseClock");
                string boostClk = GetSpec(cpu, "lblBoostClock");
                CpuBaseBoost = baseClk == "—" && boostClk == "—" ? "—" : $"{baseClk} / {boostClk}";
                CpuCacheL3 = GetSpec(cpu, "lblCacheL3");
                CpuSocket = GetSpec(cpu, "lblSocket");
            }

            var tech = FindCategoryItems(specs, "technologies");
            CpuVirtualization = tech != null
                ? ResolveToken(GetSpec(tech, "Virtualization"))
                : "—";
        }

        private void ApplyGpuSpecs(SystemSpecInfo specs)
        {
            var gpu = FindCategoryItems(specs, "graphics");
            if (gpu == null) return;

            GpuModel = GetSpec(gpu, "lblModel");
            GpuVram = GetSpec(gpu, "lblVram");
            GpuDriver = GetSpec(gpu, "lblDriver");
            GpuDirectX = GetSpec(gpu, "lblDirectx");
            GpuMonitor = GetSpec(gpu, "lblMonitor");
            GpuResolution = GetSpec(gpu, "lblResolution");
        }

        private void ApplyRamSpecs(SystemSpecInfo specs)
        {
            var ram = FindCategoryItems(specs, "memory");
            if (ram == null) return;

            RamTotalCapacity = GetSpec(ram, "lblTotalCapacity");
            RamType = GetSpec(ram, "lblType");
            RamSpeed = GetSpec(ram, "lblSpeed");
            RamSlots = GetSpec(ram, "lblSlotsUsed");
            RamPartNumber = GetSpec(ram, "lblPartNumber");
            RamSummary = RamTotalCapacity != "—" ? $"{RamTotalCapacity} {RamType} {RamSpeed}".Trim() : "—";
        }

        private void ApplyStorageSpecs(SystemSpecInfo specs)
        {
            StorageItems.Clear();
            var storage = FindCategoryItems(specs, "storage");
            if (storage != null)
            {
                foreach (var item in storage)
                {
                    if (item.Value == "—") continue;
                    StorageItems.Add(new OverviewSpecEntry(ResolveToken(item.Label), ResolveToken(item.Value)));
                }
            }

            HasNoStorage = StorageItems.Count == 0;
            PrimaryDiskSummary = HasNoStorage ? "—" : StorageItems[0].Value;
        }

        private void ApplyGeneralCategories(SystemSpecInfo specs)
        {
            GeneralSpecCategories.Clear();
            foreach (string catKey in new[] { "motherboard", "os", "technologies", "network" })
            {
                var cat = specs.Categories.FirstOrDefault(c => c.Name == catKey);
                if (cat == null) continue;

                var group = new OverviewCategoryGroup(_localizationService.Get(cat.Name));
                foreach (var item in cat.Items)
                {
                    group.Items.Add(new OverviewSpecEntry(ResolveToken(item.Label), ResolveToken(item.Value)));
                }
                GeneralSpecCategories.Add(group);
            }
        }

        private static List<SpecItem>? FindCategoryItems(SystemSpecInfo specs, string categoryName)
        {
            return specs.Categories.FirstOrDefault(c => c.Name == categoryName)?.Items;
        }

        private void ResetSpecsToEmpty()
        {
            CpuModel = CpuManufacturer = CpuCoresThreads = CpuBaseBoost = CpuCacheL3 = CpuSocket = CpuVirtualization = "—";
            GpuModel = GpuVram = GpuDriver = GpuDirectX = GpuMonitor = GpuResolution = "—";
            RamSummary = RamTotalCapacity = RamType = RamSpeed = RamSlots = RamPartNumber = "—";
            PrimaryDiskSummary = "—";
            StorageItems.Clear();
            HasNoStorage = true;
            GeneralSpecCategories.Clear();
        }

        private void ApplySnapshot(TelemetrySnapshot snapshot)
        {
            CpuUsage = snapshot.CpuUsage;
            if (!string.IsNullOrWhiteSpace(snapshot.CpuModel)) CpuModel = snapshot.CpuModel;

            RamUsagePercentage = snapshot.RamUsagePercentage;
            RamUsedGB = snapshot.RamUsedGB;
            RamTotalGB = snapshot.RamTotalGB;

            GpuUsage = snapshot.GpuUsage;
            if (!string.IsNullOrWhiteSpace(snapshot.GpuModel)) GpuModel = snapshot.GpuModel;
            GpuVramUsedGB = snapshot.GpuVramUsedGB;
            GpuVramTotalGB = snapshot.GpuVramTotalGB;
            GpuVramUsagePercentage = snapshot.GpuVramTotalGB > 0
                ? Math.Clamp(Math.Round((snapshot.GpuVramUsedGB / snapshot.GpuVramTotalGB) * 100.0, 0), 0, 100)
                : 0;

            DiskActiveTime = snapshot.DiskActiveTime;
        }

        private string BuildPlainTextReport()
        {
            var culture = _localizationService.CurrentCulture;
            var sb = new StringBuilder();
            sb.AppendLine($"BitShift — {TitleLabel}");
            sb.AppendLine(DateTime.Now.ToString("G", culture));
            sb.AppendLine(new string('=', 48));
            sb.AppendLine();

            AppendReportSection(sb, $"[{CpuCardTitle}] {CpuModel}",
                (CurrentLoadLabel, $"{CpuUsage.ToString("F1", culture)}%"),
                (ManufacturerLabel, CpuManufacturer),
                (CoresThreadsLabel, CpuCoresThreads),
                (BaseBoostLabel, CpuBaseBoost),
                (CacheL3Label, CpuCacheL3),
                (SocketLabel, CpuSocket),
                (VirtualizationLabel, CpuVirtualization));

            AppendReportSection(sb, $"[{GpuCardTitle}] {GpuModel}",
                (CurrentLoadLabel, $"{GpuUsage.ToString("F0", culture)}% ({GpuVramUsedGB.ToString("F1", culture)} / {GpuVramTotalGB.ToString("F1", culture)} GB VRAM)"),
                (GpuVramLabel, GpuVram),
                (GpuDirectXLabel, GpuDirectX),
                (GpuDriverLabel, GpuDriver),
                (GpuMonitorLabel, GpuMonitor),
                (GpuDisplayLabel, GpuResolution));

            AppendReportSection(sb, $"[{RamCardTitle}] {RamSummary}",
                (CurrentLoadLabel, $"{RamUsagePercentage.ToString("F0", culture)}% ({RamUsedGB.ToString("F1", culture)} / {RamTotalGB.ToString("F1", culture)} GB)"),
                (TotalCapacityLabel, RamTotalCapacity),
                (MemTypeLabel, RamType),
                (MemSpeedLabel, RamSpeed),
                (MemSlotsLabel, RamSlots),
                (MemPartNoLabel, RamPartNumber));

            sb.AppendLine($"[{DiskCardTitle}]");
            sb.AppendLine($"  {DiskActivityLabel}: {DiskActiveTime.ToString("F1", culture)}%");
            if (HasNoStorage)
            {
                sb.AppendLine($"  {NoDisksLabel}");
            }
            else
            {
                foreach (var disk in StorageItems)
                {
                    sb.AppendLine($"  {disk.Label}: {disk.Value}");
                }
            }

            if (GeneralSpecCategories.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine($"[{GeneralSpecsSectionLabel}]");
                foreach (var group in GeneralSpecCategories)
                {
                    sb.AppendLine($"- {group.Name}");
                    foreach (var item in group.Items)
                    {
                        sb.AppendLine($"  {item.Label}: {item.Value}");
                    }
                }
            }

            return sb.ToString();
        }

        private string BuildJsonReport()
        {
            var payload = new
            {
                generatedAt = DateTime.UtcNow.ToString("O"),
                cpu = new
                {
                    model = CpuModel,
                    usagePercent = CpuUsage,
                    manufacturer = CpuManufacturer,
                    coresThreads = CpuCoresThreads,
                    baseBoost = CpuBaseBoost,
                    cacheL3 = CpuCacheL3,
                    socket = CpuSocket,
                    virtualization = CpuVirtualization
                },
                gpu = new
                {
                    model = GpuModel,
                    usagePercent = GpuUsage,
                    vramUsedGb = GpuVramUsedGB,
                    vramTotalGb = GpuVramTotalGB,
                    vram = GpuVram,
                    directX = GpuDirectX,
                    driver = GpuDriver,
                    monitor = GpuMonitor,
                    resolution = GpuResolution
                },
                ram = new
                {
                    summary = RamSummary,
                    usagePercent = RamUsagePercentage,
                    usedGb = RamUsedGB,
                    totalGb = RamTotalGB,
                    capacity = RamTotalCapacity,
                    type = RamType,
                    speed = RamSpeed,
                    slots = RamSlots,
                    partNumber = RamPartNumber
                },
                storage = new
                {
                    activePercent = DiskActiveTime,
                    drives = StorageItems.Select(d => new { label = d.Label, value = d.Value }).ToArray()
                },
                general = GeneralSpecCategories.Select(g => new
                {
                    category = g.Name,
                    items = g.Items.Select(i => new { label = i.Label, value = i.Value }).ToArray()
                }).ToArray()
            };

            return JsonSerializer.Serialize(payload, IndentedJsonOptions);
        }

        private static void AppendReportSection(
            StringBuilder sb,
            string header,
            params (string Label, string Value)[] entries)
        {
            sb.AppendLine(header);
            foreach (var (label, value) in entries)
            {
                sb.AppendLine($"  {label}: {value}");
            }
            sb.AppendLine();
        }

        private string ResolveToken(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "—";

            int sep = raw.IndexOf('|');
            if (sep > 0)
            {
                string key = raw[..sep];
                string arg = raw[(sep + 1)..];
                string formatted = _localizationService.Format(key, arg);
                return formatted == key ? raw : formatted;
            }

            string localized = _localizationService.Get(raw);
            return localized == raw ? raw : localized;
        }

        private static string GetSpec(List<SpecItem> items, string key)
        {
            return items.FirstOrDefault(i => i.Label == key)?.Value ?? "—";
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _localizationService.LanguageChanged -= OnLanguageChanged;
            _settingsService.SettingsChanged -= OnSettingsChanged;
            StopPollingLoop();
            _disposeCts.Cancel();
            _disposeCts.Dispose();
            GC.SuppressFinalize(this);
        }
    }

    public sealed record OverviewSpecEntry(string Label, string Value);

    public sealed class OverviewCategoryGroup
    {
        public string Name { get; }
        public ObservableCollection<OverviewSpecEntry> Items { get; } = new();

        public OverviewCategoryGroup(string name)
        {
            Name = name;
        }
    }
}
