using System.Threading;
using System.Threading.Tasks;
using Bitshift.Models;

namespace Bitshift.Services.Abstractions
{
    public interface IFeedbackService
    {
        Task<FeedbackSubmitResult> SubmitFeedbackAsync(
            FeedbackSubmission submission,
            CancellationToken cancellationToken = default);
    }
}
