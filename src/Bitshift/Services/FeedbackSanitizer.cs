using System;
using System.Text;
using System.Text.RegularExpressions;
using Bitshift.Models;

namespace Bitshift.Services
{
    /// <summary>
    /// Sanitizes and validates voluntary user comments before transmission to Supabase,
    /// blocking control characters, HTML/script markup, and SQL-injection payloads.
    /// </summary>
    internal static class FeedbackSanitizer
    {
        public const int MaxCommentLength = 280;

        private static readonly Regex WhitespaceRegex = new(@"\s+", RegexOptions.Compiled);
        private static readonly Regex HtmlOrScriptRegex = new(
            @"<\s*/?\s*[a-zA-Z]|javascript\s*:|on\w+\s*=",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex SqlInjectionRegex = new(
            @"(;\s*(drop|delete|insert|update|alter|create|exec|execute|truncate)\s+(table|into|from|database|schema|function)\b|\b(drop|truncate)\s+(table|database|schema)\b|/\*|\*/|\bunion\s+(all\s+)?select\b|\bxp_\w+|\bwaitfor\s+delay\b|'\s+or\s+['\d]+\s*=\s*['\d]+)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex ExcessiveRepeatRegex = new(
            @"(.)\1{14,}",
            RegexOptions.Compiled);

        public static FeedbackSanitizationResult SanitizeAndValidate(string? rawComment)
        {
            if (string.IsNullOrWhiteSpace(rawComment))
            {
                return new FeedbackSanitizationResult(true, string.Empty);
            }

            // Strip ASCII control characters, zero-width chars, and stray angle brackets
            var cleanBuilder = new StringBuilder(rawComment.Length);
            foreach (char ch in rawComment)
            {
                if (ch is '\r' or '\n' or '\t')
                {
                    cleanBuilder.Append(' ');
                    continue;
                }

                if (char.IsControl(ch) || ch is '\u200B' or '\u200C' or '\u200D' or '\uFEFF')
                {
                    continue;
                }

                cleanBuilder.Append(ch);
            }

            string normalized = WhitespaceRegex.Replace(cleanBuilder.ToString(), " ").Trim();
            if (normalized.Length == 0)
            {
                return new FeedbackSanitizationResult(true, string.Empty);
            }

            if (normalized.Length > MaxCommentLength)
            {
                return new FeedbackSanitizationResult(false, string.Empty, "feedbackCommentTooLong");
            }

            if (HtmlOrScriptRegex.IsMatch(normalized) || SqlInjectionRegex.IsMatch(normalized) ||
                normalized.Contains('<') || normalized.Contains('>'))
            {
                return new FeedbackSanitizationResult(false, string.Empty, "feedbackCommentInvalidChars");
            }

            if (ExcessiveRepeatRegex.IsMatch(normalized))
            {
                return new FeedbackSanitizationResult(false, string.Empty, "feedbackCommentSpam");
            }

            return new FeedbackSanitizationResult(true, normalized);
        }
    }
}
