using System;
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
        [ObservableProperty] private string repositoryUrl = "https://github.com/Alyson256/Bitshift";
        [ObservableProperty] private string kofiUrl = "https://ko-fi.com/alyson256";
        [ObservableProperty] private string kofiStatusMessage = string.Empty;

        [ObservableProperty] private string archTitle = string.Empty;
        [ObservableProperty] private string platformLabel = string.Empty;
        [ObservableProperty] private string platformValue = string.Empty;
        [ObservableProperty] private string appVersionLabel = string.Empty;
        [ObservableProperty] private string appVersionValue = AppVersionProvider.DisplayVersion;
        [ObservableProperty] private string execModeLabel = string.Empty;
        [ObservableProperty] private string execModeValue = string.Empty;
        [ObservableProperty] private string licenseLabel = string.Empty;
        [ObservableProperty] private string licenseValue = string.Empty;
        [ObservableProperty] private string repoLabel = string.Empty;
        [ObservableProperty] private string repoShortLabel = string.Empty;

        [ObservableProperty] private string kofiTitle = string.Empty;
        [ObservableProperty] private string kofiDesc = string.Empty;
        [ObservableProperty] private string kofiOpenBtnLabel = string.Empty;
        [ObservableProperty] private string kofiCopyBtnLabel = string.Empty;

        private readonly ILauncher _launcher;
        private readonly IClipboardService _clipboardService;
        private readonly IDialogService _dialogService;
        private readonly IBatchExecutionService _batchService;
        private readonly ILocalizationService _localizationService;
        private bool _disposed;

        public AboutViewModel(
            ILauncher launcher,
            IClipboardService clipboardService,
            IDialogService dialogService,
            IBatchExecutionService batchService,
            ILocalizationService localizationService)
        {
            _launcher = launcher;
            _clipboardService = clipboardService;
            _dialogService = dialogService;
            _batchService = batchService;
            _localizationService = localizationService;

            _localizationService.LanguageChanged += UpdateLocalizedTexts;
            UpdateLocalizedTexts();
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
            RepoLabel = _localizationService.Get("aboutRepoLabel");
            RepoShortLabel = _localizationService.Get("aboutRepoShort");

            KofiTitle = _localizationService.Get("aboutKofiTitle");
            KofiDesc = _localizationService.Get("aboutKofiDesc");
            KofiOpenBtnLabel = _localizationService.Get("aboutKofiOpenBtn");
            KofiCopyBtnLabel = _localizationService.Get("aboutKofiCopyBtn");

            if (!string.IsNullOrEmpty(KofiStatusMessage) && KofiStatusMessage != KofiUrl)
            {
                KofiStatusMessage = _localizationService.Get("aboutKofiCopied");
            }
        }

        [RelayCommand]
        private void OpenRepository()
        {
            OpenUrl(RepositoryUrl);
        }

        [RelayCommand]
        private void OpenKofi()
        {
            OpenUrl(KofiUrl);
        }

        [RelayCommand]
        private void CopyKofiUrl()
        {
            KofiStatusMessage = _clipboardService.TryCopy(KofiUrl)
                ? _localizationService.Get("aboutKofiCopied")
                : KofiUrl;
        }

        private void OpenUrl(string url)
        {
            try
            {
                _launcher.OpenUrl(url);
            }
            catch (Exception ex)
            {
                _dialogService.Show("BITSHIFT", ex.Message, DialogMessageType.Error);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _localizationService.LanguageChanged -= UpdateLocalizedTexts;
            GC.SuppressFinalize(this);
        }
    }
}
