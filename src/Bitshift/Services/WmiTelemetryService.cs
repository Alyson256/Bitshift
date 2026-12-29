using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    /// <summary>
    /// Low-overhead direct Win32/WMI telemetry (O(1)) and 100% anti-cheat safe:
    /// - CPU: Native PerformanceCounter with Kernel32 GetSystemTimes P/Invoke fallback.
    /// - RAM: GlobalMemoryStatusEx via Win32 P/Invoke (O(1), zero managed allocation).
    /// - GPU/Disk: Native WDDM / PhysicalDisk PerformanceCounterCategory + 64-bit Registry VRAM,
    ///   with periodic GPU PID refresh so newly launched games are tracked cleanly.
    /// - Zero kernel-mode drivers (no Ring-0 / WinRing0.sys).
    /// </summary>
    public class WmiTelemetryService : ITelemetryService, IDisposable
    {
        private static readonly TimeSpan GpuRefreshInterval = TimeSpan.FromSeconds(20);

        private volatile bool _disposed;
        private string _cpuModel = string.Empty;
        private string _gpuModel = string.Empty;
        private double _gpuVramTotalGb;

        [StructLayout(LayoutKind.Sequential)]
        public struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetSystemTimes(out long lpIdleTime, out long lpKernelTime, out long lpUserTime);

        private readonly object _timesLock = new();
        private long _prevIdleTime;
        private long _prevKernelTime;
        private long _prevUserTime;

        private readonly object _countersLock = new();
        private PerformanceCounter? _cpuCounter;
        private PerformanceCounter? _diskCounter;
        private readonly List<PerformanceCounter> _gpuEngineCounters = new();
        private PerformanceCounter? _gpuDedicatedMemoryCounter;
        private DateTime _lastGpuRefreshUtc = DateTime.MinValue;
        private int _isRefreshingGpu;

        public WmiTelemetryService()
        {
            try
            {
                GetSystemTimes(out _prevIdleTime, out _prevKernelTime, out _prevUserTime);
            }
            catch
            {
                // Ignore if running outside standard Win32 host
            }

            InitializeStaticHardwareInfoOnce();
            _ = Task.Run(InitializeCounters);
        }

        private void InitializeCounters()
        {
            if (_disposed) return;

            PerformanceCounter? cpu = null;
            try
            {
                cpu = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                cpu.NextValue();
            }
            catch
            {
                cpu?.Dispose();
                cpu = null;
            }

            PerformanceCounter? disk = null;
            try
            {
                disk = new PerformanceCounter("PhysicalDisk", "% Disk Time", "_Total");
                disk.NextValue();
            }
            catch
            {
                disk?.Dispose();
                disk = null;
            }

            lock (_countersLock)
            {
                if (_disposed)
                {
                    cpu?.Dispose();
                    disk?.Dispose();
                    return;
                }

                _cpuCounter = cpu;
                _diskCounter = disk;
            }

            RefreshGpuCountersCore();
        }

        private void TriggerGpuCounterRefreshIfNeeded()
        {
            if (_disposed) return;
            if (DateTime.UtcNow - _lastGpuRefreshUtc < GpuRefreshInterval) return;
            if (Interlocked.CompareExchange(ref _isRefreshingGpu, 1, 0) != 0) return;

            _ = Task.Run(() =>
            {
                try
                {
                    RefreshGpuCountersCore();
                }
                finally
                {
                    Interlocked.Exchange(ref _isRefreshingGpu, 0);
                }
            });
        }

        private void RefreshGpuCountersCore()
        {
            if (_disposed) return;

            var discovered = new List<PerformanceCounter>();
            try
            {
                if (PerformanceCounterCategory.Exists("GPU Engine"))
                {
                    var cat = new PerformanceCounterCategory("GPU Engine");
                    foreach (var instance in cat.GetInstanceNames())
                    {
                        if (_disposed) break;
                        if (!instance.Contains("engtype_3D", StringComparison.OrdinalIgnoreCase)) continue;
                        PerformanceCounter? counter = null;
                        try
                        {
                            counter = new PerformanceCounter("GPU Engine", "Utilization Percentage", instance);
                            counter.NextValue();
                            discovered.Add(counter);
                        }
                        catch
                        {
                            counter?.Dispose();
                        }
                    }
                }
            }
            catch
            {
                foreach (var c in discovered) c.Dispose();
                discovered.Clear();
            }

            PerformanceCounter? memCounter = null;
            try
            {
                if (!_disposed && PerformanceCounterCategory.Exists("GPU Adapter Memory"))
                {
                    var memCat = new PerformanceCounterCategory("GPU Adapter Memory");
                    var firstInstance = memCat.GetInstanceNames().FirstOrDefault();
                    if (!string.IsNullOrEmpty(firstInstance))
                    {
                        memCounter = new PerformanceCounter("GPU Adapter Memory", "Dedicated Usage", firstInstance);
                        memCounter.NextValue();
                    }
                }
            }
            catch
            {
                memCounter?.Dispose();
                memCounter = null;
            }

            List<PerformanceCounter> oldGpuCounters;
            PerformanceCounter? oldMemCounter = null;

            lock (_countersLock)
            {
                if (_disposed)
                {
                    foreach (var c in discovered) c.Dispose();
                    memCounter?.Dispose();
                    return;
                }

                oldGpuCounters = new List<PerformanceCounter>(_gpuEngineCounters);
                _gpuEngineCounters.Clear();
                _gpuEngineCounters.AddRange(discovered);

                if (memCounter != null)
                {
                    oldMemCounter = _gpuDedicatedMemoryCounter;
                    _gpuDedicatedMemoryCounter = memCounter;
                }

                _lastGpuRefreshUtc = DateTime.UtcNow;
            }

            foreach (var old in oldGpuCounters)
            {
                try { old.Dispose(); } catch { }
            }
            oldMemCounter?.Dispose();
        }

        private void InitializeStaticHardwareInfoOnce()
        {
            Task.Run(() =>
            {
                try
                {
                    using var cpuSearcher = new ManagementObjectSearcher("SELECT Name FROM Win32_Processor");
                    using ManagementObjectCollection cpuResults = cpuSearcher.Get();
                    foreach (ManagementBaseObject obj in cpuResults)
                    {
                        using (obj)
                        {
                            _cpuModel = obj["Name"]?.ToString()?.Trim() ?? string.Empty;
                            break;
                        }
                    }
                }
                catch { }

                try
                {
                    using var gpuSearcher = new ManagementObjectSearcher("SELECT Name, AdapterRAM FROM Win32_VideoController");
                    using ManagementObjectCollection gpuResults = gpuSearcher.Get();
                    var gpuCandidates = new List<(string Name, ulong VramBytes, bool IsSoftware)>();
                    foreach (ManagementBaseObject obj in gpuResults)
                    {
                        using (obj)
                        {
                            string name = obj["Name"]?.ToString()?.Trim() ?? string.Empty;
                            ulong vramBytes = Win32HardwareHelpers.ReadGpuMemoryBytesFromRegistry(name);
                            if (vramBytes == 0 && obj["AdapterRAM"] != null)
                            {
                                vramBytes = Convert.ToUInt64(obj["AdapterRAM"]);
                            }
                            bool isSoftware = Win32HardwareHelpers.IsSoftwareGpuAdapter(name);
                            gpuCandidates.Add((name, vramBytes, isSoftware));
                        }
                    }

                    if (gpuCandidates.Count > 0)
                    {
                        var best = gpuCandidates
                            .OrderBy(c => c.IsSoftware ? 1 : 0)
                            .ThenByDescending(c => c.VramBytes)
                            .First();
                        _gpuModel = best.Name;
                        if (best.VramBytes > 0)
                        {
                            _gpuVramTotalGb = Math.Round(best.VramBytes / 1024.0 / 1024.0 / 1024.0, 2);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[WmiTelemetryService] GPU init error: {ex.Message}");
                }
            });
        }

        public Task<TelemetrySnapshot> GetSnapshotAsync()
        {
            return Task.Run(() =>
            {
                var snapshot = new TelemetrySnapshot
                {
                    CpuModel = _cpuModel,
                    GpuModel = _gpuModel,
                    GpuVramTotalGB = _gpuVramTotalGb
                };

                if (_disposed) return snapshot;

                TriggerGpuCounterRefreshIfNeeded();

                snapshot.CpuUsage = GetCpuUsageSafe();

                var memStatus = new MEMORYSTATUSEX
                {
                    dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX))
                };
                if (GlobalMemoryStatusEx(ref memStatus))
                {
                    snapshot.RamTotalGB = Math.Round(memStatus.ullTotalPhys / 1024.0 / 1024.0 / 1024.0, 2);
                    snapshot.RamUsedGB = Math.Round((memStatus.ullTotalPhys - memStatus.ullAvailPhys) / 1024.0 / 1024.0 / 1024.0, 2);
                    snapshot.RamUsagePercentage = memStatus.dwMemoryLoad;
                }

                snapshot.GpuUsage = GetGpuUsageSafe();
                snapshot.GpuVramUsedGB = GetGpuVramUsedSafe();
                snapshot.DiskActiveTime = GetDiskActiveTimeSafe();

                return snapshot;
            });
        }

        private double GetCpuUsageSafe()
        {
            lock (_countersLock)
            {
                if (!_disposed && _cpuCounter != null)
                {
                    try
                    {
                        return ClampPercentage(_cpuCounter.NextValue());
                    }
                    catch { }
                }
            }

            if (GetSystemTimes(out long idleTime, out long kernelTime, out long userTime))
            {
                lock (_timesLock)
                {
                    long dIdle = idleTime - _prevIdleTime;
                    long dKernel = kernelTime - _prevKernelTime;
                    long dUser = userTime - _prevUserTime;

                    _prevIdleTime = idleTime;
                    _prevKernelTime = kernelTime;
                    _prevUserTime = userTime;

                    long total = dKernel + dUser;
                    if (total > 0)
                    {
                        double cpu = ((total - dIdle) * 100.0) / total;
                        return ClampPercentage(cpu);
                    }
                }
            }

            return 0.0;
        }

        private double GetGpuUsageSafe()
        {
            double sum = 0;
            List<PerformanceCounter>? deadCounters = null;

            lock (_countersLock)
            {
                if (_disposed || _gpuEngineCounters.Count == 0) return 0.0;

                foreach (var counter in _gpuEngineCounters)
                {
                    try
                    {
                        float val = counter.NextValue();
                        if (float.IsFinite(val) && val > 0)
                        {
                            sum += val;
                        }
                    }
                    catch
                    {
                        deadCounters ??= new List<PerformanceCounter>();
                        deadCounters.Add(counter);
                    }
                }

                if (deadCounters != null)
                {
                    foreach (var dead in deadCounters)
                    {
                        _gpuEngineCounters.Remove(dead);
                    }
                }
            }

            if (deadCounters != null)
            {
                foreach (var dead in deadCounters)
                {
                    try { dead.Dispose(); } catch { }
                }
            }

            return ClampPercentage(sum);
        }

        private double GetGpuVramUsedSafe()
        {
            lock (_countersLock)
            {
                if (_disposed || _gpuDedicatedMemoryCounter == null) return 0.0;
                try
                {
                    float bytes = _gpuDedicatedMemoryCounter.NextValue();
                    if (!float.IsFinite(bytes) || bytes < 0) return 0.0;
                    return Math.Round(bytes / 1024.0 / 1024.0 / 1024.0, 2);
                }
                catch
                {
                    return 0.0;
                }
            }
        }

        private double GetDiskActiveTimeSafe()
        {
            lock (_countersLock)
            {
                if (_disposed || _diskCounter == null) return 0.0;
                try
                {
                    return ClampPercentage(_diskCounter.NextValue());
                }
                catch
                {
                    return 0.0;
                }
            }
        }

        private static double ClampPercentage(double value)
        {
            if (!double.IsFinite(value)) return 0.0;
            return Math.Clamp(Math.Round(value, 1), 0.0, 100.0);
        }

        public async Task StartMonitoring(Action<TelemetrySnapshot> onSnapshotUpdated, CancellationToken token)
        {
            try
            {
                using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
                while (!_disposed && await timer.WaitForNextTickAsync(token))
                {
                    if (token.IsCancellationRequested || _disposed) break;
                    var snapshot = await GetSnapshotAsync();
                    onSnapshotUpdated(snapshot);
                }
            }
            catch (OperationCanceledException)
            {
                // Expected on shutdown
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[WmiTelemetryService] StartMonitoring error: {ex.Message}");
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            lock (_countersLock)
            {
                _cpuCounter?.Dispose();
                _cpuCounter = null;

                _diskCounter?.Dispose();
                _diskCounter = null;

                _gpuDedicatedMemoryCounter?.Dispose();
                _gpuDedicatedMemoryCounter = null;

                foreach (var counter in _gpuEngineCounters)
                {
                    try { counter.Dispose(); } catch { }
                }
                _gpuEngineCounters.Clear();
            }

            GC.SuppressFinalize(this);
        }
    }
}
