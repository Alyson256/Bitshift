using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Windows;
using Bitshift.Services;
using Bitshift.Services.Abstractions;

namespace Bitshift.ViewModels
{
    public partial class SettingsViewModel : ObservableObject, IDisposable
    {
        private readonly ISettingsService _settingsService;
        private readonly ILocalizationService _localizationService;
        private readonly IWindowsThemeService _themeService;
        private bool _isSyncing;
        private bool _disposed;

        [ObservableProperty]
        private string pageTitle = string.Empty;

        [ObservableProperty]
        private string pageDesc = string.Empty;

        [ObservableProperty]
        private string traySectionTitle = string.Empty;

        [ObservableProperty]
        private string minimizeToTrayTitle = string.Empty;

        [ObservableProperty]
        private string minimizeToTrayDesc = string.Empty;

        [ObservableProperty]
        private string showTrayNotificationTitle = string.Empty;

        [ObservableProperty]
        private string showTrayNotificationDesc = string.Empty;

        [ObservableProperty]
        private string generalSectionTitle = string.Empty;

        [ObservableProperty]
        private string accentTitle = string.Empty;

        [ObservableProperty]
        private string accentDesc = string.Empty;

        [ObservableProperty]
        private string accentColorHex = "#0078D4";

        [ObservableProperty]
        private bool isUsingWindowsAccent = true;

        [ObservableProperty]
        private string reloadAccentLabel = string.Empty;

        [ObservableProperty]
        private string resetDefaultsLabel = string.Empty;

        [ObservableProperty]
        private string testMinimizeLabel = string.Empty;

        [ObservableProperty]
        private bool minimizeToTray;

        [ObservableProperty]
        private bool showTrayNotificationOnMinimize;

        [ObservableProperty]
        private string autoCheckUpdatesTitle = string.Empty;

        [ObservableProperty]
        private string autoCheckUpdatesDesc = string.Empty;

        [ObservableProperty]
        private bool autoCheckUpdatesOnStartup = true;

        [ObservableProperty]
        private string telemetryRateTitle = string.Empty;

        [ObservableProperty]
        private string telemetryRateDesc = string.Empty;

        [ObservableProperty]
        private int telemetryRefreshIntervalSeconds = 1;

        public SettingsViewModel(
            ISettingsService settingsService,
            ILocalizationService localizationService,
            IWindowsThemeService themeService)
        {
            _settingsService = settingsService;
            _localizationService = localizationService;
            _themeService = themeService;

            SyncFromSettings();
            _localizationService.LanguageChanged += OnLanguageChanged;
            _themeService.ThemeChanged += OnThemeChanged;
            UpdateLocalizedTexts();
        }

        partial void OnMinimizeToTrayChanged(bool value)
        {
            if (_isSyncing) return;
            _settingsService.Update(s => s.MinimizeToTray = value);
        }

        partial void OnShowTrayNotificationOnMinimizeChanged(bool value)
        {
            if (_isSyncing) return;
            _settingsService.Update(s => s.ShowTrayNotificationOnMinimize = value);
        }

        partial void OnAutoCheckUpdatesOnStartupChanged(bool value)
        {
            if (_isSyncing) return;
            _settingsService.Update(s => s.AutoCheckUpdatesOnStartup = value);
        }

        [RelayCommand]
        private void ReloadAccentColor()
        {
            _settingsService.Update(s => s.UseWindowsAccentColor = true);
            _themeService.ApplySystemAccentColor();
        }

        [RelayCommand]
        private void SetCustomAccent(string hex)
        {
            if (!_themeService.TrySetCustomAccentHex(hex)) return;
            _settingsService.Update(s =>
            {
                s.UseWindowsAccentColor = false;
                s.CustomAccentColorHex = _themeService.AccentColorHex;
            });
        }

        [RelayCommand]
        private void MinimizeToTrayNow()
        {
            if (!MinimizeToTray)
            {
                MinimizeToTray = true;
            }

            var mainWindow = Application.Current?.MainWindow;
            if (mainWindow != null)
            {
                mainWindow.WindowState = WindowState.Minimized;
            }
        }

        [RelayCommand]
        private void SetTelemetryInterval(string secondsText)
        {
            if (!int.TryParse(secondsText, out int seconds) || seconds is not (1 or 2 or 5)) return;
            TelemetryRefreshIntervalSeconds = seconds;
            _settingsService.Update(s => s.TelemetryRefreshIntervalSeconds = seconds);
        }

        [RelayCommand]
        private void ResetDefaults()
        {
            _settingsService.ResetToDefaults();
            _themeService.SetTheme(_settingsService.Current.IsDarkMode);
            _themeService.ApplySystemAccentColor();
            _localizationService.SetLanguage(_settingsService.Current.Language);
            SyncFromSettings();
        }

        private void SyncFromSettings()
        {
            _isSyncing = true;
            try
            {
                MinimizeToTray = _settingsService.Current.MinimizeToTray;
                ShowTrayNotificationOnMinimize = _settingsService.Current.ShowTrayNotificationOnMinimize;
                AutoCheckUpdatesOnStartup = _settingsService.Current.AutoCheckUpdatesOnStartup;
                AccentColorHex = _themeService.AccentColorHex;
                IsUsingWindowsAccent = _themeService.IsUsingWindowsAccent;
                TelemetryRefreshIntervalSeconds = _settingsService.Current.TelemetryRefreshIntervalSeconds is 1 or 2 or 5
                    ? _settingsService.Current.TelemetryRefreshIntervalSeconds
                    : 1;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void OnThemeChanged()
        {
            SyncFromSettings();
            UpdateLocalizedTexts();
        }

        private void OnLanguageChanged()
        {
            SyncFromSettings();
            UpdateLocalizedTexts();
        }

        private void UpdateLocalizedTexts()
        {
            PageTitle = _localizationService.Get("settings");
            PageDesc = _localizationService.Get("settingsDesc");
            TraySectionTitle = _localizationService.Get("settingsTraySection");
            MinimizeToTrayTitle = _localizationService.Get("settingsMinimizeToTray");
            MinimizeToTrayDesc = _localizationService.Get("settingsMinimizeToTrayDesc");
            ShowTrayNotificationTitle = _localizationService.Get("settingsTrayNotify");
            ShowTrayNotificationDesc = _localizationService.Get("settingsTrayNotifyDesc");
            GeneralSectionTitle = _localizationService.Get("settingsGeneralSection");
            AccentTitle = _localizationService.Get("settingsAccentTitle");
            AccentDesc = _localizationService.Get("settingsAccentDesc");
            ReloadAccentLabel = _localizationService.Get("settingsReloadAccent");
            ResetDefaultsLabel = _localizationService.Get("settingsResetDefaults");
            TestMinimizeLabel = _localizationService.Get("settingsTestMinimize");
            AutoCheckUpdatesTitle = _localizationService.Get("settingsAutoUpdate");
            AutoCheckUpdatesDesc = _localizationService.Get("settingsAutoUpdateDesc");
            TelemetryRateTitle = _localizationService.Get("settingsTelemetryRateTitle");
            TelemetryRateDesc = _localizationService.Get("settingsTelemetryRateDesc");
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _localizationService.LanguageChanged -= OnLanguageChanged;
            _themeService.ThemeChanged -= OnThemeChanged;
            GC.SuppressFinalize(this);
        }
    }
}
