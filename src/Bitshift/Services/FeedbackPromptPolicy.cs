using System;
using System.Globalization;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    /// <summary>
    /// Enforces voluntary feedback prompt and per-user submission limits:
    /// - Auto-prompt: triggers on first real optimization, max 2x/month (15-day cooldown), max 3x lifetime, stops after submission or opt-out.
    /// - Manual submissions: allowed at most 2x/month with a strict 15-day cooldown per user.
    /// </summary>
    internal static class FeedbackPromptPolicy
    {
        public const int MaxLifetimePrompts = 3;
        public const int MaxMonthlyPrompts = 2;
        public const int MaxMonthlySubmissions = 2;
        public const int MinDaysBetweenPrompts = 15;
        public const int MinDaysBetweenSubmissions = 15;
        public const int MinDaysBetweenKofiNudges = 6;

        public static bool ShouldAutoPrompt(AppSettings settings, DateTime utcNow)
        {
            if (settings.FeedbackSubmitted || settings.FeedbackOptedOut)
            {
                return false;
            }

            if (settings.FeedbackPromptShownCount >= MaxLifetimePrompts)
            {
                return false;
            }

            string currentMonthKey = utcNow.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            int monthlyCount = string.Equals(settings.FeedbackMonthKey, currentMonthKey, StringComparison.Ordinal)
                ? settings.FeedbackMonthPromptCount
                : 0;

            if (monthlyCount >= MaxMonthlyPrompts)
            {
                return false;
            }

            if (settings.FeedbackPromptShownCount == 0)
            {
                return true;
            }

            if (TryParseUtc(settings.LastFeedbackPromptUtc, out DateTime lastPromptUtc) &&
                (utcNow - lastPromptUtc).TotalDays < MinDaysBetweenPrompts)
            {
                return false;
            }

            return true;
        }

        public static bool CanSubmitFeedback(AppSettings settings, DateTime utcNow)
        {
            string currentMonthKey = utcNow.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            int monthlySubmissions = string.Equals(settings.FeedbackSubmitMonthKey, currentMonthKey, StringComparison.Ordinal)
                ? settings.FeedbackSubmitMonthCount
                : 0;

            if (monthlySubmissions >= MaxMonthlySubmissions)
            {
                return false;
            }

            if (TryParseUtc(settings.LastFeedbackSubmittedUtc, out DateTime lastSubmittedUtc) &&
                (utcNow - lastSubmittedUtc).TotalDays < MinDaysBetweenSubmissions)
            {
                return false;
            }

            return true;
        }

        public static void RecordPromptShown(ISettingsService settingsService, DateTime utcNow)
        {
            string monthKey = utcNow.ToString("yyyy-MM", CultureInfo.InvariantCulture);

            settingsService.Update(s =>
            {
                if (!string.Equals(s.FeedbackMonthKey, monthKey, StringComparison.Ordinal))
                {
                    s.FeedbackMonthKey = monthKey;
                    s.FeedbackMonthPromptCount = 0;
                }

                s.FeedbackPromptShownCount++;
                s.FeedbackMonthPromptCount++;
                s.LastFeedbackPromptUtc = utcNow.ToString("O", CultureInfo.InvariantCulture);
            });
        }

        public static void RecordSubmission(ISettingsService settingsService, DateTime utcNow)
        {
            string monthKey = utcNow.ToString("yyyy-MM", CultureInfo.InvariantCulture);

            settingsService.Update(s =>
            {
                if (!string.Equals(s.FeedbackSubmitMonthKey, monthKey, StringComparison.Ordinal))
                {
                    s.FeedbackSubmitMonthKey = monthKey;
                    s.FeedbackSubmitMonthCount = 0;
                }

                s.FeedbackSubmitted = true;
                s.FeedbackSubmitMonthCount++;
                s.LastFeedbackSubmittedUtc = utcNow.ToString("O", CultureInfo.InvariantCulture);
            });
        }

        public static bool ShouldShowKofiNudge(AppSettings settings, DateTime utcNow)
        {
            if (TryParseUtc(settings.LastKofiNudgeUtc, out DateTime lastNudgeUtc) &&
                (utcNow - lastNudgeUtc).TotalDays < MinDaysBetweenKofiNudges)
            {
                return false;
            }

            return true;
        }

        public static void RecordKofiNudgeShown(ISettingsService settingsService, DateTime utcNow)
        {
            settingsService.Update(s =>
            {
                s.LastKofiNudgeUtc = utcNow.ToString("O", CultureInfo.InvariantCulture);
            });
        }

        private static bool TryParseUtc(string? raw, out DateTime utcTime)
        {
            return DateTime.TryParse(
                raw,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out utcTime);
        }
    }
}
