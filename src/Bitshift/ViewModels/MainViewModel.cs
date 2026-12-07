using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Bitshift.Models;
using Bitshift.Services;
using Bitshift.Services.Abstractions;

namespace Bitshift.ViewModels
{
    public partial class MainViewModel : ObservableObject, IDisposable
    {
        private readonly ILocalizationService _localizationService;
        private readonly IServiceProvider _serviceProvider;
        private readonly IWindowsThemeService _themeService;
        private readonly IBatchExecutionService _batchService;
        private readonly ISettingsService _settingsService;
        private readonly IUpdateCheckService _updateCheckService;
        private readonly ILauncher _launcher;
        private readonly IDialogService _dialogService;
        private readonly CancellationTokenSource _lifecycleCts = new();
        private UpdateCheckStatus _lastUpdateStatus = UpdateCheckStatus.Idle;
        private string _lastLatestVersion = AppVersionProvider.Version;
        private bool _disposed;

        [ObservableProperty]
        private string title = "BITSHIFT";

        [ObservableProperty]
        private ObservableObject currentViewModel;

        [ObservableProperty]
        private string dashboardLabel = "Dashboard";

        [ObservableProperty]
        private string pcBoostLabel = "PC Boost";

        [ObservableProperty]
        private string specsLabel = string.Empty;

        [ObservableProperty]
        private string tweaksLabel = string.Empty;

        [ObservableProperty]
        private string settingsLabel = string.Empty;

        [ObservableProperty]
        private string aboutLabel = string.Empty;

        [ObservableProperty]
        private string updatesLabel = string.Empty;

        [ObservableProperty]
        private string brandTaglineLabel = string.Empty;

        [ObservableProperty]
        private string updateStatusLabel = string.Empty;

        [ObservableProperty]
        private string updateMetaLabel = AppVersionProvider.DisplayVersion;

        [ObservableProperty]
        private string updateStatusCode = "up_to_date";

        [ObservableProperty]
        private bool hasUpdateAvailable;

        [ObservableProperty]
        private bool isCheckingUpdates;

        [ObservableProperty]
        private string openReleaseLabel = string.Empty;


        [ObservableProperty]
        private string sidebarProfileLabel = string.Empty;

        [ObservableProperty]
        private string sidebarColorLabel = string.Empty;

        [ObservableProperty]
        private string sidebarAdminBtnLabel = string.Empty;

        [ObservableProperty]
        private string sidebarAdminHintLabel = string.Empty;

        [ObservableProperty]
        private string collapseSidebarTooltip = "Collapse sidebar";

        [ObservableProperty]
        private string expandSidebarTooltip = "Expand sidebar";

        [ObservableProperty]
        private string latestReleaseUrl = "https://github.com/Alyson256/Bitshift/releases";

        [ObservableProperty]
        private string activeView = "dashboard";

        [ObservableProperty]
        private string accentColorHex = "#0078D4";

        [ObservableProperty]
        private bool isSidebarCollapsed;

        [ObservableProperty]
        private bool isAdministratorMode;

        [ObservableProperty]
        private string appStatusText = string.Empty;

        [ObservableProperty]
        private bool isPortuguese;

        [ObservableProperty]
        private bool isEnglish = true;

        [ObservableProperty]
        private bool isDarkMode = true;

        [ObservableProperty]
        private string themeStatusLabel = string.Empty;

        [ObservableProperty]
        private string currentVersion = AppVersionProvider.DisplayVersion;

        public MainViewModel(
            DashboardViewModel dashboardViewModel,
            ILocalizationService localizationService,
            IServiceProvider serviceProvider,
            IWindowsThemeService themeService,
            IBatchExecutionService batchService,
            ISettingsService settingsService,
            IUpdateCheckService updateCheckService,
            ILauncher launcher,
            IDialogService dialogService)
        {
            _localizationService = localizationService;
            _serviceProvider = serviceProvider;
            _themeService = themeService;
            _batchService = batchService;
            _settingsService = settingsService;
            _updateCheckService = updateCheckService;
            _launcher = launcher;
            _dialogService = dialogService;
            IsAdministratorMode = _batchService.IsAdministrator();
            CurrentVersion = $"v{_updateCheckService.CurrentVersion}";
            LatestReleaseUrl = $"{_updateCheckService.RepositoryUrl}/releases";

            _localizationService.LanguageChanged += OnLanguageChanged;
            _themeService.ThemeChanged += OnThemeChanged;
            SyncThemeAndLanguageState();
            UpdateLocalizedTexts();
            CurrentViewModel = dashboardViewModel;

            if (_settingsService.Current.AutoCheckUpdatesOnStartup)
            {
                _ = CheckUpdatesAsync();
            }
        }

