using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services
{
    /// <summary>
    /// Submits voluntary anonymous user feedback to Supabase PostgreSQL via parameterized RPC over HTTPS.
    /// Zero direct PostgreSQL credentials are embedded in the desktop client.
    /// </summary>
    public sealed class SupabaseFeedbackService : IFeedbackService, IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalizationService _localizationService;
        private readonly SemaphoreSlim _submitGate = new(1, 1);
        private DateTime _lastSubmitAttemptUtc = DateTime.MinValue;
        private static readonly TimeSpan MinSubmitCooldown = TimeSpan.FromSeconds(15);

        public SupabaseFeedbackService(ILocalizationService localizationService)
        {
            _localizationService = localizationService;
            var handler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(5)
            };

            _httpClient = new HttpClient(handler, disposeHandler: true)
            {
                Timeout = TimeSpan.FromSeconds(10)
            };
            _httpClient.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue("BitShift", AppVersionProvider.Version));
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<FeedbackSubmitResult> SubmitFeedbackAsync(
            FeedbackSubmission submission,
            CancellationToken cancellationToken = default)
        {
            FeedbackSanitizationResult sanitized = FeedbackSanitizer.SanitizeAndValidate(submission.Comment);
            if (!sanitized.IsValid)
            {
                return new FeedbackSubmitResult(
                    false,
                    _localizationService.Get(sanitized.ErrorKey ?? "feedbackCommentInvalidChars"));
            }

            if (string.IsNullOrWhiteSpace(AppLinks.SupabaseUrl) ||
                string.IsNullOrWhiteSpace(AppLinks.SupabaseAnonKey) ||
                AppLinks.SupabaseAnonKey.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                return new FeedbackSubmitResult(
                    false,
                    _localizationService.Get("feedbackNotConfigured"));
            }

            await _submitGate.WaitAsync(cancellationToken);
            try
            {
                DateTime utcNow = DateTime.UtcNow;
                if (utcNow - _lastSubmitAttemptUtc < MinSubmitCooldown)
                {
                    return new FeedbackSubmitResult(
                        false,
                        _localizationService.Get("feedbackCooldownActive"));
                }

                string endpoint = BuildRpcEndpoint(AppLinks.SupabaseUrl);
                var payload = new
                {
                    p_helpful = submission.Helpful,
                    p_rating = (short)Math.Clamp(submission.Rating, 1, 5),
                    p_comment = sanitized.SanitizedComment,
                    p_app_version = submission.AppVersion,
                    p_language = submission.Language
                };

                string json = JsonSerializer.Serialize(payload);
                using var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
                request.Headers.Add("apikey", AppLinks.SupabaseAnonKey);

                // New Supabase publishable keys (sb_publishable_...) must NOT be sent as Bearer JWTs.
                if (!AppLinks.SupabaseAnonKey.StartsWith("sb_publishable_", StringComparison.OrdinalIgnoreCase))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AppLinks.SupabaseAnonKey);
                }

                using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken);
                _lastSubmitAttemptUtc = DateTime.UtcNow;

                if (response.IsSuccessStatusCode)
                {
                    return new FeedbackSubmitResult(true);
                }

                return new FeedbackSubmitResult(
                    false,
                    _localizationService.Format("feedbackHttpErrorFormat", (int)response.StatusCode));
            }
            catch (OperationCanceledException)
            {
                return new FeedbackSubmitResult(false, _localizationService.Get("batchCancelledErr"));
            }
            catch (Exception ex)
            {
                return new FeedbackSubmitResult(
                    false,
                    _localizationService.Format("feedbackSendErrorFormat", ex.Message));
            }
            finally
            {
                _submitGate.Release();
            }
        }

        private static string BuildRpcEndpoint(string rawBaseUrl)
        {
            string trimmed = rawBaseUrl.Trim().TrimEnd('/');
            if (trimmed.EndsWith("/rest/v1", StringComparison.OrdinalIgnoreCase))
            {
                trimmed = trimmed[..^"/rest/v1".Length];
            }

            return $"{trimmed}/rest/v1/rpc/submit_bitshift_feedback";
        }

        public void Dispose()
        {
            _httpClient.Dispose();
            _submitGate.Dispose();
        }
    }
}
