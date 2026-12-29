using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Bitshift.Services;
using Bitshift.Services.Abstractions;

namespace Bitshift.ViewModels
{
    public partial class AboutViewModel : ObservableObject, IDisposable
    {
        [ObservableProperty] private string pageTitle = string.Empty;
        [ObservableProperty] private string pageSubtitle = string.Empty;
        [ObservableProperty] private string repositoryUrl = AppLinks.RepositoryUrl;
        [ObservableProperty] private string kofiUrl = AppLinks.KofiUrl;
        [ObservableProperty] private string airtmUrl = AppLinks.AirtmUrl;
        [ObservableProperty] private string livePixUrl = AppLinks.LivePixUrl;

        [ObservableProperty] private string archTitle = string.Empty;
        [ObservableProperty] private string platformLabel = string.Empty;
        [ObservableProperty] private string platformValue = string.Empty;
        [ObservableProperty] private string appVersionLabel = string.Empty;
        [ObservableProperty] private string appVersionValue = AppVersionProvider.DisplayVersion;
        [ObservableProperty] private string execModeLabel = string.Empty;
        [ObservableProperty] private string execModeValue = string.Empty;
        [ObservableProperty] private string licenseLabel = string.Empty;
        [ObservableProperty] private string licenseValue = string.Empty;
        [ObservableProperty] private string scriptIntegrityLabel = string.Empty;
        [ObservableProperty] private string scriptIntegrityValue = string.Empty;
        [ObservableProperty] private bool isScriptIntegrityValid = true;
        [ObservableProperty] private string binaryShaLabel = string.Empty;
        [ObservableProperty] private string binaryShaDisplay = string.Empty;
        [ObservableProperty] private string binaryShaFull = string.Empty;
        [ObservableProperty] private string binaryShaTooltip = string.Empty;
        [ObservableProperty] private string repoLabel = string.Empty;
        [ObservableProperty] private string repoShortLabel = string.Empty;

        [ObservableProperty] private string supportTitle = string.Empty;
        [ObservableProperty] private string supportDesc = string.Empty;
        [ObservableProperty] private string openSourceNotice = string.Empty;
        [ObservableProperty] private bool isLivePixRecommended;
        [ObservableProperty] private bool isKofiRecommended;
        [ObservableProperty] private bool isAirtmRecommended;

        [ObservableProperty] private string feedbackBtnLabel = string.Empty;
        [ObservableProperty] private string feedbackTooltipLabel = string.Empty;
        [ObservableProperty] private bool canSubmitFeedback;

        private readonly ILauncher _launcher;
        private readonly IClipboardService _clipboardService;
        private readonly IDialogService _dialogService;
        private readonly IBatchExecutionService _batchService;
        private readonly ILocalizationService _localizationService;
        private readonly ISettingsService? _settingsService;
        private readonly IFeedbackCoordinator? _feedbackCoordinator;
        private readonly CancellationTokenSource _disposeCts = new();
        private ScriptIntegrityReport? _cachedIntegrityReport;
        private BinaryFingerprint? _cachedFingerprint;
        private bool _binaryHashCopied;
        private bool _disposed;

        public AboutViewModel(
            ILauncher launcher,
            IClipboardService clipboardService,
            IDialogService dialogService,
            IBatchExecutionService batchService,
            ILocalizationService localizationService,
            ISettingsService? settingsService = null,
            IFeedbackCoordinator? feedbackCoordinator = null)
        {
            _launcher = launcher;
            _clipboardService = clipboardService;
            _dialogService = dialogService;
            _batchService = batchService;
            _localizationService = localizationService;
            _settingsService = settingsService;
            _feedbackCoordinator = feedbackCoordinator;

            canSubmitFeedback = FeedbackPromptPolicy.CanSubmitFeedback(
                _settingsService?.Current ?? new Models.AppSettings(),
                DateTime.UtcNow);
            if (_settingsService != null)
            {
                _settingsService.SettingsChanged += OnSettingsChanged;
            }

            _localizationService.LanguageChanged += UpdateLocalizedTexts;
            UpdateLocalizedTexts();
            _ = RefreshIntegrityStatusAsync();
        }