        [RelayCommand]
        private void ReloadSystemAccentColor()
        {
            _themeService.ApplySystemAccentColor();
        }

        [RelayCommand]
        private void ToggleTheme()
        {
            _themeService.ToggleTheme();
            _settingsService.Update(s => s.IsDarkMode = _themeService.IsDarkMode);
        }

        private void OnThemeChanged()
        {
            SyncThemeAndLanguageState();
            UpdateLocalizedTexts();
        }

        private void OnLanguageChanged()
        {
            SyncThemeAndLanguageState();
            UpdateLocalizedTexts();
        }

        private void SyncThemeAndLanguageState()
        {
            IsPortuguese = _localizationService.CurrentLanguage == "pt";
            IsEnglish = _localizationService.CurrentLanguage == "en";
            IsDarkMode = _themeService.IsDarkMode;
            AccentColorHex = _themeService.AccentColorHex;
        }

        private void UpdateLocalizedTexts()
        {
            DashboardLabel = _localizationService.Get("overview");
            PcBoostLabel = "PC Boost";
            SpecsLabel = _localizationService.Get("systemSpecs");
            TweaksLabel = _localizationService.Get("systemTweaks");
            SettingsLabel = _localizationService.Get("settings");
            AboutLabel = _localizationService.Get("aboutAndSupport");
            UpdatesLabel = _localizationService.Get("checkUpdates");
            BrandTaglineLabel = string.Empty;
            SidebarProfileLabel = _localizationService.Get("sidebarProfile");
            SidebarColorLabel = _localizationService.Get("sidebarColor");
            SidebarAdminBtnLabel = _localizationService.Get("sidebarAdminBtn");
            CollapseSidebarTooltip = _localizationService.Get("collapseSidebar");
            ExpandSidebarTooltip = _localizationService.Get("expandSidebar");
            ThemeStatusLabel = _localizationService.Get(IsDarkMode ? "dark" : "light");
            AppStatusText = IsAdministratorMode
                ? _localizationService.Get("modeChipAdmin")
                : _localizationService.Get("modeChipStandard");
            SidebarAdminHintLabel = _localizationService.Get(
                IsAdministratorMode ? "adminHintActive" : "adminHintRequired");
            RefreshUpdateLabels();
        }

        private void RefreshUpdateLabels()
        {
            UpdateStatusCode = _lastUpdateStatus switch
            {
                UpdateCheckStatus.Checking => "checking",
                UpdateCheckStatus.UpdateAvailable => "update_available",
                UpdateCheckStatus.Error => "error",
                _ => "up_to_date"
            };

            UpdateStatusLabel = _lastUpdateStatus switch
            {
                UpdateCheckStatus.Checking => _localizationService.Get("checkingUpdates"),
                UpdateCheckStatus.UpdateAvailable => _localizationService.Get("updateAvailable"),
                UpdateCheckStatus.Error => _localizationService.Get("updateError"),
                _ => _localizationService.Get("upToDate")
            };

            OpenReleaseLabel = _lastUpdateStatus == UpdateCheckStatus.UpdateAvailable
                ? $"{_localizationService.Get("openRelease")} (v{_lastLatestVersion})"
                : _localizationService.Get("openRelease");

            UpdateMetaLabel = $"v{_updateCheckService.CurrentVersion}";
        }

        [RelayCommand]
        private async Task CheckUpdatesAsync()
        {
            if (IsCheckingUpdates || _disposed) return;

            IsCheckingUpdates = true;
            _lastUpdateStatus = UpdateCheckStatus.Checking;
            RefreshUpdateLabels();

            try
            {
                UpdateCheckResult result = await _updateCheckService.PingAsync(_lifecycleCts.Token);
                if (_disposed) return;

                _lastUpdateStatus = result.Status;
                _lastLatestVersion = result.LatestVersion;
                LatestReleaseUrl = result.ReleaseUrl;
                HasUpdateAvailable = result.Status == UpdateCheckStatus.UpdateAvailable;
                RefreshUpdateLabels();
            }
            catch
            {
                if (_disposed) return;
                _lastUpdateStatus = UpdateCheckStatus.Error;
                HasUpdateAvailable = false;
                RefreshUpdateLabels();
            }
            finally
            {
                if (!_disposed)
                {
                    IsCheckingUpdates = false;
                }
            }
        }

