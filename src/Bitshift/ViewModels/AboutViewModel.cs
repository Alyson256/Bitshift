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
        [ObservableProperty] private string appVersion = string.Empty;
        [ObservableProperty] private string targetFramework = "C# 13 • .NET 10 (net10.0-windows)";
        [ObservableProperty] private string authorName = "Alyson Araújo";
        [ObservableProperty] private string repositoryUrl = "https://github.com/Alyson256/Bitshift";
        [ObservableProperty] private string kofiUrl = "https://ko-fi.com/alyson256";
        [ObservableProperty] private string kofiStatusMessage = string.Empty;

        [ObservableProperty] private string stackSectionLabel = string.Empty;
        [ObservableProperty] private string coreTitle = string.Empty;
        [ObservableProperty] private string coreDesc = string.Empty;
        [ObservableProperty] private string coreBullet1 = string.Empty;
        [ObservableProperty] private string coreBullet2 = string.Empty;
        [ObservableProperty] private string interopTitle = string.Empty;
        [ObservableProperty] private string interopDesc = string.Empty;
        [ObservableProperty] private string interopBullet1 = string.Empty;
        [ObservableProperty] private string interopBullet2 = string.Empty;

        [ObservableProperty] private string methodSectionLabel = string.Empty;
        [ObservableProperty] private string p1Title = string.Empty;
        [ObservableProperty] private string p1Desc = string.Empty;
        [ObservableProperty] private string p2Title = string.Empty;
        [ObservableProperty] private string p2Desc = string.Empty;
        [ObservableProperty] private string p3Title = string.Empty;
        [ObservableProperty] private string p3Desc = string.Empty;
        [ObservableProperty] private string p4Title = string.Empty;
        [ObservableProperty] private string p4Desc = string.Empty;

        [ObservableProperty] private string repoTitle = string.Empty;
        [ObservableProperty] private string repoDesc = string.Empty;
        [ObservableProperty] private string repoBtnLabel = string.Empty;
        [ObservableProperty] private string kofiTitle = string.Empty;
        [ObservableProperty] private string kofiDesc = string.Empty;
        [ObservableProperty] private string kofiOpenBtnLabel = string.Empty;
        [ObservableProperty] private string kofiCopyBtnLabel = string.Empty;

        private readonly ILauncher _launcher;
        private readonly IClipboardService _clipboardService;
        private readonly IDialogService _dialogService;
        private readonly ILocalizationService _localizationService;
        private bool _disposed;

        public AboutViewModel(
            ILauncher launcher,
            IClipboardService clipboardService,
            IDialogService dialogService,
            ILocalizationService localizationService)
        {
            _launcher = launcher;
            _clipboardService = clipboardService;
            _dialogService = dialogService;
            _localizationService = localizationService;

            _localizationService.LanguageChanged += UpdateLocalizedTexts;
            UpdateLocalizedTexts();
        }

        private void UpdateLocalizedTexts()
        {
            PageTitle = _localizationService.Get("aboutTitle");
            PageSubtitle = _localizationService.Get("aboutSubtitle");
            AppVersion = _localizationService.Format("aboutVersionProdFormat", AppVersionProvider.DisplayVersion);

            StackSectionLabel = _localizationService.Get("aboutStackSection");
            CoreTitle = _localizationService.Get("aboutCoreTitle");
            CoreDesc = _localizationService.Get("aboutCoreDesc");
            CoreBullet1 = _localizationService.Get("aboutCoreBullet1");
            CoreBullet2 = _localizationService.Get("aboutCoreBullet2");

            InteropTitle = _localizationService.Get("aboutInteropTitle");
            InteropDesc = _localizationService.Get("aboutInteropDesc");
            InteropBullet1 = _localizationService.Get("aboutInteropBullet1");
            InteropBullet2 = _localizationService.Get("aboutInteropBullet2");

            MethodSectionLabel = _localizationService.Get("aboutMethodSection");
            P1Title = _localizationService.Get("aboutP1Title");
            P1Desc = _localizationService.Get("aboutP1Desc");
            P2Title = _localizationService.Get("aboutP2Title");
            P2Desc = _localizationService.Get("aboutP2Desc");
            P3Title = _localizationService.Get("aboutP3Title");
            P3Desc = _localizationService.Get("aboutP3Desc");
            P4Title = _localizationService.Get("aboutP4Title");
            P4Desc = _localizationService.Get("aboutP4Desc");

            RepoTitle = _localizationService.Get("aboutRepoTitle");
            RepoDesc = _localizationService.Get("aboutRepoDesc");
            RepoBtnLabel = _localizationService.Get("aboutRepoBtn");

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
