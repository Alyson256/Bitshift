using System.Threading;
using System.Threading.Tasks;

namespace Bitshift.Services
{
    public enum UpdateCheckStatus
    {
        Idle,
        Checking,
        UpToDate,
        UpdateAvailable,
        Error
    }

    public sealed record UpdateCheckResult(
        UpdateCheckStatus Status,
        string CurrentVersion,
        string LatestVersion,
        string ReleaseUrl,
        long? LatencyMs,
        string? ErrorMessage);

    public interface IUpdateCheckService
    {
        string CurrentVersion { get; }
        string RepositoryUrl { get; }
        Task<UpdateCheckResult> PingAsync(CancellationToken cancellationToken = default);
    }
}
