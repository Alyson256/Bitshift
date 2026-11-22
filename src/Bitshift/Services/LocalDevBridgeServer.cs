using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Bitshift.Models;

namespace Bitshift.Services
{
    public sealed class LocalDevBridgeServer : ILocalDevBridgeServer
    {
        private static readonly HashSet<string> AllowedOrigins = new(StringComparer.OrdinalIgnoreCase)
        {
            "http://localhost:3000",
            "http://127.0.0.1:3000",
            "http://localhost:5173",
            "http://127.0.0.1:5173"
        };

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        private readonly ISystemSnapshotService _snapshotService;
        private readonly IOptimizationService _optimizationService;
        private readonly IBatchExecutionService _batchService;
        private readonly ISettingsService _settingsService;
        private readonly ILocalizationService _localizationService;
        private readonly IWindowsThemeService _themeService;
        private readonly IUpdateCheckService _updateCheckService;

        private readonly ConcurrentDictionary<Guid, SseClient> _sseClients = new();
        private readonly SemaphoreSlim _batchLock = new(1, 1);

        private HttpListener? _listener;
        private CancellationTokenSource? _cts;
        private bool _disposed;

        public bool IsRunning => _listener?.IsListening ?? false;
        public int Port { get; private set; } = 38742;

        public LocalDevBridgeServer(
            ISystemSnapshotService snapshotService,
            IOptimizationService optimizationService,
            IBatchExecutionService batchService,
            ISettingsService settingsService,
            ILocalizationService localizationService,
            IWindowsThemeService themeService,
            IUpdateCheckService updateCheckService)
        {
            _snapshotService = snapshotService;
            _optimizationService = optimizationService;
            _batchService = batchService;
            _settingsService = settingsService;
            _localizationService = localizationService;
            _themeService = themeService;
            _updateCheckService = updateCheckService;
        }

        public void Start(int port = 38742)
        {
            if (_disposed || IsRunning) return;

            Port = port;
            _cts = new CancellationTokenSource();
            _listener = new HttpListener();
            _listener.Prefixes.Add($"http://127.0.0.1:{Port}/");

            try
            {
                _listener.Start();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LocalDevBridgeServer] Failed to start listener on 127.0.0.1:{Port}: {ex.Message}");
                _listener.Close();
                _listener = null;
                _cts.Dispose();
                _cts = null;
                return;
            }

            _batchService.OutputReceived += OnBatchOutputReceived;
            _ = AcceptLoopAsync(_cts.Token);
            _ = TelemetryBroadcastLoopAsync(_cts.Token);
            Debug.WriteLine($"[LocalDevBridgeServer] Listening on http://127.0.0.1:{Port}/");
        }

        public void Stop()
        {
            _batchService.OutputReceived -= OnBatchOutputReceived;

            try
            {
                _cts?.Cancel();
            }
            catch
            {
                // Ignore cancellation exceptions on shutdown
            }

            foreach (var kv in _sseClients)
            {
                try { kv.Value.Dispose(); } catch { /* Ignore */ }
            }
            _sseClients.Clear();

            if (_listener != null)
            {
                try
                {
                    if (_listener.IsListening) _listener.Stop();
                    _listener.Close();
                }
                catch
                {
                    // Ignore listener close errors
                }
                _listener = null;
            }

            _cts?.Dispose();
            _cts = null;
        }

        private void OnBatchOutputReceived(string line)
        {
            _ = BroadcastSseEventAsync("batch_log", new { line });
        }

