namespace Bitshift.Models
{
    public sealed record FeedbackSubmission(
        int Rating,
        string Comment,
        string AppVersion,
        string Language)
    {
        public bool Helpful => Rating >= 3;
    }

    public sealed record FeedbackSubmitResult(
        bool Success,
        string? ErrorMessage = null);

    public sealed record FeedbackSanitizationResult(
        bool IsValid,
        string SanitizedComment,
        string? ErrorKey = null);
}