        private void OnSettingsChanged(Models.AppSettings settings)
        {
            CanSubmitFeedback = FeedbackPromptPolicy.CanSubmitFeedback(settings, DateTime.UtcNow);
            UpdateRecommendationHighlights();
        }

        private void UpdateLocalizedTexts()
        {
            PageTitle = _localizationService.Get("aboutTitle");
            PageSubtitle = _localizationService.Get("aboutSubtitle");

            ArchTitle = _localizationService.Get("aboutArchTitle");
            PlatformLabel = _localizationService.Get("aboutPlatformLabel");
            PlatformValue = _localizationService.Get("aboutPlatformValue");
            AppVersionLabel = _localizationService.Get("aboutAppVersionLabel");
            AppVersionValue = AppVersionProvider.DisplayVersion;
            ExecModeLabel = _localizationService.Get("aboutExecModeLabel");
            ExecModeValue = _localizationService.Get(_batchService.IsAdministrator() ? "aboutExecAdmin" : "aboutExecStandard");
            LicenseLabel = _localizationService.Get("aboutLicenseLabel");
            LicenseValue = _localizationService.Get("aboutLicenseValue");
            ScriptIntegrityLabel = _localizationService.Get("aboutScriptIntegrityLabel");
            BinaryShaLabel = _localizationService.Get("aboutBinaryShaLabel");
            RepoLabel = _localizationService.Get("aboutRepoLabel");
            RepoShortLabel = _localizationService.Get("aboutRepoShort");

            ApplyCachedIntegrityDisplay();

            SupportTitle = _localizationService.Get("aboutSupportTitle");
            SupportDesc = _localizationService.Get("aboutSupportDesc");
            OpenSourceNotice = _localizationService.Get("aboutOpenSourceNotice");
            FeedbackBtnLabel = _localizationService.Get("aboutFeedbackBtn");
            FeedbackTooltipLabel = _localizationService.Get("aboutFeedbackTooltip");

            UpdateRecommendationHighlights();
        }

        private void UpdateRecommendationHighlights()
        {
            string? saved = _settingsService?.Current.PreferredSupportPlatform?.Trim().ToLowerInvariant();
            if (AppLinks.GetSupportPlatformDisplayName(saved) != null)
            {
                IsLivePixRecommended = saved == AppLinks.PlatformLivePix;
                IsKofiRecommended = saved == AppLinks.PlatformKofi;
                IsAirtmRecommended = saved == AppLinks.PlatformAirtm;
                return;
            }

            bool isPt = string.Equals(_localizationService.CurrentLanguage, "pt", StringComparison.OrdinalIgnoreCase);
            IsLivePixRecommended = isPt;
            IsKofiRecommended = !isPt;
            IsAirtmRecommended = !isPt;
        }

        [RelayCommand]
        private void OpenFeedback()
        {
            if (!CanSubmitFeedback) return;
            _feedbackCoordinator?.OpenFeedbackDialog();
        }

        [RelayCommand]
        private void OpenRepository() => OpenUrl(RepositoryUrl);

        [RelayCommand]
        private void CopyBinarySha()
        {
            if (string.IsNullOrWhiteSpace(BinaryShaFull)) return;
            if (_clipboardService.TryCopy(BinaryShaFull))
            {
                _binaryHashCopied = true;
                UpdateBinaryShaDisplay(_cachedFingerprint?.FileName);
            }
        }

