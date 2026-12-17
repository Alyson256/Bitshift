using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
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
        private readonly HashSet<IDisposable> _activeViewModels = new();
        private readonly IWindowsThemeService _themeService;
        private readonly IBatchExecutionService _batchService;
        private readonly ISettingsService _settingsService;
        private readonly IUpdateCheckService _updateCheckService;
        private readonly ILauncher _launcher;
        private readonly IDialogService _dialogService;
        private readonly IFeedbackCoordinator? _feedbackCoordinator;
        private readonly CancellationTokenSource _lifecycleCts = new();
        private UpdateCheckStatus _lastUpdateStatus = UpdateCheckStatus.Idle;
        private string _lastLatestVersion = AppVersionProvider.Version;
        private bool _disposed;

        [ObservableProperty]
        private string title = "BitShift";

        [ObservableProperty]
        private ObservableObject currentViewModel;

        [ObservableProperty]
        private string dashboardLabel = "Dashboard";

        [ObservableProperty]
        private string pcBoostLabel = "PC Boost";

        [ObservableProperty]
        private string tweaksLabel = string.Empty;

        [ObservableProperty]
        private string settingsLabel = string.Empty;

        [ObservableProperty]
        private string aboutLabel = string.Empty;

        [ObservableProperty]
        private string updatesLabel = string.Empty;

        [ObservableProperty]
        private string updateStatusLabel = string.Empty;

        [ObservableProperty]
        private string updateStatusCode = "up_to_date";

        [ObservableProperty]
        private bool hasUpdateAvailable;

        [ObservableProperty]
        private bool isCheckingUpdates;

        [ObservableProperty]
        private string openReleaseLabel = string.Empty;

        [ObservableProperty]
        private string sidebarAdminHintLabel = string.Empty;

        [ObservableProperty]
        private string collapseSidebarTooltip = "Collapse sidebar";

        [ObservableProperty]
        private string expandSidebarTooltip = "Expand sidebar";

        [ObservableProperty]
        private string latestReleaseUrl = AppLinks.ReleasesUrl;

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
        private bool showKofiNudge;

        [ObservableProperty]
        private string kofiNudgeTitleLabel = string.Empty;

        [ObservableProperty]
        private string kofiNudgeBodyLabel = string.Empty;

        [ObservableProperty]
        private string kofiNudgeActionLabel = string.Empty;

        [ObservableProperty]
        private string kofiNudgeDismissLabel = string.Empty;

        [ObservableProperty]
        private string sidebarSupportLabel = "Support";

        [ObservableProperty]
        private string sidebarSupportTooltip = string.Empty;

        public MainViewModel(
            DashboardViewModel dashboardViewModel,
            ILocalizationService localizationService,
            IServiceProvider serviceProvider,
            IWindowsThemeService themeService,
            IBatchExecutionService batchService,
            ISettingsService settingsService,
            IUpdateCheckService updateCheckService,
            ILauncher launcher,
            IDialogService dialogService,
            IFeedbackCoordinator? feedbackCoordinator = null)
        {
            _localizationService = localizationService;
            _serviceProvider = serviceProvider;
            _themeService = themeService;
            _batchService = batchService;
            _settingsService = settingsService;
            _updateCheckService = updateCheckService;
            _launcher = launcher;
            _dialogService = dialogService;
            _feedbackCoordinator = feedbackCoordinator;
            IsAdministratorMode = _batchService.IsAdministrator();
            LatestReleaseUrl = $"{_updateCheckService.RepositoryUrl}/releases";

            _localizationService.LanguageChanged += OnLanguageChanged;
            _themeService.ThemeChanged += OnThemeChanged;
            _settingsService.SettingsChanged += OnSettingsChanged;
            if (_feedbackCoordinator != null)
            {
                _feedbackCoordinator.KofiNudgeRequested += OnKofiNudgeRequested;
            }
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

        private void OnSettingsChanged(AppSettings _)
        {
            UpdateSupportPreferenceLabels();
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
            TweaksLabel = _localizationService.Get("systemTweaks");
            SettingsLabel = _localizationService.Get("settings");
            AboutLabel = _localizationService.Get("aboutAndSupport");
            UpdatesLabel = _localizationService.Get("checkUpdates");
            CollapseSidebarTooltip = _localizationService.Get("collapseSidebar");
            ExpandSidebarTooltip = _localizationService.Get("expandSidebar");
            ThemeStatusLabel = _localizationService.Get(IsDarkMode ? "dark" : "light");
            AppStatusText = IsAdministratorMode
                ? _localizationService.Get("modeChipAdmin")
                : _localizationService.Get("modeChipStandard");
            SidebarAdminHintLabel = _localizationService.Get(
                IsAdministratorMode ? "adminHintActive" : "adminHintRequired");
            KofiNudgeTitleLabel = _localizationService.Get("kofiNudgeTitle");
            KofiNudgeBodyLabel = _localizationService.Get("kofiNudgeBody");
            KofiNudgeDismissLabel = _localizationService.Get("kofiNudgeDismiss");
            UpdateSupportPreferenceLabels();
            RefreshUpdateLabels();
        }

        private void UpdateSupportPreferenceLabels()
        {
            string? savedName = AppLinks.GetSupportPlatformDisplayName(_settingsService.Current.PreferredSupportPlatform);
            if (!string.IsNullOrEmpty(savedName))
            {
                SidebarSupportLabel = savedName;
                SidebarSupportTooltip = _localizationService.Format("sidebarSupportTooltipSavedFormat", savedName);
                KofiNudgeActionLabel = _localizationService.Format("supportActionSavedFormat", savedName);
            }
            else
            {
                SidebarSupportLabel = _localizationService.Get("sidebarSupportDefault");
                SidebarSupportTooltip = _localizationService.Get("sidebarSupportTooltipDefault");
                KofiNudgeActionLabel = _localizationService.Get("supportActionDefault");
            }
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
                _dialogService.Show("BitShift", ex.Message, DialogMessageType.Error);
            }
        }

        private void OnKofiNudgeRequested()
        {
            if (!_disposed)
            {
                ShowKofiNudge = true;
            }
        }

        [RelayCommand]
        private void DismissKofiNudge()
        {
            ShowKofiNudge = false;
        }

        [RelayCommand]
        private void OpenKofi()
        {
            ShowKofiNudge = false;
            string? preferredUrl = AppLinks.GetSupportPlatformUrl(_settingsService.Current.PreferredSupportPlatform);
            if (string.IsNullOrWhiteSpace(preferredUrl))
            {
                Navigate("about");
                return;
            }

            try
            {
                _launcher.OpenUrl(preferredUrl);
            }
            catch (Exception ex)
            {
                _dialogService.Show("BitShift", ex.Message, DialogMessageType.Error);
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
            else if (CurrentViewModel is PcBoostViewModel pcBoost)
            {
                pcBoost.SetWindowActive(isActive);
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

            if (CurrentViewModel is DashboardViewModel oldDashboard)
            {
                oldDashboard.SetWindowActive(false);
            }
            else if (CurrentViewModel is PcBoostViewModel oldPcBoost)
            {
                oldPcBoost.SetWindowActive(false);
            }

            if (nextViewModel is IDisposable disposableVm)
            {
                _activeViewModels.Add(disposableVm);
            }

            if (nextViewModel is DashboardViewModel nextDashboard)
            {
                nextDashboard.SetWindowActive(_isWindowActive);
            }
            else if (nextViewModel is PcBoostViewModel nextPcBoost)
            {
                nextPcBoost.SetWindowActive(_isWindowActive);
            }

            ActiveView = viewName;
            CurrentViewModel = nextViewModel;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            foreach (var vm in _activeViewModels)
            {
                vm.Dispose();
            }
            _activeViewModels.Clear();
            _lifecycleCts.Cancel();
            _lifecycleCts.Dispose();
            _localizationService.LanguageChanged -= OnLanguageChanged;
            _themeService.ThemeChanged -= OnThemeChanged;
            _settingsService.SettingsChanged -= OnSettingsChanged;
            if (_feedbackCoordinator != null)
            {
                _feedbackCoordinator.KofiNudgeRequested -= OnKofiNudgeRequested;
            }
            GC.SuppressFinalize(this);
        }
    }
}
