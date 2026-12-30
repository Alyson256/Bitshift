using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Bitshift.ViewModels.Dashboard
{
    internal sealed record SpecsReportData(
        string TitleLabel,
        string CpuCardTitle,
        string CpuModel,
        double CpuUsage,
        string CpuManufacturer,
        string CpuCoresThreads,
        string CpuBaseBoost,
        string CpuCacheL3,
        string CpuSocket,
        string CpuVirtualization,
        string GpuCardTitle,
        string GpuModel,
        double GpuUsage,
        double GpuVramUsedGb,
        double GpuVramTotalGb,
        string GpuVram,
        string GpuDirectX,
        string GpuDriver,
        string GpuMonitor,
        string GpuResolution,
        string RamCardTitle,
        string RamSummary,
        double RamUsagePercentage,
        double RamUsedGb,
        double RamTotalGb,
        string RamTotalCapacity,
        string RamType,
        string RamSpeed,
        string RamSlots,
        string RamPartNumber,
        string DiskCardTitle,
        double DiskActiveTime,
        string DiskActivityLabel,
        string NoDisksLabel,
        IReadOnlyList<OverviewSpecEntry> StorageItems,
        string GeneralSpecsSectionLabel,
        IReadOnlyList<OverviewCategoryGroup> GeneralSpecCategories,
        string CurrentLoadLabel,
        string ManufacturerLabel,
        string CoresThreadsLabel,
        string BaseBoostLabel,
        string CacheL3Label,
        string SocketLabel,
        string VirtualizationLabel,
        string GpuVramLabel,
        string GpuDirectXLabel,
        string GpuDriverLabel,
        string GpuMonitorLabel,
        string GpuDisplayLabel,
        string TotalCapacityLabel,
        string MemTypeLabel,
        string MemSpeedLabel,
        string MemSlotsLabel,
        string MemPartNoLabel);

    /// <summary>
    /// Pure, UI-independent formatter for hardware specifications reports (Plain Text and JSON).
    /// Produces strictly generic hardware metrics with zero PII (no username, hostname, IP, MAC, or keys).
    /// </summary>
    internal static class SpecsReportBuilder
    {
        private static readonly JsonSerializerOptions IndentedJsonOptions = new() { WriteIndented = true };

        public static string BuildPlainText(SpecsReportData data, CultureInfo culture)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"BitShift — {data.TitleLabel}");
            sb.AppendLine(DateTime.Now.ToString("G", culture));
            sb.AppendLine(new string('=', 48));
            sb.AppendLine();

            AppendSection(sb, $"[{data.CpuCardTitle}] {data.CpuModel}",
                (data.CurrentLoadLabel, $"{data.CpuUsage.ToString("F1", culture)}%"),
                (data.ManufacturerLabel, data.CpuManufacturer),
                (data.CoresThreadsLabel, data.CpuCoresThreads),
                (data.BaseBoostLabel, data.CpuBaseBoost),
                (data.CacheL3Label, data.CpuCacheL3),
                (data.SocketLabel, data.CpuSocket),
                (data.VirtualizationLabel, data.CpuVirtualization));

            AppendSection(sb, $"[{data.GpuCardTitle}] {data.GpuModel}",
                (data.CurrentLoadLabel, $"{data.GpuUsage.ToString("F0", culture)}% ({data.GpuVramUsedGb.ToString("F1", culture)} / {data.GpuVramTotalGb.ToString("F1", culture)} GB VRAM)"),
                (data.GpuVramLabel, data.GpuVram),
                (data.GpuDirectXLabel, data.GpuDirectX),
                (data.GpuDriverLabel, data.GpuDriver),
                (data.GpuMonitorLabel, data.GpuMonitor),
                (data.GpuDisplayLabel, data.GpuResolution));

            AppendSection(sb, $"[{data.RamCardTitle}] {data.RamSummary}",
                (data.CurrentLoadLabel, $"{data.RamUsagePercentage.ToString("F0", culture)}% ({data.RamUsedGb.ToString("F1", culture)} / {data.RamTotalGb.ToString("F1", culture)} GB)"),
                (data.TotalCapacityLabel, data.RamTotalCapacity),
                (data.MemTypeLabel, data.RamType),
                (data.MemSpeedLabel, data.RamSpeed),
                (data.MemSlotsLabel, data.RamSlots),
                (data.MemPartNoLabel, data.RamPartNumber));

            sb.AppendLine($"[{data.DiskCardTitle}]");
            sb.AppendLine($"  {data.DiskActivityLabel}: {data.DiskActiveTime.ToString("F1", culture)}%");
            if (data.StorageItems.Count == 0)
            {
                sb.AppendLine($"  {data.NoDisksLabel}");
            }
            else
            {
                foreach (var disk in data.StorageItems)
                {
                    sb.AppendLine($"  {disk.Label}: {disk.Value}");
                }
            }

            if (data.GeneralSpecCategories.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine($"[{data.GeneralSpecsSectionLabel}]");
                foreach (var group in data.GeneralSpecCategories)
                {
                    sb.AppendLine($"- {group.Name}");
                    foreach (var item in group.Items)
                    {
                        sb.AppendLine($"  {item.Label}: {item.Value}");
                    }
                }
            }

            return sb.ToString();
        }

        public static string BuildJson(SpecsReportData data)
        {
            var payload = new
            {
                generatedAt = DateTime.UtcNow.ToString("O"),
                cpu = new
                {
                    model = data.CpuModel,
                    usagePercent = data.CpuUsage,
                    manufacturer = data.CpuManufacturer,
                    coresThreads = data.CpuCoresThreads,
                    baseBoost = data.CpuBaseBoost,
                    cacheL3 = data.CpuCacheL3,
                    socket = data.CpuSocket,
                    virtualization = data.CpuVirtualization
                },
                gpu = new
                {
                    model = data.GpuModel,
                    usagePercent = data.GpuUsage,
                    vramUsedGb = data.GpuVramUsedGb,
                    vramTotalGb = data.GpuVramTotalGb,
                    vram = data.GpuVram,
                    directX = data.GpuDirectX,
                    driver = data.GpuDriver,
                    monitor = data.GpuMonitor,
                    resolution = data.GpuResolution
                },
                ram = new
                {
                    summary = data.RamSummary,
                    usagePercent = data.RamUsagePercentage,
                    usedGb = data.RamUsedGb,
                    totalGb = data.RamTotalGb,
                    capacity = data.RamTotalCapacity,
                    type = data.RamType,
                    speed = data.RamSpeed,
                    slots = data.RamSlots,
                    partNumber = data.RamPartNumber
                },
                storage = new
                {
                    activePercent = data.DiskActiveTime,
                    drives = data.StorageItems.Select(d => new { label = d.Label, value = d.Value }).ToArray()
                },
                general = data.GeneralSpecCategories.Select(g => new
                {
                    category = g.Name,
                    items = g.Items.Select(i => new { label = i.Label, value = i.Value }).ToArray()
                }).ToArray()
            };

            return JsonSerializer.Serialize(payload, IndentedJsonOptions);
        }

        private static void AppendSection(
            StringBuilder sb,
            string header,
            params (string Label, string Value)[] entries)
        {
            sb.AppendLine(header);
            foreach (var (label, value) in entries)
            {
                sb.AppendLine($"  {label}: {value}");
            }
            sb.AppendLine();
        }
    }
}
