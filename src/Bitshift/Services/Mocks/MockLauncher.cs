using System.Diagnostics;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services.Mocks
{
    public sealed class MockLauncher : ILauncher
    {
        public void OpenUrl(string url)
        {
            Debug.WriteLine($"[MockLauncher] Would open URL: {url}");
        }

        public bool RelaunchAsAdministrator(string? arguments = null)
        {
            Debug.WriteLine($"[MockLauncher] Administrator restart skipped (args='{arguments}'); UAC is simulated as denied.");
            return false;
        }
    }
}
