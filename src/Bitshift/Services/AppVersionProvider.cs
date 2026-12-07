using System;
using System.Reflection;

namespace Bitshift.Services
{
    /// <summary>
    /// Single source of truth for the application version, read from assembly metadata.
    /// </summary>
    internal static class AppVersionProvider
    {
        public static string Version { get; } = ResolveVersion();

        public static string DisplayVersion => $"v{Version}";

        private static string ResolveVersion()
        {
            var assembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();

            string? infoVersion = assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion;

            if (!string.IsNullOrWhiteSpace(infoVersion))
            {
                // Strip SourceLink/build metadata suffix (e.g. "2.1.0+abc123")
                int plusIndex = infoVersion.IndexOf('+');
                string clean = plusIndex >= 0 ? infoVersion[..plusIndex] : infoVersion;
                if (!string.IsNullOrWhiteSpace(clean))
                {
                    return clean.TrimStart('v', 'V');
                }
            }

            var asmVersion = assembly.GetName().Version;
            if (asmVersion != null)
            {
                return $"{asmVersion.Major}.{asmVersion.Minor}.{Math.Max(0, asmVersion.Build)}";
            }

            return "0.0.0";
        }
    }
}
