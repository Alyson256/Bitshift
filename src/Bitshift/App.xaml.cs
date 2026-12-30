using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using Bitshift.ViewModels;
using Bitshift.Services;
using Bitshift.Services.Abstractions;
#if DEBUG
using Bitshift.Services.Mocks;
#endif

namespace Bitshift
{
    public partial class App : Application
    {
        private const string SingleInstanceMutexName = "Local\\Bitshift.SingleInstance.Mutex";
        private const string ShowWindowEventName = "Local\\Bitshift.ShowWindow.Event";
        internal const string RelaunchArg = "--relaunch";

        private Mutex? _singleInstanceMutex;
        private EventWaitHandle? _showWindowEvent;
        private RegisteredWaitHandle? _showWindowWaitHandle;
        private bool _ownsSingleInstanceMutex;

        public new static App Current => (App)Application.Current;
        public IServiceProvider Services { get; }

        public App()
        {
            DispatcherUnhandledException += OnDispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

            Services = ConfigureServices();
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            services.AddSingleton<ILocalizationService, LocalizationService>();
            services.AddSingleton<IWindowsThemeService, WindowsThemeService>();
            services.AddSingleton<ISettingsService, SettingsService>();
            services.AddSingleton<ITrayIconService, TrayIconService>();
            services.AddSingleton<IDialogService, WpfDialogService>();
            services.AddSingleton<IFileSaveService, WpfFileSaveService>();
            services.AddSingleton<IFeedbackCoordinator, FeedbackCoordinator>();
            services.AddSingleton<ISystemOperationCoordinator, SystemOperationCoordinator>();

#if DEBUG
            if (ResolveUseMockServices())
            {
                services.AddSingleton<MockServiceOptions>(sp =>
                    MockServiceOptions.FromEnvironment(sp.GetService<ILocalizationService>()));
                services.AddSingleton<IBatchExecutionService, MockBatchExecutionService>();
                services.AddSingleton<ITelemetryService, MockTelemetryService>();
                services.AddSingleton<IOptimizationService, MockOptimizationService>();
                services.AddSingleton<ISystemSpecService, MockSystemSpecService>();
                services.AddSingleton<ITweakService, MockTweakService>();
                services.AddSingleton<IUpdateCheckService, MockUpdateCheckService>();
                services.AddSingleton<IFeedbackService, MockFeedbackService>();
                services.AddSingleton<ILauncher, MockLauncher>();
                services.AddSingleton<IClipboardService, MockClipboardService>();
            }
            else
#endif
            {
                services.AddSingleton<IBatchExecutionService, BatchExecutionService>();
                services.AddSingleton<ITelemetryService, WmiTelemetryService>();
                services.AddSingleton<IOptimizationService, OptimizationService>();
                services.AddSingleton<ISystemSpecService, SystemSpecService>();
                services.AddSingleton<ITweakService, TweakService>();
                services.AddSingleton<IUpdateCheckService, UpdateCheckService>();
                services.AddSingleton<IFeedbackService, SupabaseFeedbackService>();
                services.AddSingleton<ILauncher, ShellLauncher>();
                services.AddSingleton<IClipboardService, ClipboardService>();
            }

            // ViewModels (Singletons preserve console logs, status, and running tasks across tab switches)
            services.AddTransient<MainViewModel>();
            services.AddTransient<FeedbackViewModel>();
            services.AddSingleton<DashboardViewModel>();
            services.AddSingleton<PcBoostViewModel>();
            services.AddSingleton<CustomTweaksViewModel>();
            services.AddSingleton<SettingsViewModel>();
            services.AddSingleton<AboutViewModel>();

            // Views
            services.AddTransient<MainWindow>();

            return services.BuildServiceProvider();
        }

#if DEBUG
        private static bool ResolveUseMockServices()
        {
            string? configuredValue = Environment.GetEnvironmentVariable("BITSHIFT_USE_MOCK_SERVICES");
            if (!string.IsNullOrWhiteSpace(configuredValue))
            {
                if (!bool.TryParse(configuredValue, out bool configured))
                {
                    throw new InvalidOperationException(
                        "BITSHIFT_USE_MOCK_SERVICES must be true or false.");
                }

                return configured;
            }

            return true;
        }
#endif

