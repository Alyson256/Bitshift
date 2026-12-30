using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    public sealed class UpdateCheckService : IUpdateCheckService, IDisposable
    {
        private const string Owner = AppLinks.RepositoryOwner;
        private const string Repo = AppLinks.RepositoryName;
        private static string AppVersion => AppVersionProvider.Version;

        private readonly HttpClient _httpClient;

        public string CurrentVersion => AppVersion;
        public string RepositoryUrl => AppLinks.RepositoryUrl;
        private static string ReleasesUrl => AppLinks.ReleasesUrl;

        public UpdateCheckService()
        {
            var handler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(5)
            };

            _httpClient = new HttpClient(handler, disposeHandler: true)
            {
                Timeout = TimeSpan.FromSeconds(8)
            };
            _httpClient.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue("Bitshift", AppVersion));
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        }

        public async Task<UpdateCheckResult> PingAsync(CancellationToken cancellationToken = default)
        {
            var sw = Stopwatch.StartNew();

            try
            {
                string releaseEndpoint = $"https://api.github.com/repos/{Owner}/{Repo}/releases/latest";
                using HttpResponseMessage releaseResponse = await _httpClient.GetAsync(releaseEndpoint, cancellationToken);

                if (releaseResponse.IsSuccessStatusCode)
                {
                    string json = await releaseResponse.Content.ReadAsStringAsync(cancellationToken);
                    sw.Stop();

                    using JsonDocument doc = JsonDocument.Parse(json);
                    string rawTag = doc.RootElement.TryGetProperty("tag_name", out JsonElement tagEl)
                        ? tagEl.GetString() ?? AppVersion
                        : AppVersion;
                    string rawHtmlUrl = doc.RootElement.TryGetProperty("html_url", out JsonElement urlEl)
                        ? urlEl.GetString() ?? ReleasesUrl
                        : ReleasesUrl;

                    string htmlUrl = IsTrustedReleaseUrl(rawHtmlUrl) ? rawHtmlUrl : ReleasesUrl;
                    string latest = NormalizeVersion(rawTag);
                    bool hasUpdate = CompareSemver(latest, AppVersion) > 0;

                    return new UpdateCheckResult(
                        hasUpdate ? UpdateCheckStatus.UpdateAvailable : UpdateCheckStatus.UpToDate,
                        AppVersion,
                        latest,
                        htmlUrl,
                        Math.Max(1, sw.ElapsedMilliseconds),
                        null);
                }

                // Fallback to tags if repository has no published releases yet
                if (releaseResponse.StatusCode == HttpStatusCode.NotFound)
                {
                    string tagsEndpoint = $"https://api.github.com/repos/{Owner}/{Repo}/tags?per_page=10";
                    using HttpResponseMessage tagsResponse = await _httpClient.GetAsync(tagsEndpoint, cancellationToken);

                    if (tagsResponse.IsSuccessStatusCode)
                    {
                        string tagsJson = await tagsResponse.Content.ReadAsStringAsync(cancellationToken);
                        sw.Stop();

                        using JsonDocument tagsDoc = JsonDocument.Parse(tagsJson);
                        if (tagsDoc.RootElement.ValueKind == JsonValueKind.Array &&
                            tagsDoc.RootElement.GetArrayLength() > 0)
                        {
                            bool allowPrerelease = AppVersion.Contains('-', StringComparison.Ordinal);
                            string? bestVersion = null;
                            string? bestRawTag = null;

                            foreach (JsonElement tagEl in tagsDoc.RootElement.EnumerateArray())
                            {
                                string? candidateRaw = tagEl.TryGetProperty("name", out JsonElement nameEl)
                                    ? nameEl.GetString()
                                    : null;
                                if (string.IsNullOrWhiteSpace(candidateRaw)) continue;

                                string candidateNorm = NormalizeVersion(candidateRaw);
                                if (!allowPrerelease && candidateNorm.Contains('-', StringComparison.Ordinal))
                                {
                                    continue;
                                }

                                if (bestVersion == null || CompareSemver(candidateNorm, bestVersion) > 0)
                                {
                                    bestVersion = candidateNorm;
                                    bestRawTag = candidateRaw;
                                }
                            }

                            if (bestVersion != null && bestRawTag != null)
                            {
                                bool hasUpdate = CompareSemver(bestVersion, AppVersion) > 0;
                                string tagUrl = $"{RepositoryUrl}/releases/tag/{Uri.EscapeDataString(bestRawTag)}";

                                return new UpdateCheckResult(
                                    hasUpdate ? UpdateCheckStatus.UpdateAvailable : UpdateCheckStatus.UpToDate,
                                    AppVersion,
                                    bestVersion,
                                    tagUrl,
                                    Math.Max(1, sw.ElapsedMilliseconds),
                                    null);
                            }
                        }

                        return new UpdateCheckResult(
                            UpdateCheckStatus.UpToDate,
                            AppVersion,
                            AppVersion,
                            ReleasesUrl,
                            Math.Max(1, sw.ElapsedMilliseconds),
                            null);
                    }
                }

                sw.Stop();
                return new UpdateCheckResult(
                    UpdateCheckStatus.Error,
                    AppVersion,
                    AppVersion,
                    ReleasesUrl,
                    Math.Max(1, sw.ElapsedMilliseconds),
                    $"HTTP {(int)releaseResponse.StatusCode}");
            }
            catch (Exception ex)
            {
                sw.Stop();
                return new UpdateCheckResult(
                    UpdateCheckStatus.Error,
                    AppVersion,
                    AppVersion,
                    ReleasesUrl,
                    Math.Max(1, sw.ElapsedMilliseconds),
                    ex.Message);
            }
        }

        internal static bool IsTrustedReleaseUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;
            return url.StartsWith($"{AppLinks.RepositoryUrl}/", StringComparison.OrdinalIgnoreCase)
                || string.Equals(url, AppLinks.RepositoryUrl, StringComparison.OrdinalIgnoreCase);
        }

        internal static string NormalizeVersion(string rawTag)
        {
            string trimmed = (rawTag ?? string.Empty).Trim();
            if (trimmed.StartsWith("v", StringComparison.OrdinalIgnoreCase))
            {
                trimmed = trimmed[1..];
            }

            int plusIdx = trimmed.IndexOf('+');
            if (plusIdx >= 0)
            {
                trimmed = trimmed[..plusIdx];
            }

            return string.IsNullOrWhiteSpace(trimmed) ? AppVersion : trimmed;
        }

        internal static int CompareSemver(string a, string b)
        {
            ParseSemver(a, out int[] coreA, out string? preA);
            ParseSemver(b, out int[] coreB, out string? preB);

            int length = Math.Max(coreA.Length, coreB.Length);
            for (int i = 0; i < length; i++)
            {
                int valA = i < coreA.Length ? coreA[i] : 0;
                int valB = i < coreB.Length ? coreB[i] : 0;

                if (valA > valB) return 1;
                if (valA < valB) return -1;
            }

            // Per SemVer 2.0: 4.6.0-beta.1 < 4.6.0
            bool hasPreA = !string.IsNullOrEmpty(preA);
            bool hasPreB = !string.IsNullOrEmpty(preB);

            if (!hasPreA && !hasPreB) return 0;
            if (!hasPreA && hasPreB) return 1;
            if (hasPreA && !hasPreB) return -1;

            string[] idsA = preA!.Split('.');
            string[] idsB = preB!.Split('.');
            int preLen = Math.Max(idsA.Length, idsB.Length);

            for (int i = 0; i < preLen; i++)
            {
                if (i >= idsA.Length) return -1;
                if (i >= idsB.Length) return 1;

                bool numA = int.TryParse(idsA[i], out int nA);
                bool numB = int.TryParse(idsB[i], out int nB);

                if (numA && numB)
                {
                    if (nA != nB) return nA.CompareTo(nB);
                }
                else if (numA != numB)
                {
                    return numA ? -1 : 1;
                }
                else
                {
                    int cmp = string.Compare(idsA[i], idsB[i], StringComparison.OrdinalIgnoreCase);
                    if (cmp != 0) return cmp;
                }
            }

            return 0;
        }

        private static void ParseSemver(string raw, out int[] coreParts, out string? prerelease)
        {
            string normalized = NormalizeVersion(raw);
            int dashIdx = normalized.IndexOf('-');
            string coreStr = dashIdx >= 0 ? normalized[..dashIdx] : normalized;
            prerelease = dashIdx >= 0 ? normalized[(dashIdx + 1)..] : null;

            string[] rawParts = coreStr.Split('.');
            int len = Math.Max(rawParts.Length, 3);
            coreParts = new int[len];
            for (int i = 0; i < rawParts.Length; i++)
            {
                coreParts[i] = int.TryParse(rawParts[i], out int parsed) ? parsed : 0;
            }
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }
}