        private async Task AcceptLoopAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested && _listener is { IsListening: true })
            {
                HttpListenerContext? context = null;
                try
                {
                    context = await _listener.GetContextAsync();
                }
                catch (HttpListenerException) when (ct.IsCancellationRequested)
                {
                    break;
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[LocalDevBridgeServer] Accept error: {ex.Message}");
                    continue;
                }

                if (context != null)
                {
                    _ = Task.Run(() => HandleRequestAsync(context, ct), ct);
                }
            }
        }

        private async Task TelemetryBroadcastLoopAsync(CancellationToken ct)
        {
            try
            {
                using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
                while (await timer.WaitForNextTickAsync(ct))
                {
                    if (_sseClients.IsEmpty) continue;
                    var snapshot = await _snapshotService.GetHardwareSnapshotAsync(ct);
                    await BroadcastSseEventAsync("win32_snapshot", snapshot);
                }
            }
            catch (OperationCanceledException)
            {
                // Expected on Stop
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LocalDevBridgeServer] Telemetry broadcast error: {ex.Message}");
            }
        }

        private async Task HandleRequestAsync(HttpListenerContext context, CancellationToken ct)
        {
            var req = context.Request;
            var res = context.Response;

            ApplyCorsHeaders(req, res);

            if (string.Equals(req.HttpMethod, "OPTIONS", StringComparison.OrdinalIgnoreCase))
            {
                res.StatusCode = 204;
                res.Close();
                return;
            }

            string path = req.Url?.AbsolutePath.TrimEnd('/').ToLowerInvariant() ?? string.Empty;

            if (string.Equals(req.HttpMethod, "GET", StringComparison.OrdinalIgnoreCase) && path == "/api/events")
            {
                await HandleSseClientAsync(res, ct);
                return;
            }

            try
            {
                switch (path)
                {
                    case "/api/health" when IsMethod(req, "GET"):
                        {
                            string activeProfile = await _optimizationService.DetectActivePowerProfileAsync(ct);
                            await WriteJsonAsync(res, 200, new
                            {
                                ok = true,
                                mode = "dev",
                                version = _updateCheckService.CurrentVersion,
                                isAdmin = _batchService.IsAdministrator(),
                                activePowerMode = activeProfile,
                                port = Port
                            });
                            return;
                        }

                    case "/api/snapshot" when IsMethod(req, "GET"):
                        {
                            var snapshot = await _snapshotService.GetHardwareSnapshotAsync(ct);
                            await WriteJsonAsync(res, 200, snapshot);
                            return;
                        }

                    case "/api/cleaner/scan" when IsMethod(req, "GET"):
                        {
                            int days = int.TryParse(req.QueryString["unusedDays"], out int parsed) ? parsed : 30;
                            var sizes = await _optimizationService.ScanCleanerCategoriesAsync(days, ct);
                            await WriteJsonAsync(res, 200, new { scannedSizesMb = sizes });
                            return;
                        }

                    case "/api/actions/clean-ram" when IsMethod(req, "POST"):
                        {
                            var ramResult = await _optimizationService.OptimizeRamDetailedAsync();
                            var snapshot = await _snapshotService.GetHardwareSnapshotAsync(ct);
                            await WriteJsonAsync(res, 200, new { result = ramResult, snapshot });
                            return;
                        }

                    case "/api/actions/power-profile" when IsMethod(req, "POST"):
                        {
                            var body = await ReadJsonBodyAsync<PowerProfileRequest>(req);
                            var result = await _optimizationService.ApplyPowerProfileAsync(
                                body?.Profile ?? "balanced",
                                body?.PowerPlanGuid,
                                ct);
                            await WriteJsonAsync(res, result.Success ? 200 : 500, result);
                            return;
                        }

                    case "/api/actions/clean-system" when IsMethod(req, "POST"):
                        {
                            var body = await ReadJsonBodyAsync<CleanSystemRequest>(req);
                            var categories = body?.Categories ?? new List<string>();
                            int days = body?.UnusedDaysThreshold ?? 30;
                            var result = await _optimizationService.CleanSelectedCategoriesAsync(categories, days, ct);
                            await WriteJsonAsync(res, 200, result);
                            return;
                        }

                    case "/api/actions/run-batch" when IsMethod(req, "POST"):
                        {
                            var body = await ReadJsonBodyAsync<RunBatchRequest>(req);
                            if (body == null || string.IsNullOrWhiteSpace(body.Script))
                            {
                                await WriteJsonAsync(res, 400, new { success = false, error = "Script payload is empty." });
                                return;
                            }

                            if (!await _batchLock.WaitAsync(0, ct))
                            {
                                await WriteJsonAsync(res, 409, new { success = false, error = "Another batch execution is already in progress." });
                                return;
                            }

                            try
                            {
                                var execResult = await _batchService.ExecuteBatchContentAsync(
                                    body.Script,
                                    body.RunAsAdmin,
                                    ct);

                                await WriteJsonAsync(res, 200, new
                                {
                                    success = execResult.Success,
                                    exitCode = execResult.ExitCode,
                                    output = execResult.Output,
                                    error = execResult.Error,
                                    mode = body.Mode ?? "apply"
                                });
                            }
                            finally
                            {
                                _batchLock.Release();
                            }
                            return;
                        }

                    case "/api/settings" when IsMethod(req, "POST"):
                        {
                            var body = await ReadJsonBodyAsync<BridgeSettingsRequest>(req);
                            if (body != null)
                            {
                                _settingsService.Update(s =>
                                {
                                    if (body.MinimizeToTray.HasValue) s.MinimizeToTray = body.MinimizeToTray.Value;
                                    if (body.ShowTrayNotificationOnMinimize.HasValue) s.ShowTrayNotificationOnMinimize = body.ShowTrayNotificationOnMinimize.Value;
                                    if (body.AutoCheckUpdatesOnStartup.HasValue) s.AutoCheckUpdatesOnStartup = body.AutoCheckUpdatesOnStartup.Value;
                                    if (body.Language is "pt" or "en") s.Language = body.Language;
                                    if (body.IsDarkMode.HasValue) s.IsDarkMode = body.IsDarkMode.Value;
                                });

                                if (body.Language is "pt" or "en")
                                {
                                    _localizationService.SetLanguage(body.Language);
                                }
                                if (body.IsDarkMode.HasValue)
                                {
                                    _themeService.SetTheme(body.IsDarkMode.Value);
                                }
                            }
                            await WriteJsonAsync(res, 200, new { ok = true });
                            return;
                        }

                    case "/api/window" when IsMethod(req, "POST"):
                        {
                            var body = await ReadJsonBodyAsync<WindowCommandRequest>(req);
                            DispatchWindowCommand(body?.Action, body?.MinimizeToTray);
                            await WriteJsonAsync(res, 200, new { ok = true });
                            return;
                        }

                    default:
                        await WriteJsonAsync(res, 404, new { error = "Endpoint not found" });
                        return;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LocalDevBridgeServer] Error handling {path}: {ex.Message}");
                await WriteJsonAsync(res, 500, new { success = false, error = ex.Message });
            }
        }

        private async Task HandleSseClientAsync(HttpListenerResponse res, CancellationToken ct)
        {
            var clientId = Guid.NewGuid();
            try
            {
                res.StatusCode = 200;
                res.ContentType = "text/event-stream; charset=utf-8";
                res.Headers["Cache-Control"] = "no-cache";
                res.Headers["Connection"] = "keep-alive";

                var writer = new StreamWriter(res.OutputStream, new UTF8Encoding(false)) { AutoFlush = true };
                var client = new SseClient(writer);
                _sseClients[clientId] = client;

                var initialSnapshot = await _snapshotService.GetHardwareSnapshotAsync(ct);
                await SendSseToClientAsync(client, "win32_snapshot", initialSnapshot, ct);

                while (!ct.IsCancellationRequested)
                {
                    await Task.Delay(TimeSpan.FromSeconds(15), ct);
                    await client.WriteLock.WaitAsync(ct);
                    try
                    {
                        await client.Writer.WriteAsync(": keepalive\n\n");
                        await client.Writer.FlushAsync(ct);
                    }
                    finally
                    {
                        client.WriteLock.Release();
                    }
                }
            }
            catch
            {
                // Client disconnected cleanly
            }
            finally
            {
                if (_sseClients.TryRemove(clientId, out var removedClient))
                {
                    removedClient.Dispose();
                }
                try { res.Close(); } catch { /* Ignore */ }
            }
        }

        private async Task BroadcastSseEventAsync(string eventName, object payload)
        {
            if (_sseClients.IsEmpty) return;

            foreach (var kv in _sseClients.ToArray())
            {
                try
                {
                    await SendSseToClientAsync(kv.Value, eventName, payload, _cts?.Token ?? CancellationToken.None);
                }
                catch
                {
                    if (_sseClients.TryRemove(kv.Key, out var deadClient))
                    {
                        deadClient.Dispose();
                    }
                }
            }
        }

        private static async Task SendSseToClientAsync(SseClient client, string eventName, object payload, CancellationToken ct)
        {
            string json = JsonSerializer.Serialize(payload, JsonOptions);
            await client.WriteLock.WaitAsync(ct);
            try
            {
                await client.Writer.WriteAsync($"event: {eventName}\ndata: {json}\n\n");
                await client.Writer.FlushAsync(ct);
            }
            finally
            {
                client.WriteLock.Release();
            }
        }

        private static void DispatchWindowCommand(string? action, bool? minimizeToTray)
        {
            if (string.IsNullOrWhiteSpace(action)) return;
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null) return;

            dispatcher.BeginInvoke(() =>
            {
                var window = Application.Current?.MainWindow;
                switch (action.ToLowerInvariant())
                {
                    case "minimize":
                        if (window != null)
                        {
                            window.WindowState = WindowState.Minimized;
                        }
                        break;
                    case "restore":
                        if (window != null)
                        {
                            window.ShowInTaskbar = true;
                            window.Show();
                            window.WindowState = WindowState.Normal;
                            window.Activate();
                        }
                        break;
                    case "exit":
                        Application.Current?.Shutdown();
                        break;
                }
            });
        }

        private static void ApplyCorsHeaders(HttpListenerRequest req, HttpListenerResponse res)
        {
            string? origin = req.Headers["Origin"];
            if (!string.IsNullOrEmpty(origin) && AllowedOrigins.Contains(origin))
            {
                res.Headers["Access-Control-Allow-Origin"] = origin;
                res.Headers["Vary"] = "Origin";
            }
            res.Headers["Access-Control-Allow-Methods"] = "GET, POST, OPTIONS";
            res.Headers["Access-Control-Allow-Headers"] = "Content-Type";
        }

        private static bool IsMethod(HttpListenerRequest req, string method) =>
            string.Equals(req.HttpMethod, method, StringComparison.OrdinalIgnoreCase);

        private static async Task<T?> ReadJsonBodyAsync<T>(HttpListenerRequest req)
        {
            if (!req.HasEntityBody) return default;
            using var reader = new StreamReader(req.InputStream, req.ContentEncoding ?? Encoding.UTF8);
            string raw = await reader.ReadToEndAsync();
            if (string.IsNullOrWhiteSpace(raw)) return default;
            return JsonSerializer.Deserialize<T>(raw, JsonOptions);
        }

        private static async Task WriteJsonAsync(HttpListenerResponse res, int statusCode, object payload)
        {
            try
            {
                res.StatusCode = statusCode;
                res.ContentType = "application/json; charset=utf-8";
                byte[] bytes = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload, JsonOptions));
                res.ContentLength64 = bytes.Length;
                await res.OutputStream.WriteAsync(bytes);
                res.Close();
            }
            catch (Exception ex) when (ex is HttpListenerException or IOException or ObjectDisposedException)
            {
                Debug.WriteLine($"[LocalDevBridgeServer] Client disconnected before response: {ex.Message}");
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Stop();
            _batchLock.Dispose();
            GC.SuppressFinalize(this);
        }

        private sealed class SseClient : IDisposable
        {
            public StreamWriter Writer { get; }
            public SemaphoreSlim WriteLock { get; } = new(1, 1);

            public SseClient(StreamWriter writer)
            {
                Writer = writer;
            }

            public void Dispose()
            {
                try { Writer.Dispose(); } catch { /* Ignore */ }
                WriteLock.Dispose();
            }
        }

        private sealed record PowerProfileRequest(string? Profile, string? PowerPlanGuid);
        private sealed record CleanSystemRequest(List<string>? Categories, int? UnusedDaysThreshold);
        private sealed record RunBatchRequest(string? Mode, string? Script, bool RunAsAdmin);
        private sealed record BridgeSettingsRequest(bool? MinimizeToTray, bool? ShowTrayNotificationOnMinimize, bool? AutoCheckUpdatesOnStartup, string? Language, bool? IsDarkMode);
        private sealed record WindowCommandRequest(string? Action, bool? MinimizeToTray);
    }
}