        public async Task RefreshIntegrityStatusAsync()
        {
            CancellationToken ct = _disposeCts.Token;
            string configuredScriptsDir = _batchService.GetScriptsDirectory();

            try
            {
                var (report, fp) = await Task.Run(() =>
                {
                    string scriptsDir = ScriptIntegrityGuard.ResolveScriptsDirectory(configuredScriptsDir);
                    ScriptIntegrityReport r = ScriptIntegrityGuard.VerifyAllScripts(scriptsDir);
                    BinaryFingerprint f = ScriptIntegrityGuard.GetCurrentBinaryFingerprint();
                    return (r, f);
                }, ct);

                if (_disposed || ct.IsCancellationRequested) return;

                _cachedIntegrityReport = report;
                _cachedFingerprint = fp;

                var dispatcher = Application.Current?.Dispatcher;
                if (dispatcher != null && !dispatcher.HasShutdownStarted)
                {
                    _ = dispatcher.BeginInvoke(() =>
                    {
                        if (!_disposed) ApplyCachedIntegrityDisplay();
                    });
                }
                else
                {
                    ApplyCachedIntegrityDisplay();
                }
            }
            catch (OperationCanceledException)
            {
            }
        }

        private void ApplyCachedIntegrityDisplay()
        {
            if (_cachedIntegrityReport != null)
            {
                IsScriptIntegrityValid = _cachedIntegrityReport.IsValid;
                ScriptIntegrityValue = _cachedIntegrityReport.IsValid
                    ? _localizationService.Format("aboutScriptIntegrityOkFormat", _cachedIntegrityReport.VerifiedCount, _cachedIntegrityReport.TotalCount)
                    : _localizationService.Format("aboutScriptIntegrityFailFormat", _cachedIntegrityReport.FailedScript ?? "Scripts");
            }
            else
            {
                ScriptIntegrityValue = _localizationService.Get("checkingUpdates");
            }

            if (_cachedFingerprint != null)
            {
                BinaryShaFull = _cachedFingerprint.Sha256Hex;
                UpdateBinaryShaDisplay(_cachedFingerprint.FileName);
            }
            else
            {
                BinaryShaDisplay = _localizationService.Get("checkingUpdates");
            }
        }

        private void UpdateBinaryShaDisplay(string? binaryFileName = null)
        {
            if (string.IsNullOrWhiteSpace(BinaryShaFull) || BinaryShaFull.Length < 24)
            {
                BinaryShaDisplay = _localizationService.Get("aboutBinaryShaUnavailable");
                BinaryShaTooltip = BinaryShaDisplay;
                return;
            }

            string shortHex = $"{BinaryShaFull[..10]}...{BinaryShaFull[^10..]}";
            BinaryShaDisplay = _binaryHashCopied
                ? _localizationService.Format("aboutBinaryShaCopiedFormat", shortHex)
                : shortHex;

            string fileName = binaryFileName ?? "Bitshift.exe";
            BinaryShaTooltip = _localizationService.Format("aboutBinaryShaTooltipFormat", fileName, BinaryShaFull);
        }

        [RelayCommand]
        private void OpenLivePix() => SelectAndOpenSupportPlatform(AppLinks.PlatformLivePix, LivePixUrl);

        [RelayCommand]
        private void OpenKofi() => SelectAndOpenSupportPlatform(AppLinks.PlatformKofi, KofiUrl);

        [RelayCommand]
        private void OpenAirtm() => SelectAndOpenSupportPlatform(AppLinks.PlatformAirtm, AirtmUrl);

        private void SelectAndOpenSupportPlatform(string platformId, string url)
        {
            _settingsService?.Update(s => s.PreferredSupportPlatform = platformId);
            OpenUrl(url);
        }

        private void OpenUrl(string url)
        {
            try
            {
                _launcher.OpenUrl(url);
            }
            catch (Exception ex)
            {
                _dialogService.Show("BitShift", ex.Message, DialogMessageType.Error);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _disposeCts.Cancel();
            _disposeCts.Dispose();
            if (_settingsService != null)
            {
                _settingsService.SettingsChanged -= OnSettingsChanged;
            }
            _localizationService.LanguageChanged -= UpdateLocalizedTexts;
            GC.SuppressFinalize(this);
        }
    }
}
