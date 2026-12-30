using System;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services.Mocks
{
    public sealed class MockUpdateCheckService : IUpdateCheckService
    {
        private readonly MockServiceOptions _options;
        private readonly ILocalizationService? _localizationService;

        public string CurrentVersion => AppVersionProvider.Version;
        public string RepositoryUrl => "https://github.com/Alyson256/Bitshift";

        public MockUpdateCheckService(MockServiceOptions options, ILocalizationService? localizationService = null)
        {
            _options = options;
            _localizationService = localizationService;
        }

        public async Task<UpdateCheckResult> PingAsync(CancellationToken cancellationToken = default)
        {
            var startedAt = DateTime.UtcNow;
            await _options.SimulateDelayAsync(500, cancellationToken);
            long elapsedMilliseconds = Math.Max(1, (long)(DateTime.UtcNow - startedAt).TotalMilliseconds);

            if (_options.IsError)
            {
                return new UpdateCheckResult(
                    UpdateCheckStatus.Error,
                    CurrentVersion,
                    CurrentVersion,
                    $"{RepositoryUrl}/releases",
                    elapsedMilliseconds,
                    _localizationService?.Get("mockNetworkError") ?? "Simulated network failure.");
            }

            bool updateAvailable = _options.UpdateAvailable && !_options.IsEmpty;
            string latestVersion = updateAvailable ? NextMockVersion(CurrentVersion) : CurrentVersion;
            string releaseUrl = updateAvailable
                ? $"{RepositoryUrl}/releases/tag/v{latestVersion}"
                : $"{RepositoryUrl}/releases";

            return new UpdateCheckResult(
                updateAvailable ? UpdateCheckStatus.UpdateAvailable : UpdateCheckStatus.UpToDate,
                CurrentVersion,
                latestVersion,
                releaseUrl,
                elapsedMilliseconds,
                null);
        }

        private static string NextMockVersion(string current)
        {
            return Version.TryParse(current.Split('-')[0], out var parsed)
                ? $"{parsed.Major}.{parsed.Minor + 1}.0"
                : "99.0.0";
        }
    }
}
