using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Bitshift.Models
{
    public enum LogStatusLevel
    {
        Info,
        Success,
        Warning,
        Error
    }

    public sealed class ConsoleLogEntry
    {
        private static readonly Regex AnsiEscapeRegex = new(@"\x1B\[[0-9;?]*[ -/]*[@-~]", RegexOptions.Compiled);
        private static readonly Regex ZeroFailuresSummaryRegex = new(@"\bFAILED\s*[:=]\s*0\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public string Timestamp { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public LogStatusLevel Level { get; init; } = LogStatusLevel.Info;
        public string IconGlyph { get; init; } = "\uE76C";

        public static ConsoleLogEntry FromRawLine(string rawLine)
        {
            string cleaned = (rawLine ?? string.Empty).Replace("\0", string.Empty, StringComparison.Ordinal);
            cleaned = AnsiEscapeRegex.Replace(cleaned, string.Empty).Trim();
            LogStatusLevel level = Classify(cleaned);

            return new ConsoleLogEntry
            {
                Timestamp = DateTime.Now.ToString("HH:mm:ss", CultureInfo.CurrentCulture),
                Message = cleaned,
                Level = level,
                IconGlyph = level switch
                {
                    LogStatusLevel.Error => "\uEA39",
                    LogStatusLevel.Warning => "\uE7BA",
                    LogStatusLevel.Success => "\uE73E",
                    _ => "\uE76C"
                }
            };
        }

        public static LogStatusLevel Classify(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return LogStatusLevel.Info;

            string upper = line.ToUpperInvariant();
            bool hasZeroFailuresSummary = ZeroFailuresSummaryRegex.IsMatch(line);

            if (upper.Contains("[ERRO]")
                || upper.Contains("[ERR]")
                || upper.Contains("[ERROR]")
                || upper.Contains("[SECURITY]")
                || upper.Contains("[FAIL]")
                || upper.Contains("— FAILED")
                || upper.Contains("- FAILED")
                || (!hasZeroFailuresSummary && upper.Contains("FAILED"))
                || upper.Contains("FALHA")
                || upper.Contains("EXCEÇÃO")
                || upper.Contains("EXCEPTION")
                || upper.Contains("ACCESS DENIED")
                || upper.Contains("ACESSO NEGADO"))
            {
                return LogStatusLevel.Error;
            }

            if (upper.Contains("[AVISO]")
                || upper.Contains("[WARN]")
                || upper.Contains("[WARNING]")
                || upper.Contains("[SKIP]")
                || upper.Contains("[!]")
                || upper.Contains("SKIPPED")
                || upper.Contains("SKIPPING")
                || upper.Contains("IGNORADO")
                || upper.Contains("NOT FOUND")
                || upper.Contains("NÃO ENCONTRADO")
                || upper.Contains("ALREADY")
                || upper.Contains("CANCELAD")
                || upper.Contains("ABORTED"))
            {
                return LogStatusLevel.Warning;
            }

            if (upper.Contains("[OK]")
                || upper.Contains("[+]")
                || upper.Contains('✓')
                || upper.Contains("SUCESSO")
                || upper.Contains("SUCCESS")
                || upper.Contains("CONCLUÍD")
                || upper.Contains("COMPLETED")
                || upper.Contains("REMOVED:")
                || upper.Contains("APPLIED"))
            {
                return LogStatusLevel.Success;
            }

            return LogStatusLevel.Info;
        }
    }
}
