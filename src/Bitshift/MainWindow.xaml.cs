using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using Bitshift.Services.Abstractions;
using Bitshift.ViewModels;
using Wpf.Ui.Controls;

namespace Bitshift
{
    public partial class MainWindow : FluentWindow
    {
        private readonly ISettingsService _settingsService;
        private readonly ITrayIconService _trayIconService;
        private readonly IOptimizationService _optimizationService;
        private readonly ILocalizationService _localizationService;
        private readonly ISystemOperationCoordinator _operationCoordinator;
        private readonly IDialogService _dialogService;
        private bool _forceClosingConfirmed;

        [DllImport("psapi.dll", SetLastError = true)]
        private static extern int EmptyWorkingSet(IntPtr hwProc);

        public MainWindow(
            MainViewModel viewModel,
            ISettingsService settingsService,
            ITrayIconService trayIconService,
            IOptimizationService optimizationService,
            ILocalizationService localizationService,
            ISystemOperationCoordinator operationCoordinator,
            IDialogService dialogService)
        {
            InitializeComponent();
            DataContext = viewModel;

            _settingsService = settingsService;
            _trayIconService = trayIconService;
            _optimizationService = optimizationService;
            _localizationService = localizationService;
            _operationCoordinator = operationCoordinator;
            _dialogService = dialogService;

            try
            {
                _trayIconService.Initialize(
                    onOpenRequested: RestoreFromTray,
                    onCleanRamRequested: CleanRamFromTrayAsync,
                    onExitRequested: ExitFromTray);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[MainWindow] Tray initialization skipped: {ex.Message}");
            }
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            WindowBackdropType = WindowBackdropType.None;
            ClampToWorkArea();
        }

        private void ClampToWorkArea()
        {
            Rect workArea = SystemParameters.WorkArea;
            if (workArea.Width <= 0 || workArea.Height <= 0) return;

            if (Width > workArea.Width - 24)
            {
                Width = Math.Max(MinWidth, workArea.Width - 24);
            }

            if (Height > workArea.Height - 24)
            {
                Height = Math.Max(MinHeight, workArea.Height - 24);
            }

            Left = workArea.Left + Math.Max(0, (workArea.Width - Width) / 2.0);
            Top = workArea.Top + Math.Max(0, (workArea.Height - Height) / 2.0);
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (!_forceClosingConfirmed && _operationCoordinator.IsBusy)
            {
                bool proceed = _dialogService.Confirm(
                    _localizationService.Get("exitGuardTitle"),
                    _localizationService.Get("exitGuardMsg"),
                    DialogMessageType.Warning);

                if (!proceed)
                {
                    e.Cancel = true;
                    return;
                }
            }

            base.OnClosing(e);
        }

        protected override void OnStateChanged(EventArgs e)
        {
            base.OnStateChanged(e);

            if (WindowState == WindowState.Minimized && _settingsService.Current.MinimizeToTray)
            {
                ShowInTaskbar = false;
                Hide();
                _trayIconService.SetVisible(true);
                if (_settingsService.Current.ShowTrayNotificationOnMinimize)
                {
                    _trayIconService.ShowNotification("BitShift", _localizationService.Get("trayMinimizedMsg"));
                }
                NotifyTelemetryVisibility();
                TrimWorkingSetForTray();
                return;
            }

            NotifyTelemetryVisibility();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            NotifyTelemetryVisibility();
        }

        private void NotifyTelemetryVisibility()
        {
            if (DataContext is MainViewModel vm)
            {
                bool active = IsVisible && WindowState != WindowState.Minimized;
                vm.SetWindowActive(active);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            if (DataContext is IDisposable disposableViewModel)
            {
                disposableViewModel.Dispose();
            }
            _trayIconService.SetVisible(false);
            _trayIconService.Dispose();
            base.OnClosed(e);
        }

        public void RestoreFromTray()
        {
            ShowInTaskbar = true;
            Show();
            WindowState = WindowState.Normal;
            Activate();
            Topmost = true;
            Topmost = false;
            Focus();
            _trayIconService.SetVisible(false);
            NotifyTelemetryVisibility();
        }

        private async Task CleanRamFromTrayAsync()
        {
            var res = await _optimizationService.OptimizeRamDetailedAsync();
            string message = !string.IsNullOrWhiteSpace(res.Message)
                ? res.Message
                : res.Success
                    ? _localizationService.Get("trayRamCleanedMsg")
                    : _localizationService.Get("trayRamErrorMsg");
            _trayIconService.ShowNotification("BitShift", message, isError: !res.Success);
        }

        private static void TrimWorkingSetForTray()
        {
            try
            {
                GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
                GC.WaitForPendingFinalizers();
                using Process current = Process.GetCurrentProcess();
                _ = EmptyWorkingSet(current.Handle);
            }
            catch
            {
                // Best-effort working set trim when hiding to tray
            }
        }

        private void ExitFromTray()
        {
            if (_operationCoordinator.IsBusy)
            {
                RestoreFromTray();
                bool proceed = _dialogService.Confirm(
                    _localizationService.Get("exitGuardTitle"),
                    _localizationService.Get("exitGuardMsg"),
                    DialogMessageType.Warning);

                if (!proceed) return;
                _forceClosingConfirmed = true;
            }

            _trayIconService.SetVisible(false);
            _trayIconService.Dispose();
            Application.Current?.Shutdown();
        }
    }
}
