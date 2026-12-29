using System;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Text;
using Microsoft.Win32;

namespace Bitshift.Services
{
    internal static class Win32HardwareHelpers
    {
        private const string DisplayClassPath = @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}";

        public static bool IsSoftwareGpuAdapter(string name)
        {
            return name.Contains("Microsoft Basic", StringComparison.OrdinalIgnoreCase)
                || name.Contains("Remote", StringComparison.OrdinalIgnoreCase)
                || name.Contains("Virtual", StringComparison.OrdinalIgnoreCase)
                || name.Contains("Parsec", StringComparison.OrdinalIgnoreCase)
                || name.Contains("Citrix", StringComparison.OrdinalIgnoreCase);
        }

        public static ulong ReadGpuMemoryBytesFromRegistry(string? adapterName = null)
        {
            try
            {
                using var classKey = Registry.LocalMachine.OpenSubKey(DisplayClassPath);
                if (classKey == null) return 0;

                bool filterByName = !string.IsNullOrWhiteSpace(adapterName);
                ulong fallbackBytes = 0;

                foreach (var subName in classKey.GetSubKeyNames())
                {
                    if (!subName.StartsWith("0", StringComparison.Ordinal)) continue;
                    using var subKey = classKey.OpenSubKey(subName);
                    if (subKey == null) continue;

                    ulong bytes = ReadQwMemorySize(subKey.GetValue("HardwareInformation.qwMemorySize"));
                    if (bytes == 0) continue;

                    if (filterByName)
                    {
                        string? desc = subKey.GetValue("DriverDesc")?.ToString();
                        if (!string.IsNullOrWhiteSpace(desc) &&
                            string.Equals(desc.Trim(), adapterName!.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            return bytes;
                        }
                    }
                    else if (bytes > fallbackBytes)
                    {
                        fallbackBytes = bytes;
                    }
                }

                // When searching for a specific adapter by name, return 0 on miss instead of
                // falsely attributing another GPU's VRAM (e.g., dGPU VRAM onto an Intel iGPU).
                return filterByName ? 0 : fallbackBytes;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Win32HardwareHelpers] Registry VRAM read error: {ex.Message}");
                return 0;
            }
        }

        public static ulong ReadQwMemorySize(object? rawVal)
        {
            if (rawVal is long l && l > 0) return (ulong)l;
            if (rawVal is int i && i > 0) return (ulong)i;
            if (rawVal is byte[] bytes && bytes.Length >= 8)
            {
                return BitConverter.ToUInt64(bytes, 0);
            }
            return 0;
        }

        public static (string Name, string SpeedLabel, long Mbps) GetActiveNetworkAdapterSummary()
        {
            try
            {
                var nic = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(n => n.OperationalStatus == OperationalStatus.Up
                                && n.NetworkInterfaceType != NetworkInterfaceType.Loopback
                                && n.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
                    .OrderByDescending(n => n.Speed)
                    .FirstOrDefault();

                if (nic != null)
                {
                    long mbps = nic.Speed > 0 ? nic.Speed / 1_000_000 : 0;
                    string speedText = mbps > 0 ? $"{mbps} Mbps ({nic.NetworkInterfaceType})" : nic.NetworkInterfaceType.ToString();
                    return (nic.Description, speedText, mbps);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Win32HardwareHelpers] NIC read error: {ex.Message}");
            }

            return ("—", "—", 0);
        }

        public static string GetPrimaryMonitorName()
        {
            try
            {
                using var wmiMonitorSearcher = new ManagementObjectSearcher(
                    @"root\wmi",
                    "SELECT UserFriendlyName, Active FROM WmiMonitorID");
                using ManagementObjectCollection results = wmiMonitorSearcher.Get();

                foreach (ManagementBaseObject obj in results)
                {
                    using (obj)
                    {
                        if (obj["Active"] is bool active && !active) continue;

                        if (obj["UserFriendlyName"] is ushort[] rawChars && rawChars.Length > 0)
                        {
                            string decoded = DecodeEdidString(rawChars);
                            if (!string.IsNullOrWhiteSpace(decoded))
                            {
                                return decoded;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Win32HardwareHelpers] WmiMonitorID read skipped: {ex.Message}");
            }

            try
            {
                using var desktopSearcher = new ManagementObjectSearcher(
                    "SELECT Name FROM Win32_DesktopMonitor");
                using ManagementObjectCollection results = desktopSearcher.Get();

                foreach (ManagementBaseObject obj in results)
                {
                    using (obj)
                    {
                        string? name = obj["Name"]?.ToString()?.Trim();
                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            return name;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Win32HardwareHelpers] DesktopMonitor read error: {ex.Message}");
            }

            return "—";
        }

        private static string DecodeEdidString(ushort[] codes)
        {
            var sb = new StringBuilder(codes.Length);
            foreach (ushort code in codes)
            {
                if (code == 0) break;
                if (code >= 32 && code <= 126)
                {
                    sb.Append((char)code);
                }
            }
            return sb.ToString().Trim();
        }
    }
}
