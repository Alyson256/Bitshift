using System;
using System.Globalization;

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
        public string Timestamp { get; init; } = string.Empty;
        public string Message { get; init; } = string.Empty;
        public LogStatusLevel Level { get; init; } = LogStatusLevel.Info;
        public string IconGlyph { get; init; } = "\uE76C";

        public static ConsoleLogEntry FromRawLine(string rawLine)
        {
            string message = (rawLine ?? string.Empty).Trim();
            LogStatusLevel level = Classify(message);

            return new ConsoleLogEntry
            {
                Timestamp = DateTime.Now.ToString("HH:mm:ss", CultureInfo.CurrentCulture),
                Message = message,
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

            if (upper.Contains("[ERRO]")
                || upper.Contains("[ERR]")
                || upper.Contains("[ERROR]")
                || upper.Contains("[FAIL]")
                || upper.Contains("— FAILED")
                || upper.Contains("FAILED")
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
                || upper.Contains("[SKIP]")
                || upper.Contains("[!]")
                || upper.Contains("SKIPPED")
                || upper.Contains("SKIPPING")
                || upper.Contains("IGNORADO")
                || upper.Contains("NOT FOUND")
                || upper.Contains("NÃO ENCONTRADO")
                || upper.Contains("ALREADY")
                || upper.Contains("CANCELAD"))
            {
                return LogStatusLevel.Warning;
            }

            if (upper.Contains("[OK]")
                || upper.Contains("✓")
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
