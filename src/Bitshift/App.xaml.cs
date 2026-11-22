using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Bitshift.ViewModels;
using Bitshift.Services;

namespace Bitshift
{
    public partial class App : Application
    {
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

            // Core & System Services
            services.AddSingleton<IBatchExecutionService, BatchExecutionService>();
            services.AddSingleton<ITelemetryService, WmiTelemetryService>();
            services.AddSingleton<ISystemSnapshotService, SystemSnapshotService>();
            services.AddSingleton<ILocalizationService, LocalizationService>();
            services.AddSingleton<IOptimizationService, OptimizationService>();
            services.AddSingleton<ISystemSpecService, SystemSpecService>();
            services.AddSingleton<ITweakService, TweakService>();
            services.AddSingleton<IWindowsThemeService, WindowsThemeService>();
            services.AddSingleton<ISettingsService, SettingsService>();
            services.AddSingleton<ITrayIconService, TrayIconService>();
            services.AddSingleton<ILocalDevBridgeServer, LocalDevBridgeServer>();
            services.AddSingleton<IUpdateCheckService, UpdateCheckService>();

            // ViewModels
            services.AddTransient<MainViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<PcBoostViewModel>();
            services.AddTransient<SystemSpecsViewModel>();
            services.AddTransient<CustomTweaksViewModel>();
            services.AddTransient<SettingsViewModel>();
            services.AddTransient<AboutViewModel>();

            // Views
            services.AddTransient<MainWindow>();

            return services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                bool isDevMode = e.Args.Any(arg =>
                    string.Equals(arg, "dev", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(arg, "--dev", StringComparison.OrdinalIgnoreCase)) ||
                    string.Equals(Environment.GetEnvironmentVariable("BITSHIFT_DEV_BRIDGE"), "1", StringComparison.Ordinal);

                bool isHeadless = e.Args.Any(arg =>
                    string.Equals(arg, "--headless", StringComparison.OrdinalIgnoreCase));

                // Apply saved user language before building MainWindow
                var settingsService = Services.GetRequiredService<ISettingsService>();
                var localizationService = Services.GetRequiredService<ILocalizationService>();
                localizationService.SetLanguage(settingsService.Current.Language);

                // Apply saved Dark/Light Theme and Windows Desktop Accent Color via shared theme service
                var themeService = Services.GetRequiredService<IWindowsThemeService>();
                themeService.SetTheme(settingsService.Current.IsDarkMode);
                themeService.ApplySystemAccentColor();

                if (isDevMode)
                {
                    int port = ResolveBridgePort(e.Args);
                    var snapshotService = Services.GetRequiredService<ISystemSnapshotService>();
                    _ = snapshotService.RefreshStaticMetadataAsync();

                    var bridge = Services.GetRequiredService<ILocalDevBridgeServer>();
                    bridge.Start(port);
                    Debug.WriteLine($"[Bitshift] Dev Bridge ativo em http://127.0.0.1:{port}/");
                }

                if (!isHeadless)
                {
                    var mainWindow = Services.GetRequiredService<MainWindow>();
                    mainWindow.Show();
                }
            }
            catch (Exception ex)
            {
                LogFatalException("OnStartup", ex);
                MessageBox.Show(
                    $"Falha ao inicializar o BITSHIFT:\n\n{ex.Message}",
                    "BITSHIFT — Erro de Inicialização",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown(1);
            }
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            LogFatalException("DispatcherUnhandledException", e.Exception);
            MessageBox.Show(
                $"Erro inesperado na interface do BITSHIFT:\n\n{e.Exception.Message}",
                "BITSHIFT — Erro de Execução",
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
                string entry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{source}] {ex}\n\n";
                File.AppendAllText(logPath, entry);
                Debug.WriteLine(entry);
            }
            catch
            {
                // Ignore logging failures during critical errors
            }
        }

        private static int ResolveBridgePort(string[] args)
        {
            foreach (string arg in args)
            {
                if (arg.StartsWith("--bridge-port=", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(arg.Substring("--bridge-port=".Length), out int argPort) &&
                    argPort is >= 1024 and <= 65535)
                {
                    return argPort;
                }
            }

            string? envPort = Environment.GetEnvironmentVariable("BITSHIFT_BRIDGE_PORT");
            if (int.TryParse(envPort, out int parsedEnvPort) && parsedEnvPort is >= 1024 and <= 65535)
            {
                return parsedEnvPort;
            }

            return 38742;
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Services.GetService<ILocalDevBridgeServer>()?.Stop();
            Services.GetService<ITrayIconService>()?.Dispose();
            if (Services is IDisposable disposableServices)
            {
                disposableServices.Dispose();
            }
            base.OnExit(e);
        }
    }
}