        /// <summary>
        /// Releases the single-instance mutex BEFORE launching an elevated instance via UAC so the
        /// newly spawned elevated process never collides with this dying instance.
        /// If UAC is cancelled or fails, re-acquires the single-instance mutex cleanly.
        /// </summary>
        public bool TryRelaunchAsAdministrator(ILauncher launcher)
        {
            ReleaseSingleInstanceHandles();

            try
            {
                if (launcher.RelaunchAsAdministrator(RelaunchArg))
                {
                    Shutdown(0);
                    return true;
                }
            }
            catch
            {
                TryAcquireSingleInstance(isRelaunch: false);
                throw;
            }

            TryAcquireSingleInstance(isRelaunch: false);
            return false;
        }

        private bool TryAcquireSingleInstance(bool isRelaunch)
        {
            try
            {
                _singleInstanceMutex = new Mutex(initiallyOwned: true, SingleInstanceMutexName, out bool createdNew);
                _ownsSingleInstanceMutex = createdNew;

                if (!createdNew)
                {
                    if (isRelaunch)
                    {
                        try
                        {
                            _ownsSingleInstanceMutex = _singleInstanceMutex.WaitOne(TimeSpan.FromSeconds(5));
                        }
                        catch (AbandonedMutexException)
                        {
                            _ownsSingleInstanceMutex = true;
                        }
                    }

                    if (!_ownsSingleInstanceMutex)
                    {
                        SignalExistingInstance();
                        _singleInstanceMutex.Dispose();
                        _singleInstanceMutex = null;
                        return false;
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                // An elevated Administrator instance already owns the mutex in this session.
                SignalExistingInstance();
                return false;
            }

            try
            {
                _showWindowEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowWindowEventName);
                _showWindowWaitHandle = ThreadPool.RegisterWaitForSingleObject(
                    _showWindowEvent,
                    static (state, _) =>
                    {
                        if (state is App app)
                        {
                            app.Dispatcher.BeginInvoke(() =>
                            {
                                if (app.MainWindow is MainWindow mw)
                                {
                                    mw.RestoreFromTray();
                                }
                            });
                        }
                    },
                    this,
                    Timeout.Infinite,
                    executeOnlyOnce: false);
            }
            catch
            {
                // Non-fatal: app can still run even if the cross-process wake event cannot be opened
            }

            return true;
        }

        private static void SignalExistingInstance()
        {
            try
            {
                using var existingEvent = EventWaitHandle.OpenExisting(ShowWindowEventName);
                existingEvent.Set();
            }
            catch
            {
                // Existing instance may be elevated (different DACL) or shutting down
            }
        }

        private void ReleaseSingleInstanceHandles()
        {
            _showWindowWaitHandle?.Unregister(null);
            _showWindowWaitHandle = null;

            _showWindowEvent?.Dispose();
            _showWindowEvent = null;

            if (_singleInstanceMutex != null)
            {
                if (_ownsSingleInstanceMutex)
                {
                    try
                    {
                        _singleInstanceMutex.ReleaseMutex();
                    }
                    catch
                    {
                        // Ignore if mutex was not owned by releasing thread
                    }
                    _ownsSingleInstanceMutex = false;
                }

                _singleInstanceMutex.Dispose();
                _singleInstanceMutex = null;
            }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            bool isRelaunch = e.Args.Any(arg => string.Equals(arg, RelaunchArg, StringComparison.OrdinalIgnoreCase));
            if (!TryAcquireSingleInstance(isRelaunch))
            {
                Shutdown(0);
                return;
            }

            try
            {
                // Apply saved user language before building MainWindow
                var settingsService = Services.GetRequiredService<ISettingsService>();
                var localizationService = Services.GetRequiredService<ILocalizationService>();
                localizationService.SetLanguage(settingsService.Current.Language);

                // Apply saved Dark/Light Theme and Windows/Custom Accent Color via shared theme service
                var themeService = Services.GetRequiredService<IWindowsThemeService>();
                themeService.SetTheme(settingsService.Current.IsDarkMode);
                if (settingsService.Current.UseWindowsAccentColor ||
                    !themeService.TrySetCustomAccentHex(settingsService.Current.CustomAccentColorHex))
                {
                    themeService.ApplySystemAccentColor();
                }

                var mainWindow = Services.GetRequiredService<MainWindow>();
                mainWindow.Language = XmlLanguage.GetLanguage(localizationService.CurrentCulture.IetfLanguageTag);
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                TryDisposeTrayIcon();
                LogFatalException("OnStartup", ex);
                var loc = Services.GetService<ILocalizationService>();
                string title = loc?.Get("startupErrorTitle") ?? "BITSHIFT — Startup Error";
                string msg = loc?.Format("startupErrorFormat", ex.Message) ?? $"Failed to initialize BITSHIFT:\n\n{ex.Message}";
                MessageBox.Show(
                    msg,
                    title,
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown(1);
            }
        }

        protected override void OnSessionEnding(SessionEndingCancelEventArgs e)
        {
            if (Services.GetService<ISystemOperationCoordinator>()?.IsBusy == true)
            {
                e.Cancel = true;
            }
            base.OnSessionEnding(e);
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            LogFatalException("DispatcherUnhandledException", e.Exception);
            var loc = Services.GetService<ILocalizationService>();
            string title = loc?.Get("runtimeErrorTitle") ?? "BITSHIFT — Runtime Error";
            string msg = loc?.Format("runtimeErrorFormat", e.Exception.Message) ?? $"Unexpected UI error in BITSHIFT:\n\n{e.Exception.Message}";
            MessageBox.Show(
                msg,
                title,
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            e.Handled = true;
        }

        private static void OnDomainUnhandledException(object? sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                LogFatalException("DomainUnhandledException", ex);
            }

            if (e.IsTerminating)
            {
                TryDisposeTrayIcon();
            }
        }

        private static void TryDisposeTrayIcon()
        {
            try
            {
                if (Application.Current is App app)
                {
                    app.Services.GetService<ITrayIconService>()?.Dispose();
                }
            }
            catch
            {
                // Best-effort NIM_DELETE during fatal termination
            }
        }

        private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            LogFatalException("UnobservedTaskException", e.Exception);
            e.SetObserved();
        }

        private static void LogFatalException(string source, Exception ex)
        {
            try
            {
                string logDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Bitshift");
                if (!UserStorageSecurity.EnsurePrivateUserDirectory(logDir)) return;

                string logPath = Path.Combine(logDir, "crash.log");
                if (File.Exists(logPath) && UserStorageSecurity.IsReparsePoint(logPath)) return;

                // Cap crash log size to 256 KB to prevent unbounded disk usage or stale history retention
                if (File.Exists(logPath) && new FileInfo(logPath).Length > 256 * 1024)
                {
                    File.WriteAllText(logPath, string.Empty);
                }

                string sanitizedDetails = UserStorageSecurity.RedactSensitiveUserPaths(ex.ToString());
                string entry = string.Format(
                    CultureInfo.InvariantCulture,
                    "[{0:yyyy-MM-dd HH:mm:ss}] [{1}] {2}\n\n",
                    DateTime.Now,
                    source,
                    sanitizedDetails);
                File.AppendAllText(logPath, entry);
                Debug.WriteLine(entry);
            }
            catch
            {
                // Ignore logging failures during critical errors
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            ReleaseSingleInstanceHandles();

            Services.GetService<ITrayIconService>()?.Dispose();
            if (Services is IDisposable disposableServices)
            {
                disposableServices.Dispose();
            }
            base.OnExit(e);
        }
    }
}
