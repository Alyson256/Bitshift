using System;
using System.Globalization;
using System.IO;
using System.Runtime.Versioning;
using System.Text.Json;
using Microsoft.Win32;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    [SupportedOSPlatform("windows")]
    public sealed class SettingsService : ISettingsService
    {
        private const string FeedbackRegistrySubKey = @"Software\BitShift\Feedback";
        private readonly object _syncLock = new();
        private readonly string _settingsPath;
        private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

        public AppSettings Current { get; private set; }
        public event Action<AppSettings>? SettingsChanged;

        public SettingsService()
        {
            string appDataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Bitshift");
            _settingsPath = Path.Combine(appDataDir, "bitshift_settings.json");
            Current = LoadFromDisk();
        }

        public void Update(Action<AppSettings> applyChanges)
        {
            AppSettings snapshot;
            lock (_syncLock)
            {
                applyChanges(Current);
                SaveToDiskLocked();
                snapshot = Current;
            }

            SettingsChanged?.Invoke(snapshot);
        }

        public void ResetToDefaults()
        {
            AppSettings snapshot;
            lock (_syncLock)
            {
                // Preserve voluntary feedback history so restoring UI defaults never resets rate limits
                var prev = Current;
                Current = new AppSettings
                {
                    FeedbackPromptShownCount = prev.FeedbackPromptShownCount,
                    FeedbackSubmitted = prev.FeedbackSubmitted,
                    FeedbackOptedOut = prev.FeedbackOptedOut,
                    FeedbackMonthKey = prev.FeedbackMonthKey,
                    FeedbackMonthPromptCount = prev.FeedbackMonthPromptCount,
                    LastFeedbackPromptUtc = prev.LastFeedbackPromptUtc,
                    LastFeedbackSubmittedUtc = prev.LastFeedbackSubmittedUtc,
                    FeedbackSubmitMonthKey = prev.FeedbackSubmitMonthKey,
                    FeedbackSubmitMonthCount = prev.FeedbackSubmitMonthCount,
                    LastKofiNudgeUtc = prev.LastKofiNudgeUtc
                };
                SaveToDiskLocked();
                snapshot = Current;
            }

            SettingsChanged?.Invoke(snapshot);
        }

        private AppSettings LoadFromDisk()
        {
            var settings = new AppSettings();
            try
            {
                if (File.Exists(_settingsPath) && !UserStorageSecurity.IsPathOrAncestorReparsePoint(_settingsPath))
                {
                    string json = File.ReadAllText(_settingsPath);
                    var loaded = JsonSerializer.Deserialize<AppSettings>(json);
                    if (loaded != null)
                    {
                        if (loaded.Language != "pt" && loaded.Language != "en")
                        {
                            loaded.Language = "pt";
                        }

                        settings = loaded;
                    }
                }
            }
            catch
            {
                // Fall back safely to defaults if settings file is corrupted or unreadable
            }

            MergeFeedbackStateFromRegistry(settings);
            return settings;
        }

        private void SaveToDiskLocked()
        {
            string? tempPath = null;
            try
            {
                string? dir = Path.GetDirectoryName(_settingsPath);
                if (string.IsNullOrEmpty(dir) || !UserStorageSecurity.EnsurePrivateUserDirectory(dir))
                {
                    return;
                }

                if (File.Exists(_settingsPath) && UserStorageSecurity.IsReparsePoint(_settingsPath))
                {
                    return;
                }

                string json = JsonSerializer.Serialize(Current, _jsonOptions);
                tempPath = $"{_settingsPath}.{Guid.NewGuid():N}.tmp";
                File.WriteAllText(tempPath, json);
                File.Move(tempPath, _settingsPath, overwrite: true);
                tempPath = null;
            }
            catch
            {
                // Keep app running even if disk write fails due to permissions
                if (!string.IsNullOrEmpty(tempPath))
                {
                    try { File.Delete(tempPath); } catch { }
                }
            }

            SaveFeedbackStateToRegistry(Current);
        }

        private static void MergeFeedbackStateFromRegistry(AppSettings settings)
        {
            try
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(FeedbackRegistrySubKey);
                if (key == null) return;

                int regShown = ReadInt(key, "PromptShownCount");
                if (regShown > settings.FeedbackPromptShownCount)
                {
                    settings.FeedbackPromptShownCount = regShown;
                }

                if (ReadInt(key, "Submitted") == 1)
                {
                    settings.FeedbackSubmitted = true;
                }

                if (ReadInt(key, "OptedOut") == 1)
                {
                    settings.FeedbackOptedOut = true;
                }

                string? regMonth = key.GetValue("MonthKey") as string;
                int regMonthCount = ReadInt(key, "MonthPromptCount");
                if (!string.IsNullOrWhiteSpace(regMonth) &&
                    (string.IsNullOrWhiteSpace(settings.FeedbackMonthKey) ||
                     (string.Equals(settings.FeedbackMonthKey, regMonth, StringComparison.Ordinal) &&
                      regMonthCount > settings.FeedbackMonthPromptCount)))
                {
                    settings.FeedbackMonthKey = regMonth;
                    settings.FeedbackMonthPromptCount = regMonthCount;
                }

                settings.LastFeedbackPromptUtc = PickLatestUtc(
                    settings.LastFeedbackPromptUtc,
                    key.GetValue("LastPromptUtc") as string);

                string? regSubmitMonth = key.GetValue("SubmitMonthKey") as string;
                int regSubmitCount = ReadInt(key, "SubmitMonthCount");
                if (!string.IsNullOrWhiteSpace(regSubmitMonth) &&
                    (string.IsNullOrWhiteSpace(settings.FeedbackSubmitMonthKey) ||
                     (string.Equals(settings.FeedbackSubmitMonthKey, regSubmitMonth, StringComparison.Ordinal) &&
                      regSubmitCount > settings.FeedbackSubmitMonthCount)))
                {
                    settings.FeedbackSubmitMonthKey = regSubmitMonth;
                    settings.FeedbackSubmitMonthCount = regSubmitCount;
                }

                settings.LastFeedbackSubmittedUtc = PickLatestUtc(
                    settings.LastFeedbackSubmittedUtc,
                    key.GetValue("LastSubmittedUtc") as string);

                settings.LastKofiNudgeUtc = PickLatestUtc(
                    settings.LastKofiNudgeUtc,
                    key.GetValue("LastKofiNudgeUtc") as string);
            }
            catch
            {
                // Ignore HKCU registry read errors cleanly
            }
        }

        private static void SaveFeedbackStateToRegistry(AppSettings settings)
        {
            try
            {
                using RegistryKey key = Registry.CurrentUser.CreateSubKey(FeedbackRegistrySubKey);
                key.SetValue("PromptShownCount", settings.FeedbackPromptShownCount, RegistryValueKind.DWord);
                key.SetValue("Submitted", settings.FeedbackSubmitted ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("OptedOut", settings.FeedbackOptedOut ? 1 : 0, RegistryValueKind.DWord);
                key.SetValue("MonthKey", settings.FeedbackMonthKey ?? string.Empty, RegistryValueKind.String);
                key.SetValue("MonthPromptCount", settings.FeedbackMonthPromptCount, RegistryValueKind.DWord);
                key.SetValue("LastPromptUtc", settings.LastFeedbackPromptUtc ?? string.Empty, RegistryValueKind.String);
                key.SetValue("SubmitMonthKey", settings.FeedbackSubmitMonthKey ?? string.Empty, RegistryValueKind.String);
                key.SetValue("SubmitMonthCount", settings.FeedbackSubmitMonthCount, RegistryValueKind.DWord);
                key.SetValue("LastSubmittedUtc", settings.LastFeedbackSubmittedUtc ?? string.Empty, RegistryValueKind.String);
                key.SetValue("LastKofiNudgeUtc", settings.LastKofiNudgeUtc ?? string.Empty, RegistryValueKind.String);
            }
            catch
            {
                // Ignore HKCU registry write restrictions cleanly
            }
        }

        private static int ReadInt(RegistryKey key, string valueName)
        {
            return key.GetValue(valueName) is int val ? val : 0;
        }

        private static string? PickLatestUtc(string? first, string? second)
        {
            bool hasFirst = DateTime.TryParse(first, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime dt1);
            bool hasSecond = DateTime.TryParse(second, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime dt2);

            if (hasFirst && hasSecond) return dt1 >= dt2 ? first : second;
            if (hasFirst) return first;
            return hasSecond ? second : null;
        }
    }
}