        [RelayCommand]
        private void OpenLatestRelease()
        {
            try
            {
                _launcher.OpenUrl(LatestReleaseUrl);
            }
            catch (Exception ex)
            {
                _dialogService.Show("BITSHIFT", ex.Message, DialogMessageType.Error);
            }
        }

        [RelayCommand]
        private void OpenKofi()
        {
            try
            {
                _launcher.OpenUrl("https://ko-fi.com/alyson256");
            }
            catch (Exception ex)
            {
                _dialogService.Show("BITSHIFT", ex.Message, DialogMessageType.Error);
            }
        }

        [RelayCommand]
        private void ToggleSidebar()
        {
            IsSidebarCollapsed = !IsSidebarCollapsed;
        }

        [RelayCommand]
        private void ToggleAdministratorMode()
        {
            if (_batchService.IsAdministrator())
            {
                IsAdministratorMode = true;
                AppStatusText = _localizationService.Get("modeChipAdmin");
                SidebarAdminHintLabel = _localizationService.Get("adminHintActive");
                _dialogService.Show(
                    _localizationService.Get("uacDialogTitle"),
                    _localizationService.Get("uacAlreadyAdmin"),
                    DialogMessageType.Information);
                return;
            }

            try
            {
                if (_launcher.RelaunchAsAdministrator())
                {
                    Application.Current?.Shutdown();
                }
                else
                {
                    IsAdministratorMode = _batchService.IsAdministrator();
                    AppStatusText = _localizationService.Get("modeChipStandard");
                    SidebarAdminHintLabel = _localizationService.Get("adminHintRequired");
                    _dialogService.Show(
                        _localizationService.Get("uacDialogTitle"),
                        _localizationService.Get("uacDeniedOrCancelled"),
                        DialogMessageType.Warning);
                }
            }
            catch (Exception ex)
            {
                IsAdministratorMode = _batchService.IsAdministrator();
                AppStatusText = _localizationService.Get("modeChipStandard");
                SidebarAdminHintLabel = _localizationService.Get("adminHintRequired");
                _dialogService.Show(_localizationService.Get("uacDialogTitle"), ex.Message, DialogMessageType.Error);
            }
        }

        [RelayCommand]
        private void ChangeLanguage(string langCode)
        {
            _settingsService.Update(s => s.Language = langCode);
            _localizationService.SetLanguage(langCode);
        }

        private bool _isWindowActive = true;

        public void SetWindowActive(bool isActive)
        {
            _isWindowActive = isActive;
            if (CurrentViewModel is DashboardViewModel dashboard)
            {
                dashboard.SetWindowActive(isActive);
            }
        }

        [RelayCommand]
        private void Navigate(string viewName)
        {
            ObservableObject? nextViewModel = viewName switch
            {
                "dashboard" => _serviceProvider.GetRequiredService<DashboardViewModel>(),
                "pcboost" => _serviceProvider.GetRequiredService<PcBoostViewModel>(),
                "tweaks" => _serviceProvider.GetRequiredService<CustomTweaksViewModel>(),
                "settings" => _serviceProvider.GetRequiredService<SettingsViewModel>(),
                "about" => _serviceProvider.GetRequiredService<AboutViewModel>(),
                _ => null
            };

            if (nextViewModel == null) return;

            if (!ReferenceEquals(CurrentViewModel, nextViewModel) && CurrentViewModel is IDisposable oldViewModel)
            {
                oldViewModel.Dispose();
            }

            if (nextViewModel is DashboardViewModel nextDashboard)
            {
                nextDashboard.SetWindowActive(_isWindowActive);
            }

            ActiveView = viewName;
            CurrentViewModel = nextViewModel;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _lifecycleCts.Cancel();
            _lifecycleCts.Dispose();
            _localizationService.LanguageChanged -= OnLanguageChanged;
            _themeService.ThemeChanged -= OnThemeChanged;
            GC.SuppressFinalize(this);
        }
    }
}
