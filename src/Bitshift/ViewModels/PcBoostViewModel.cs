using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.ViewModels
{
    public partial class PcBoostViewModel : ObservableObject, IDisposable
    {
        private readonly IOptimizationService _optimizationService;
        private readonly ITelemetryService _telemetryService;
        private readonly ILocalizationService _localizationService;
        private readonly IBatchExecutionService _batchService;
        private readonly ILauncher _launcher;
        private readonly IDialogService _dialogService;
        private readonly ISystemOperationCoordinator _operationCoordinator;
        private readonly IFeedbackCoordinator? _feedbackCoordinator;
        private readonly CancellationTokenSource _cts = new();
        private CancellationTokenSource? _telemetryCts;
        private Dictionary<string, double>? _lastScannedSizes;
        private bool _isWindowActive = true;
        private bool _disposed;

        [ObservableProperty] private string pageTitle = "PC Boost";
        [ObservableProperty] private string pageDesc = string.Empty;

        // Sub-navigation ("power" | "cleaner" | "ram")
        [ObservableProperty] private string activeSubTab = "power";
        [ObservableProperty] private string tabPowerLabel = string.Empty;
        [ObservableProperty] private string tabCleanerLabel = string.Empty;
        [ObservableProperty] private string tabRamLabel = string.Empty;

        // Power Profiles Section & Cards
        [ObservableProperty] private string powerSectionLabel = string.Empty;
        [ObservableProperty] private string powerDescLabel = string.Empty;
        [ObservableProperty] private string ecoTitleLabel = string.Empty;
        [ObservableProperty] private string ecoDescLabel = string.Empty;
        [ObservableProperty] private string ecoBullet1Label = string.Empty;
        [ObservableProperty] private string ecoBullet2Label = string.Empty;
        [ObservableProperty] private string ecoBullet3Label = string.Empty;

        [ObservableProperty] private string balancedTitleLabel = string.Empty;
        [ObservableProperty] private string balancedDescLabel = string.Empty;
        [ObservableProperty] private string balancedBullet1Label = string.Empty;
        [ObservableProperty] private string balancedBullet2Label = string.Empty;
        [ObservableProperty] private string balancedBullet3Label = string.Empty;

        [ObservableProperty] private string perfTitleLabel = string.Empty;
        [ObservableProperty] private string perfDescLabel = string.Empty;
        [ObservableProperty] private string perfBullet1Label = string.Empty;
        [ObservableProperty] private string perfBullet2Label = string.Empty;
        [ObservableProperty] private string perfBullet3Label = string.Empty;

        [ObservableProperty] private string activateModeBtnLabel = string.Empty;
        [ObservableProperty] private string activeModeBtnLabel = string.Empty;

        // Cleaner Labels
        [ObservableProperty] private string cleanerSectionLabel = string.Empty;
        [ObservableProperty] private string cleanerDescLabel = string.Empty;
        [ObservableProperty] private string totalFoundLabel = string.Empty;
        [ObservableProperty] private string winCacheLabel = string.Empty;
        [ObservableProperty] private string tempFilesLabel = string.Empty;
        [ObservableProperty] private string updateCacheLabel = string.Empty;
        [ObservableProperty] private string oldLogsLabel = string.Empty;
        [ObservableProperty] private string unusedFilesLabel = string.Empty;
        [ObservableProperty] private string recycleBinLabel = string.Empty;
        [ObservableProperty] private string rescanBtnLabel = string.Empty;
        [ObservableProperty] private string cleanSelectedBtnLabel = string.Empty;

        // RAM Labels
        [ObservableProperty] private string ramSectionLabel = string.Empty;
        [ObservableProperty] private string ramInUseLabel = string.Empty;
        [ObservableProperty] private string ramFreeLabel = string.Empty;
        [ObservableProperty] private string ramDescLabel = string.Empty;
        [ObservableProperty] private string cleanRamBtnLabel = string.Empty;

        // Active boost power profile ("eco" | "balanced" | "performance")
        [ObservableProperty] private string activeBoostMode = "balanced";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanSelectPowerMode))]
        [NotifyCanExecuteChangedFor(nameof(SelectPowerModeCommand))]
        private bool isApplyingPowerMode;

        public bool CanSelectPowerMode => !IsApplyingPowerMode;

        [ObservableProperty] private string powerModeStatus = string.Empty;

        // Cleaner state (Downloads temp artifacts & Recycle Bin are strictly opt-in / unchecked by default)
        [ObservableProperty] private bool cleanWinCache = true;
        [ObservableProperty] private bool cleanTempFiles = true;
        [ObservableProperty] private bool cleanUpdateCache;
        [ObservableProperty] private bool cleanOldLogs = true;
        [ObservableProperty] private bool cleanUnusedFiles;
        [ObservableProperty] private bool cleanRecycleBin;
        [ObservableProperty] private int unusedDaysThreshold = 30;

        [ObservableProperty] private string winCacheSizeText = "0.0 MB";
        [ObservableProperty] private string tempFilesSizeText = "0.0 MB";
        [ObservableProperty] private string updateCacheSizeText = "0.0 MB";
        [ObservableProperty] private string oldLogsSizeText = "0.0 MB";
        [ObservableProperty] private string unusedFilesSizeText = "0.0 MB";
        [ObservableProperty] private string recycleBinSizeText = "0.0 MB";
        [ObservableProperty] private string totalScanSizeText = "0.0 MB";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanInteractWithCleaner))]
        [NotifyCanExecuteChangedFor(nameof(ScanCleanerCommand))]
        [NotifyCanExecuteChangedFor(nameof(CleanSystemCommand))]
        private bool isScanningCleaner;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanInteractWithCleaner))]
        [NotifyCanExecuteChangedFor(nameof(ScanCleanerCommand))]
        [NotifyCanExecuteChangedFor(nameof(CleanSystemCommand))]
        private bool isCleaningSystem;

        public bool CanInteractWithCleaner => !IsScanningCleaner && !IsCleaningSystem;

        [ObservableProperty] private string cleanerStatus = string.Empty;
        [ObservableProperty] private bool isCleanerSuccess = true;

        // RAM optimizer state
        [ObservableProperty] private double ramUsagePercentage;
        [ObservableProperty] private double ramUsedGb;
        [ObservableProperty] private double ramFreeGb;
        [ObservableProperty] private double ramTotalGb;
        [ObservableProperty] private bool isCleaningRam;
        [ObservableProperty] private string ramStatus = string.Empty;
        [ObservableProperty] private bool isRamSuccess = true;

        public PcBoostViewModel(
            IOptimizationService optimizationService,
            ITelemetryService telemetryService,
            ILocalizationService localizationService,
            IBatchExecutionService batchService,
            ILauncher launcher,
            IDialogService dialogService,
            ISystemOperationCoordinator operationCoordinator,
            IFeedbackCoordinator? feedbackCoordinator = null)
        {
            _optimizationService = optimizationService;
            _telemetryService = telemetryService;
            _localizationService = localizationService;
            _batchService = batchService;
            _launcher = launcher;
            _dialogService = dialogService;
            _operationCoordinator = operationCoordinator;
            _feedbackCoordinator = feedbackCoordinator;

            _localizationService.LanguageChanged += OnLanguageChanged;
            UpdateLocalizedTexts();

            _ = InitializeStateAsync();
        }

        public void SetWindowActive(bool isActive)
        {
            if (_disposed || _isWindowActive == isActive) return;
            _isWindowActive = isActive;
            UpdateTelemetryPollingState();
        }

        [RelayCommand]
        private void SetSubTab(string tabKey)
        {
            if (tabKey is "power" or "cleaner" or "ram")
            {
                ActiveSubTab = tabKey;
                UpdateTelemetryPollingState();
            }
        }

        private void UpdateTelemetryPollingState()
        {
            if (_disposed || !_isWindowActive || ActiveSubTab != "ram")
            {
                StopTelemetryLoop();
                return;
            }

            RestartTelemetryLoop();
        }

        private void RestartTelemetryLoop()
        {
            StopTelemetryLoop();
            if (_disposed) return;

            _telemetryCts = new CancellationTokenSource();
            CancellationToken token = _telemetryCts.Token;
            _ = RefreshTelemetrySnapshotOnceAsync(token);
            _ = _telemetryService.StartMonitoring(OnTelemetryUpdated, token);
        }

        private void StopTelemetryLoop()
        {
            if (_telemetryCts == null) return;
            _telemetryCts.Cancel();
            _telemetryCts.Dispose();
            _telemetryCts = null;
        }

        private async Task RefreshTelemetrySnapshotOnceAsync(CancellationToken token)
        {
            try
            {
                var snap = await _telemetryService.GetSnapshotAsync();
                if (!token.IsCancellationRequested && !_disposed)
                {
                    OnTelemetryUpdated(snap);
                }
            }
            catch
            {
                // Ignore transient snapshot read errors
            }
        }

        private void OnLanguageChanged()
        {
            UpdateLocalizedTexts();
            if (_lastScannedSizes != null)
            {
                ApplyScannedSizes(_lastScannedSizes);
            }
            OnPropertyChanged(nameof(RamUsedGb));
            OnPropertyChanged(nameof(RamFreeGb));
            OnPropertyChanged(nameof(RamTotalGb));
            OnPropertyChanged(nameof(RamUsagePercentage));
        }

        private void UpdateLocalizedTexts()
        {
            PageTitle = _localizationService.Get("boostTitle");
            PageDesc = _localizationService.Get("boostDesc");

            TabPowerLabel = _localizationService.Get("boostTabPower");
            TabCleanerLabel = _localizationService.Get("boostTabCleaner");
            TabRamLabel = _localizationService.Get("boostTabRam");

            PowerSectionLabel = _localizationService.Get("boostPowerSection");
            PowerDescLabel = _localizationService.Get("boostPowerDesc");

            EcoTitleLabel = _localizationService.Get("boostEcoTitle");
            EcoDescLabel = _localizationService.Get("boostEcoDesc");
            EcoBullet1Label = _localizationService.Get("boostEcoBullet1");
            EcoBullet2Label = _localizationService.Get("boostEcoBullet2");
            EcoBullet3Label = _localizationService.Get("boostEcoBullet3");

            BalancedTitleLabel = _localizationService.Get("boostBalancedTitle");
            BalancedDescLabel = _localizationService.Get("boostBalancedDesc");
            BalancedBullet1Label = _localizationService.Get("boostBalancedBullet1");
            BalancedBullet2Label = _localizationService.Get("boostBalancedBullet2");
            BalancedBullet3Label = _localizationService.Get("boostBalancedBullet3");

            PerfTitleLabel = _localizationService.Get("boostPerfTitle");
            PerfDescLabel = _localizationService.Get("boostPerfDesc");
            PerfBullet1Label = _localizationService.Get("boostPerfBullet1");
            PerfBullet2Label = _localizationService.Get("boostPerfBullet2");
            PerfBullet3Label = _localizationService.Get("boostPerfBullet3");

            ActivateModeBtnLabel = _localizationService.Get("boostActivateBtn");
            ActiveModeBtnLabel = _localizationService.Get("boostActiveBtn");

            CleanerSectionLabel = _localizationService.Get("boostCleanerSection");
            CleanerDescLabel = _localizationService.Get("boostCleanerDesc");
            TotalFoundLabel = _localizationService.Get("boostTotalScanned");
            WinCacheLabel = _localizationService.Get("boostWinCache");
            TempFilesLabel = _localizationService.Get("boostTempFiles");
            UpdateCacheLabel = _localizationService.Get("boostUpdateCache");
            OldLogsLabel = _localizationService.Get("boostOldLogs");
            UnusedFilesLabel = _localizationService.Format("boostUnusedFilesFormat", UnusedDaysThreshold);
            RecycleBinLabel = _localizationService.Get("boostRecycleBin");
            RescanBtnLabel = _localizationService.Get("boostRescan");
            CleanSelectedBtnLabel = _localizationService.Get("boostCleanSelected");

            RamSectionLabel = _localizationService.Get("boostRamSection");
            RamInUseLabel = _localizationService.Get("boostRamInUse");
            RamFreeLabel = _localizationService.Get("boostRamFree");
            RamDescLabel = _localizationService.Get("boostRamDesc");
            CleanRamBtnLabel = _localizationService.Get("boostCleanRamBtn");
        }

        private async Task InitializeStateAsync()
        {
            try
            {
                var initial = await _telemetryService.GetSnapshotAsync();
                if (!_cts.IsCancellationRequested)
                {
                    OnTelemetryUpdated(initial);
                }
            }
            catch
            {
                // Ignore initial snapshot failure
            }

            try
            {
                string detected = await _optimizationService.DetectActivePowerProfileAsync(_cts.Token);
                if (!_cts.IsCancellationRequested)
                {
                    ActiveBoostMode = detected;
                }
            }
            catch
            {
                // Keep balanced fallback
            }

            await ScanCleanerAsync();
        }

        private void OnTelemetryUpdated(TelemetrySnapshot snapshot)
        {
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null || _cts.IsCancellationRequested) return;

            _ = dispatcher.BeginInvoke(() =>
            {
                if (_cts.IsCancellationRequested) return;
                RamUsagePercentage = snapshot.RamUsagePercentage;
                if (snapshot.RamUsedGB > 0) RamUsedGb = snapshot.RamUsedGB;
                if (snapshot.RamTotalGB > 0) RamTotalGb = snapshot.RamTotalGB;
                RamFreeGb = Math.Max(0, RamTotalGb - RamUsedGb);
            });
        }

        [RelayCommand(CanExecute = nameof(CanSelectPowerMode))]
        private async Task SelectPowerModeAsync(string profileId)
        {
            if (IsApplyingPowerMode || string.IsNullOrWhiteSpace(profileId)) return;

            if (string.Equals(ActiveBoostMode, profileId, StringComparison.OrdinalIgnoreCase))
            {
                PowerModeStatus = _localizationService.Format("boostAlreadyActiveFormat", GetProfileDisplayName(profileId));
                return;
            }

            using IDisposable? operationLease = await _operationCoordinator.TryAcquireAsync("PowerProfile");
            if (operationLease == null)
            {
                PowerModeStatus = _localizationService.Get("operationBusyMsg");
                return;
            }

            IsApplyingPowerMode = true;
            try
            {
                var result = await _optimizationService.ApplyPowerProfileAsync(profileId, cancellationToken: _cts.Token);
                if (result.Success)
                {
                    ActiveBoostMode = result.Profile;
                    PowerModeStatus = _localizationService.Format(
                        "boostPowerActivatedFormat",
                        GetProfileDisplayName(result.Profile),
                        result.ActiveGuid);
                    _feedbackCoordinator?.NotifyOptimizationApplied();
                }
                else
                {
                    PowerModeStatus = result.Message;
                }
            }
            catch (Exception ex)
            {
                PowerModeStatus = ex.Message;
            }
            finally
            {
                IsApplyingPowerMode = false;
            }
        }

        private string GetProfileDisplayName(string profileId) => profileId switch
        {
            "eco" => EcoTitleLabel,
            "performance" => PerfTitleLabel,
            _ => BalancedTitleLabel
        };

        [RelayCommand(CanExecute = nameof(CanInteractWithCleaner))]
        private async Task ScanCleanerAsync()
        {
            if (IsScanningCleaner || IsCleaningSystem) return;
            IsScanningCleaner = true;
            try
            {
                var sizes = await _optimizationService.ScanCleanerCategoriesAsync(UnusedDaysThreshold, _cts.Token);
                _lastScannedSizes = sizes;
                ApplyScannedSizes(sizes);
            }
            catch
            {
                // Keep previous scan totals if interrupted
            }
            finally
            {
                IsScanningCleaner = false;
            }
        }

        [RelayCommand(CanExecute = nameof(CanInteractWithCleaner))]
        private async Task CleanSystemAsync()
        {
            if (IsCleaningSystem || IsScanningCleaner) return;

            var categories = new List<string>();
            if (CleanWinCache) categories.Add("win_cache");
            if (CleanTempFiles) categories.Add("temp_files");
            if (CleanUpdateCache) categories.Add("update_cache");
            if (CleanOldLogs) categories.Add("old_logs");
            if (CleanUnusedFiles) categories.Add("unused_files");
            if (CleanRecycleBin) categories.Add("recycle_bin");

            if (categories.Count == 0)
            {
                IsCleanerSuccess = false;
                CleanerStatus = _localizationService.Get("boostSelectAtLeastOne");
                return;
            }

            if (CleanUpdateCache && !_batchService.IsAdministrator())
            {
                bool wantsElevate = _dialogService.Confirm(
                    _localizationService.Get("uacPromptElevateTitle"),
                    _localizationService.Get("uacPromptElevateCleanerMsg"),
                    DialogMessageType.Warning);

                if (wantsElevate)
                {
                    try
                    {
                        bool launched = Application.Current is App app
                            ? app.TryRelaunchAsAdministrator(_launcher)
                            : _launcher.RelaunchAsAdministrator();
                        if (launched) return;

                        _dialogService.Show(
                            _localizationService.Get("uacDialogTitle"),
                            _localizationService.Get("uacDeniedOrCancelled"),
                            DialogMessageType.Warning);
                    }
                    catch (Exception ex)
                    {
                        _dialogService.Show(_localizationService.Get("uacDialogTitle"), ex.Message, DialogMessageType.Error);
                    }
                    return;
                }
            }

            using IDisposable? operationLease = await _operationCoordinator.TryAcquireAsync("SystemCleaner");
            if (operationLease == null)
            {
                IsCleanerSuccess = false;
                CleanerStatus = _localizationService.Get("operationBusyMsg");
                return;
            }

            IsCleaningSystem = true;
            try
            {
                var res = await _optimizationService.CleanSelectedCategoriesAsync(categories, UnusedDaysThreshold, _cts.Token);
                _lastScannedSizes = res.ScannedSizesMb;
                ApplyScannedSizes(res.ScannedSizesMb);

                if (res.RequiresAdminSkipped)
                {
                    IsCleanerSuccess = false;
                    CleanerStatus = _localizationService.Format("boostCleanAdminSkippedFormat", res.FreedMb, res.DeletedFilesCount);
                }
                else
                {
                    IsCleanerSuccess = res.Success;
                    CleanerStatus = _localizationService.Format("boostCleanResultFormat", res.FreedMb, res.DeletedFilesCount);
                }

                if (res.Success && res.DeletedFilesCount > 0)
                {
                    _feedbackCoordinator?.NotifyOptimizationApplied();
                }
            }
            catch (Exception ex)
            {
                IsCleanerSuccess = false;
                CleanerStatus = ex.Message;
            }
            finally
            {
                IsCleaningSystem = false;
            }
        }

        [RelayCommand]
        private async Task CleanRamAsync()
        {
            if (IsCleaningRam) return;
            IsCleaningRam = true;
            try
            {
                var res = await _optimizationService.OptimizeRamDetailedAsync();
                IsRamSuccess = res.Success;
                if (!string.IsNullOrWhiteSpace(res.Message))
                {
                    RamStatus = res.Message;
                }
                else
                {
                    string processUnit = _localizationService.Get(
                        res.TrimmedProcesses == 1 ? "boostProcessSingular" : "boostProcessPlural");
                    RamStatus = res.Success
                        ? _localizationService.Format("boostRamResultFormat", res.Timestamp, res.FreedMb, res.TrimmedProcesses, processUnit)
                        : _localizationService.Get("trayRamErrorMsg");
                }

                if (res.Success)
                {
                    _feedbackCoordinator?.NotifyOptimizationApplied(allowDonationNudge: true);
                }
            }
            catch (Exception ex)
            {
                IsRamSuccess = false;
                RamStatus = ex.Message;
            }
            finally
            {
                IsCleaningRam = false;
            }
        }

        private void ApplyScannedSizes(Dictionary<string, double> sizes)
        {
            double winCache = sizes.GetValueOrDefault("win_cache");
            double tempFiles = sizes.GetValueOrDefault("temp_files");
            double updateCache = sizes.GetValueOrDefault("update_cache");
            double oldLogs = sizes.GetValueOrDefault("old_logs");
            double unusedFiles = sizes.GetValueOrDefault("unused_files");
            double recycleBin = sizes.GetValueOrDefault("recycle_bin");

            WinCacheSizeText = FormatSize(winCache);
            TempFilesSizeText = FormatSize(tempFiles);
            UpdateCacheSizeText = FormatSize(updateCache);
            OldLogsSizeText = FormatSize(oldLogs);
            UnusedFilesSizeText = FormatSize(unusedFiles);
            RecycleBinSizeText = FormatSize(recycleBin);

            double total = winCache + tempFiles + updateCache + oldLogs + unusedFiles + recycleBin;
            TotalScanSizeText = FormatSize(total);
        }

        private string FormatSize(double mb)
        {
            var culture = _localizationService.CurrentCulture;
            return mb >= 1024.0
                ? $"{(mb / 1024.0).ToString("F2", culture)} GB"
                : $"{mb.ToString("F1", culture)} MB";
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _localizationService.LanguageChanged -= OnLanguageChanged;
            StopTelemetryLoop();
            _cts.Cancel();
            _cts.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
