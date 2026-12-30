using System;
using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.Services.Mocks
{
    public sealed class MockFeedbackService : IFeedbackService
    {
        private readonly MockServiceOptions _options;
        private readonly ILocalizationService _localizationService;

        public MockFeedbackService(MockServiceOptions options, ILocalizationService localizationService)
        {
            _options = options;
            _localizationService = localizationService;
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

            await _options.SimulateDelayAsync(250, cancellationToken);
            if (_options.IsError)
            {
                return new FeedbackSubmitResult(false, _localizationService.Get("mockNetworkError"));
            }

            return new FeedbackSubmitResult(true);
        }
    }
}
