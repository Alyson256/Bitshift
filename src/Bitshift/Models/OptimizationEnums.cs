using System;
using System.Collections.Generic;

namespace Bitshift.Models
{
    public enum CleanerCategory
    {
        WindowsCache,
        TempFiles,
        WindowsUpdateCache,
        OldLogs,
        UnusedDownloads,
        RecycleBin
    }

    public enum PowerProfile
    {
        Eco,
        Balanced,
        Performance
    }

    public enum AppView
    {
        Dashboard,
        PcBoost,
        Tweaks,
        Settings,
        About
    }

    public enum BoostSubTab
    {
        Power,
        Cleaner,
        Ram
    }

    internal static class PowerPlanGuids
    {
        internal const string Eco = "a1841308-3541-4fab-bc81-f71556f20b4a";
        internal const string Balanced = "381b4222-f694-41f0-9685-ff5bb260df2e";
        internal const string HighPerformance = "8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c";
        internal const string UltimatePerformance = "e9a42b02-d5df-448d-aa00-03f14749eb61";
    }

    internal static class CleanerCategoryMapper
    {
        internal static readonly CleanerCategory[] All =
        [
            CleanerCategory.WindowsCache,
            CleanerCategory.TempFiles,
            CleanerCategory.WindowsUpdateCache,
            CleanerCategory.OldLogs,
            CleanerCategory.UnusedDownloads,
            CleanerCategory.RecycleBin
        ];

        internal static string ToKey(CleanerCategory category) => category switch
        {
            CleanerCategory.WindowsCache => "win_cache",
            CleanerCategory.TempFiles => "temp_files",
            CleanerCategory.WindowsUpdateCache => "update_cache",
            CleanerCategory.OldLogs => "old_logs",
            CleanerCategory.UnusedDownloads => "unused_files",
            CleanerCategory.RecycleBin => "recycle_bin",
            _ => throw new ArgumentOutOfRangeException(nameof(category), category, null)
        };

        internal static bool TryParse(string? key, out CleanerCategory category)
        {
            switch (key?.Trim().ToLowerInvariant())
            {
                case "win_cache":
                    category = CleanerCategory.WindowsCache;
                    return true;
                case "temp_files":
                    category = CleanerCategory.TempFiles;
                    return true;
                case "update_cache":
                    category = CleanerCategory.WindowsUpdateCache;
                    return true;
                case "old_logs":
                    category = CleanerCategory.OldLogs;
                    return true;
                case "unused_files":
                    category = CleanerCategory.UnusedDownloads;
                    return true;
                case "recycle_bin":
                    category = CleanerCategory.RecycleBin;
                    return true;
                default:
                    category = default;
                    return false;
            }
        }
    }

    internal static class PowerProfileMapper
    {
        internal static PowerProfile Parse(string? profileId) => profileId?.Trim().ToLowerInvariant() switch
        {
            "eco" => PowerProfile.Eco,
            "performance" => PowerProfile.Performance,
            _ => PowerProfile.Balanced
        };

        internal static string ToKey(PowerProfile profile) => profile switch
        {
            PowerProfile.Eco => "eco",
            PowerProfile.Performance => "performance",
            _ => "balanced"
        };

        internal static string ToGuid(PowerProfile profile) => profile switch
        {
            PowerProfile.Eco => PowerPlanGuids.Eco,
            PowerProfile.Performance => PowerPlanGuids.HighPerformance,
            _ => PowerPlanGuids.Balanced
        };

        internal static PowerProfile FromGuid(string? guid) => guid?.Trim().ToLowerInvariant() switch
        {
            PowerPlanGuids.Eco => PowerProfile.Eco,
            PowerPlanGuids.HighPerformance or PowerPlanGuids.UltimatePerformance => PowerProfile.Performance,
            _ => PowerProfile.Balanced
        };
    }

    internal static class AppViewMapper
    {
        internal static bool TryParse(string? viewName, out AppView view)
        {
            switch (viewName?.Trim().ToLowerInvariant())
            {
                case "dashboard":
                    view = AppView.Dashboard;
                    return true;
                case "pcboost":
                    view = AppView.PcBoost;
                    return true;
                case "tweaks":
                    view = AppView.Tweaks;
                    return true;
                case "settings":
                    view = AppView.Settings;
                    return true;
                case "about":
                    view = AppView.About;
                    return true;
                default:
                    view = default;
                    return false;
            }
        }

        internal static string ToKey(AppView view) => view switch
        {
            AppView.Dashboard => "dashboard",
            AppView.PcBoost => "pcboost",
            AppView.Tweaks => "tweaks",
            AppView.Settings => "settings",
            AppView.About => "about",
            _ => "dashboard"
        };
    }

    internal static class BoostSubTabMapper
    {
        internal static bool TryParse(string? tabKey, out BoostSubTab tab)
        {
            switch (tabKey?.Trim().ToLowerInvariant())
            {
                case "power":
                    tab = BoostSubTab.Power;
                    return true;
                case "cleaner":
                    tab = BoostSubTab.Cleaner;
                    return true;
                case "ram":
                    tab = BoostSubTab.Ram;
                    return true;
                default:
                    tab = default;
                    return false;
            }
        }

        internal static string ToKey(BoostSubTab tab) => tab switch
        {
            BoostSubTab.Power => "power",
            BoostSubTab.Cleaner => "cleaner",
            BoostSubTab.Ram => "ram",
            _ => "power"
        };
    }
}
