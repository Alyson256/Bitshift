using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    public sealed class ShellLauncher : ILauncher
    {
        public void OpenUrl(string url)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new ArgumentException("Only absolute HTTP and HTTPS URLs can be opened.", nameof(url));
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = uri.AbsoluteUri,
                    UseShellExecute = true
                });
            }
            catch (Win32Exception ex)
            {
                Debug.WriteLine($"[ShellLauncher] Could not open URL '{uri.AbsoluteUri}': {ex.Message}");
            }
        }

        public bool RelaunchAsAdministrator(string? arguments = null)
        {
            string executablePath = Environment.ProcessPath
                ?? throw new InvalidOperationException("The current executable path is unavailable.");

            string workingDir = Path.GetDirectoryName(executablePath) ?? AppContext.BaseDirectory;

            try
            {
                return Process.Start(new ProcessStartInfo
                {
                    FileName = executablePath,
                    Arguments = arguments ?? string.Empty,
                    WorkingDirectory = workingDir,
                    UseShellExecute = true,
                    Verb = "runas"
                }) != null;
            }
            catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
            {
                return false;
            }
        }
    }
}
