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
        private readonly CancellationTokenSource _cts = new();
        private bool _disposed;

        [ObservableProperty] private string pageTitle = "PC Boost";
        [ObservableProperty] private string pageDesc = string.Empty;

        // ── Localized Section & Card Labels ──
        [ObservableProperty] private string powerSectionLabel = string.Empty;
        [ObservableProperty] private string ecoTitleLabel = string.Empty;
        [ObservableProperty] private string ecoDescLabel = string.Empty;
        [ObservableProperty] private string ecoBtnLabel = string.Empty;
        [ObservableProperty] private string balancedTitleLabel = string.Empty;
        [ObservableProperty] private string balancedDescLabel = string.Empty;
        [ObservableProperty] private string balancedBtnLabel = string.Empty;
        [ObservableProperty] private string perfTitleLabel = string.Empty;
        [ObservableProperty] private string perfDescLabel = string.Empty;
        [ObservableProperty] private string perfBtnLabel = string.Empty;
        [ObservableProperty] private string activeBadgeLabel = "ACTIVE";

        [ObservableProperty] private string cleanerSectionLabel = string.Empty;
        [ObservableProperty] private string totalFoundLabel = string.Empty;
        [ObservableProperty] private string winCacheLabel = string.Empty;
        [ObservableProperty] private string tempFilesLabel = string.Empty;
        [ObservableProperty] private string updateCacheLabel = string.Empty;
        [ObservableProperty] private string oldLogsLabel = string.Empty;
        [ObservableProperty] private string unusedFilesLabel = string.Empty;
        [ObservableProperty] private string thresholdLabel = string.Empty;
        [ObservableProperty] private string rescanBtnLabel = string.Empty;
        [ObservableProperty] private string cleanSelectedBtnLabel = string.Empty;

        [ObservableProperty] private string ramSectionLabel = string.Empty;
        [ObservableProperty] private string ramInUseLabel = string.Empty;
        [ObservableProperty] private string ramFreeLabel = string.Empty;
        [ObservableProperty] private string ramDescLabel = string.Empty;
        [ObservableProperty] private string cleanRamBtnLabel = string.Empty;

        // Active boost power profile ("eco" | "balanced" | "performance")
        [ObservableProperty] private string activeBoostMode = "balanced";
        [ObservableProperty] private bool isApplyingPowerMode;
        [ObservableProperty] private string powerModeStatus = string.Empty;

        // Cleaner state
        [ObservableProperty] private bool cleanWinCache = true;
        [ObservableProperty] private bool cleanTempFiles = true;
        [ObservableProperty] private bool cleanUpdateCache;
        [ObservableProperty] private bool cleanOldLogs = true;
        [ObservableProperty] private bool cleanUnusedFiles = true;
        [ObservableProperty] private int unusedDaysThreshold = 30;

        [ObservableProperty] private string winCacheSizeText = "0.0 MB";
        [ObservableProperty] private string tempFilesSizeText = "0.0 MB";
        [ObservableProperty] private string updateCacheSizeText = "0.0 MB";
        [ObservableProperty] private string oldLogsSizeText = "0.0 MB";
        [ObservableProperty] private string unusedFilesSizeText = "0.0 MB";
        [ObservableProperty] private string totalScanSizeText = "0.0 MB";

        [ObservableProperty] private bool isScanningCleaner;
        [ObservableProperty] private bool isCleaningSystem;
        [ObservableProperty] private string cleanerStatus = string.Empty;

        // RAM optimizer state
        [ObservableProperty] private double ramUsagePercentage;
        [ObservableProperty] private double ramUsedGb;
        [ObservableProperty] private double ramFreeGb;
        [ObservableProperty] private double ramTotalGb;
        [ObservableProperty] private bool isCleaningRam;
        [ObservableProperty] private string ramStatus = string.Empty;

        public PcBoostViewModel(
            IOptimizationService optimizationService,
            ITelemetryService telemetryService,
            ILocalizationService localizationService)
        {
            _optimizationService = optimizationService;
            _telemetryService = telemetryService;
            _localizationService = localizationService;

            _localizationService.LanguageChanged += UpdateLocalizedTexts;
            UpdateLocalizedTexts();

            _telemetryService.StartMonitoring(OnTelemetryUpdated, _cts.Token);
            _ = InitializeStateAsync();
        }

        private void UpdateLocalizedTexts()
        {
            bool isPt = _localizationService.CurrentLanguage == "pt";
            PageTitle = "PC Boost";
            PageDesc = isPt
                ? "Modos de energia do sistema, limpeza de arquivos datados/temporários e otimização imediata de RAM."
                : "System power modes, dated/temporary files cleanup, and instant RAM optimization.";

            PowerSectionLabel = isPt ? "MODOS DE ENERGIA DO SISTEMA" : "SYSTEM POWER MODES";
            EcoTitleLabel = isPt ? "Economia (Eco)" : "Power Saver (Eco)";
            EcoDescLabel = isPt
                ? "Reduz consumo energético e clocks ociosos mantendo responsividade estável."
                : "Reduces power draw and idle clocks while keeping smooth responsiveness.";
            EcoBtnLabel = isPt ? "Ativar Eco" : "Activate Eco";

            BalancedTitleLabel = isPt ? "Equilibrado" : "Balanced";
            BalancedDescLabel = isPt
                ? "Equilíbrio dinâmico padrão do Windows entre desempenho e eficiência."
                : "Windows default dynamic balance between performance and efficiency.";
            BalancedBtnLabel = isPt ? "Ativar Equilibrado" : "Activate Balanced";

            PerfTitleLabel = isPt ? "Alto Desempenho" : "High Performance";
            PerfDescLabel = isPt
                ? "Prioriza máxima frequência de CPU e menor latência de resposta."
                : "Prioritizes maximum CPU frequency and lowest response latency.";
            PerfBtnLabel = isPt ? "Ativar Alto Desempenho" : "Activate High Perf";
            ActiveBadgeLabel = isPt ? "ATIVO" : "ACTIVE";

            CleanerSectionLabel = isPt ? "LIMPEZA DE ARQUIVOS DATADOS E CACHE" : "DATED FILES & CACHE CLEANUP";
            TotalFoundLabel = isPt ? "Total analisado:" : "Total scanned:";
            WinCacheLabel = isPt
                ? "Cache do Windows (Prefetch, D3DSCache, Miniaturas)"
                : "Windows Cache (Prefetch, D3DSCache, Thumbnails)";
            TempFilesLabel = isPt
                ? "Arquivos Temporários (%TEMP% e Windows\\Temp)"
                : "Temporary Files (%TEMP% and Windows\\Temp)";
            UpdateCacheLabel = isPt
                ? "Cache do Windows Update (SoftwareDistribution)"
                : "Windows Update Cache (SoftwareDistribution)";
            OldLogsLabel = isPt
                ? "Logs Antigos e Relatórios de Falha (WER / CrashDumps)"
                : "Old Logs & Crash Reports (WER / CrashDumps)";
            UnusedFilesLabel = isPt
                ? $"Arquivos Inativos / Datados (Downloads & Temp > {UnusedDaysThreshold} dias)"
                : $"Dated / Inactive Files (Downloads & Temp > {UnusedDaysThreshold} days)";
            ThresholdLabel = isPt ? "Idade mínima:" : "Min age:";
            RescanBtnLabel = isPt ? "Reanalisar" : "Rescan";
            CleanSelectedBtnLabel = isPt ? "Limpar Selecionados" : "Clean Selected";

            RamSectionLabel = isPt ? "OTIMIZAÇÃO DE MEMÓRIA RAM" : "RAM MEMORY OPTIMIZATION";
            RamInUseLabel = isPt ? "Em uso" : "In use";
            RamFreeLabel = isPt ? "Livre" : "Free";
            RamDescLabel = isPt
                ? "Reduz o working set de processos em segundo plano (EmptyWorkingSet) sem fechar aplicativos."
                : "Trims background process working sets (EmptyWorkingSet) without closing open apps.";
            CleanRamBtnLabel = isPt ? "Limpar RAM" : "Clean RAM";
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

        [RelayCommand]
        private async Task SetUnusedDaysThresholdAsync(string daysText)
        {
            if (!int.TryParse(daysText, out int days) || days == UnusedDaysThreshold) return;
            UnusedDaysThreshold = days;
            UpdateLocalizedTexts();
            await ScanCleanerAsync();
        }

        [RelayCommand]
        private async Task SelectPowerModeAsync(string profileId)
        {
            if (IsApplyingPowerMode || string.IsNullOrWhiteSpace(profileId)) return;

            IsApplyingPowerMode = true;
            try
            {
                var result = await _optimizationService.ApplyPowerProfileAsync(profileId, cancellationToken: _cts.Token);
                if (result.Success)
                {
                    ActiveBoostMode = result.Profile;
                    PowerModeStatus = _localizationService.CurrentLanguage == "pt"
                        ? $"Modo '{result.Profile}' ativado ({result.ActiveGuid})."
                        : $"Profile '{result.Profile}' activated ({result.ActiveGuid}).";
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

        [RelayCommand]
        private async Task ScanCleanerAsync()
        {
            if (IsScanningCleaner) return;
            IsScanningCleaner = true;
            try
            {
                var sizes = await _optimizationService.ScanCleanerCategoriesAsync(UnusedDaysThreshold, _cts.Token);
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

        [RelayCommand]
        private async Task CleanSystemAsync()
        {
            if (IsCleaningSystem) return;

            var categories = new List<string>();
            if (CleanWinCache) categories.Add("win_cache");
            if (CleanTempFiles) categories.Add("temp_files");
            if (CleanUpdateCache) categories.Add("update_cache");
            if (CleanOldLogs) categories.Add("old_logs");
            if (CleanUnusedFiles) categories.Add("unused_files");

            if (categories.Count == 0)
            {
                CleanerStatus = _localizationService.CurrentLanguage == "pt"
                    ? "Selecione ao menos uma categoria para limpar."
                    : "Select at least one category to clean.";
                return;
            }

            IsCleaningSystem = true;
            try
            {
                var res = await _optimizationService.CleanSelectedCategoriesAsync(categories, UnusedDaysThreshold, _cts.Token);
                ApplyScannedSizes(res.ScannedSizesMb);
                CleanerStatus = _localizationService.CurrentLanguage == "pt"
                    ? $"Limpeza concluída: {res.FreedMb:F1} MB liberados ({res.DeletedFilesCount} arquivo(s))."
                    : $"Cleanup finished: {res.FreedMb:F1} MB freed ({res.DeletedFilesCount} file(s)).";
            }
            catch (Exception ex)
            {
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
                RamStatus = res.Success
                    ? (_localizationService.CurrentLanguage == "pt"
                        ? $"RAM otimizada ({res.Timestamp}): {res.FreedMb:F1} MB liberados em {res.TrimmedProcesses} processos."
                        : $"RAM optimized ({res.Timestamp}): {res.FreedMb:F1} MB freed across {res.TrimmedProcesses} processes.")
                    : _localizationService.Get("trayRamErrorMsg");
            }
            catch (Exception ex)
            {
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

            WinCacheSizeText = FormatSize(winCache);
            TempFilesSizeText = FormatSize(tempFiles);
            UpdateCacheSizeText = FormatSize(updateCache);
            OldLogsSizeText = FormatSize(oldLogs);
            UnusedFilesSizeText = FormatSize(unusedFiles);

            double total = winCache + tempFiles + updateCache + oldLogs + unusedFiles;
            TotalScanSizeText = FormatSize(total);
        }

        private static string FormatSize(double mb)
        {
            return mb >= 1024.0 ? $"{mb / 1024.0:F2} GB" : $"{mb:F1} MB";
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _localizationService.LanguageChanged -= UpdateLocalizedTexts;
            _cts.Cancel();
            _cts.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
