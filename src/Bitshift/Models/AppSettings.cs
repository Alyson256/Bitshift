namespace Bitshift.Models
{
    public class AppSettings
    {
        public bool MinimizeToTray { get; set; } = true;
        public bool ShowTrayNotificationOnMinimize { get; set; } = true;
        public bool AutoCheckUpdatesOnStartup { get; set; } = true;
        public string Language { get; set; } = "pt";
        public bool IsDarkMode { get; set; } = true;
        public int TelemetryRefreshIntervalSeconds { get; set; } = 1;
        public bool UseWindowsAccentColor { get; set; } = true;
        public string CustomAccentColorHex { get; set; } = "#0078D4";
        public string PreferredSupportPlatform { get; set; } = string.Empty;

        // Voluntary feedback prompt & per-user submission frequency capping
        // (max 2x/month with 15-day interval; auto-prompt max 3x lifetime)
        public int FeedbackPromptShownCount { get; set; }
        public bool FeedbackSubmitted { get; set; }
        public bool FeedbackOptedOut { get; set; }
        public string? FeedbackMonthKey { get; set; }
        public int FeedbackMonthPromptCount { get; set; }
        public string? LastFeedbackPromptUtc { get; set; }
        public string? LastFeedbackSubmittedUtc { get; set; }
        public string? FeedbackSubmitMonthKey { get; set; }
        public int FeedbackSubmitMonthCount { get; set; }
        public string? LastKofiNudgeUtc { get; set; }
    }
}
