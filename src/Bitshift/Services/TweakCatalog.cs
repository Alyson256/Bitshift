using System.Collections.Generic;
using Bitshift.Models;

namespace Bitshift.Services
{
    internal static class TweakCatalog
    {
        public static IReadOnlyList<TweakDefinition> Create()
        {
            return new[]
            {
                new TweakDefinition("sys_restore_point", "01_restore_point.bat", "tweakRestorePoint", "tweakRestorePointDesc", "Create System Restore Point", "Creates a Windows restore point before applying any changes.", "system"),
                new TweakDefinition("perf_services", "02_services_manual.bat", "tweakServices", "tweakServicesDesc", "Set Non-Essential Services to Manual", "Sets telemetry, biometrics, and Xbox services to on-demand manual start.", "performance"),
                new TweakDefinition("priv_recall", "03_disable_recall.bat", "tweakRecall", "tweakRecallDesc", "Disable Windows Recall (Copilot+)", "Blocks background screen captures and AI logging from Windows 11 Recall.", "privacy"),
                new TweakDefinition("priv_telemetry", "04_disable_telemetry.bat", "tweakTelemetry", "tweakTelemetryDesc", "Reduce Telemetry & Diagnostics", "Sets system telemetry and diagnostics to minimal security level.", "privacy"),
                new TweakDefinition("perf_power", "05_power_plan.bat", "tweakPower", "tweakPowerDesc", "High Performance Power Plan", "Activates native High Performance plan and disables USB/disk sleep latency spikes.", "performance"),
                new TweakDefinition("ui_visual", "06_visual_tweaks.bat", "tweakVisual", "tweakVisualDesc", "Visual Fluidity & Latency Tweaks", "Accelerates window animations, menu speeds, and input responsiveness.", "interface"),
                new TweakDefinition("net_tcp", "07_network_tweaks.bat", "tweakNetwork", "tweakNetworkDesc", "Network & Latency Optimization (TCP)", "Tunes TCP/IP buffers, accelerates DNS caching, and reduces packet ping jitter.", "network"),
                new TweakDefinition("priv_privacy", "08_privacy_tweaks.bat", "tweakPrivacy", "tweakPrivacyDesc", "Advanced Privacy & Ad Tracking", "Disables advertising ID, start menu suggestions, and typing history tracking.", "privacy"),
                new TweakDefinition("sys_startup", "09_startup_cleanup.bat", "tweakStartup", "tweakStartupDesc", "Startup Cleanup & Delay Removal", "Removes artificial startup delay keys in the Windows registry during system logon.", "system"),
                new TweakDefinition("sys_bloatware", "11_remove_bloatware.bat", "tweakBloatware", "tweakBloatwareDesc", "Remove Bloatware & UWP Apps", "Removes preinstalled promotional Windows apps and useless background UWP packages.", "system"),
                new TweakDefinition("sys_cleanup", "12_system_cleanup.bat", "tweakCleanup", "tweakCleanupDesc", "Deep Cache & Temp Cleanup", "Clears Windows Update caches, user temp folders, crash dumps, and stale prefetch.", "system"),
                new TweakDefinition("sys_win11_debloat", "13_win11_debloat.bat", "tweakWin11Debloat", "tweakWin11DebloatDesc", "Complete Windows 11 Debloat", "Removes UWP bloatware, Copilot, Recall, taskbar widgets, and sponsored suggestions.", "system"),

                // Network
                new TweakDefinition("net_flush_dns", "18_network_flush_dns.bat", "tweakFlushDns", "tweakFlushDnsDesc", "Flush DNS & Refresh Network Cache", "Clears Windows DNS resolver and ARP caches and re-registers DNS without disconnecting.", "network"),
                new TweakDefinition("net_disable_eee", "19_network_disable_eee.bat", "tweakDisableEee", "tweakDisableEeeDesc", "Disable Ethernet Power Saving & EEE", "Disables Energy-Efficient Ethernet (EEE), Green Ethernet, and adapter sleep saving.", "network"),

                // Repair
                new TweakDefinition("rep_sfc", "14_repair_sfc.bat", "tweakRepairSfc", "tweakRepairSfcDesc", "System File Checker (sfc /scannow)", "Scans and restores integrity of protected Windows system files.", "repair"),
                new TweakDefinition("rep_dism", "15_repair_dism.bat", "tweakRepairDism", "tweakRepairDismDesc", "DISM System Image Repair", "Runs CheckHealth and RestoreHealth to repair the Windows component store.", "repair"),
                new TweakDefinition("rep_chkdsk", "16_repair_chkdsk.bat", "tweakRepairChkdsk", "tweakRepairChkdskDesc", "Disk Integrity Scan (chkdsk /scan)", "Runs a live online NTFS volume health check without requiring an immediate reboot.", "repair"),
                new TweakDefinition("rep_wu_reset", "17_repair_wu_reset.bat", "tweakRepairWu", "tweakRepairWuDesc", "Repair Windows Update Components", "Resets SoftwareDistribution/catroot2 caches and restarts Windows Update services.", "repair")
            };
        }
    }
}
