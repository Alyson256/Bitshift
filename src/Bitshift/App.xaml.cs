using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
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

        private Mutex? _singleInstanceMutex;
        private EventWaitHandle? _showWindowEvent;
        private RegisteredWaitHandle? _showWindowWaitHandle;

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

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _singleInstanceMutex = new Mutex(initiallyOwned: true, SingleInstanceMutexName, out bool createdNew);
            if (!createdNew)
            {
                try
                {
                    using var existingEvent = EventWaitHandle.OpenExisting(ShowWindowEventName);
                    existingEvent.Set();
                }
                catch
                {
                    // Existing instance may still be initializing or shutting down
                }

                _singleInstanceMutex.Dispose();
                _singleInstanceMutex = null;
                Shutdown(0);
                return;
            }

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
                Directory.CreateDirectory(logDir);
                string logPath = Path.Combine(logDir, "crash.log");
                string entry = string.Format(
                    CultureInfo.InvariantCulture,
                    "[{0:yyyy-MM-dd HH:mm:ss}] [{1}] {2}\n\n",
                    DateTime.Now,
                    source,
                    ex);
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
            _showWindowWaitHandle?.Unregister(null);
            _showWindowWaitHandle = null;
            _showWindowEvent?.Dispose();
            _showWindowEvent = null;

            if (_singleInstanceMutex != null)
            {
                try
                {
                    _singleInstanceMutex.ReleaseMutex();
                }
                catch
                {
                    // Ignore if mutex was not owned by exiting thread
                }
                _singleInstanceMutex.Dispose();
                _singleInstanceMutex = null;
            }

            Services.GetService<ITrayIconService>()?.Dispose();
            if (Services is IDisposable disposableServices)
            {
                disposableServices.Dispose();
            }
            base.OnExit(e);
        }
    }
}
