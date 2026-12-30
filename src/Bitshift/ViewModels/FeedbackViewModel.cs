using System;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Bitshift.Models;
using Bitshift.Services;
using Bitshift.Services.Abstractions;

namespace Bitshift.ViewModels
{
    public partial class FeedbackViewModel : ObservableObject, IDisposable
    {
        private readonly IFeedbackService _feedbackService;
        private readonly ISettingsService _settingsService;
        private readonly ILocalizationService _localizationService;
        private readonly ILauncher _launcher;
        private readonly CancellationTokenSource _cts = new();
        private bool _disposed;

        [ObservableProperty] private string titleLabel = string.Empty;
        [ObservableProperty] private string subtitleLabel = string.Empty;
        [ObservableProperty] private string privacyNoteLabel = string.Empty;
        [ObservableProperty] private string level1Label = string.Empty;
        [ObservableProperty] private string level2Label = string.Empty;
        [ObservableProperty] private string level3Label = string.Empty;
        [ObservableProperty] private string level4Label = string.Empty;
        [ObservableProperty] private string level5Label = string.Empty;
        [ObservableProperty] private string commentLabel = string.Empty;
        [ObservableProperty] private string commentTooltipLabel = string.Empty;
        [ObservableProperty] private string dontAskLabel = string.Empty;
        [ObservableProperty] private string supportKofiLabel = string.Empty;
        [ObservableProperty] private string submitBtnLabel = string.Empty;
        [ObservableProperty] private string charCountText = "0 / 280";

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
        private int selectedRating;

        [ObservableProperty] private bool dontShowAgainChecked;
        [ObservableProperty] private string commentText = string.Empty;
        [ObservableProperty] private string statusMessage = string.Empty;
        [ObservableProperty] private bool isStatusError;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SubmitCommand))]
        private bool isSubmitting;

        public event Action? CloseRequested;

        public FeedbackViewModel(
            IFeedbackService feedbackService,
            ISettingsService settingsService,
            ILocalizationService localizationService,
            ILauncher launcher)
        {
            _feedbackService = feedbackService;
            _settingsService = settingsService;
            _localizationService = localizationService;
            _launcher = launcher;

            _localizationService.LanguageChanged += UpdateLocalizedTexts;
            _settingsService.SettingsChanged += OnSettingsChanged;
            UpdateLocalizedTexts();
        }

        private void OnSettingsChanged(AppSettings _) => UpdateSupportActionLabel();

        private void UpdateLocalizedTexts()
        {
            TitleLabel = _localizationService.Get("feedbackTitle");
            SubtitleLabel = _localizationService.Get("feedbackSubtitle");
            PrivacyNoteLabel = _localizationService.Get("feedbackPrivacyNote");
            Level1Label = _localizationService.Get("feedbackLevel1");
            Level2Label = _localizationService.Get("feedbackLevel2");
            Level3Label = _localizationService.Get("feedbackLevel3");
            Level4Label = _localizationService.Get("feedbackLevel4");
            Level5Label = _localizationService.Get("feedbackLevel5");
            CommentLabel = _localizationService.Get("feedbackCommentLabel");
            CommentTooltipLabel = _localizationService.Get("feedbackCommentTooltip");
            DontAskLabel = _localizationService.Get("feedbackDontAsk");
            UpdateSupportActionLabel();
            UpdateSubmitButtonLabel();
            UpdateCharCount(CommentText);
        }

        private void UpdateSupportActionLabel()
        {
            string? savedName = AppLinks.GetSupportPlatformDisplayName(_settingsService.Current.PreferredSupportPlatform);
            if (!string.IsNullOrEmpty(savedName))
            {
                SupportKofiLabel = _localizationService.Format("supportActionSavedFormat", savedName);
                return;
            }

            bool isPt = string.Equals(_localizationService.CurrentLanguage, "pt", StringComparison.OrdinalIgnoreCase);
            SupportKofiLabel = _localizationService.Format("supportActionSavedFormat", isPt ? "LivePix" : "Ko-fi");
        }

        partial void OnIsSubmittingChanged(bool value) => UpdateSubmitButtonLabel();

        partial void OnDontShowAgainCheckedChanged(bool value)
        {
            _settingsService.Update(s => s.FeedbackOptedOut = value);
        }

        partial void OnCommentTextChanged(string value)
        {
            UpdateCharCount(value);
            if (IsStatusError)
            {
                StatusMessage = string.Empty;
                IsStatusError = false;
            }
        }

        private void UpdateCharCount(string? text)
        {
            int len = text?.Length ?? 0;
            CharCountText = _localizationService.Format("feedbackCharCountFormat", len);
        }

        private void UpdateSubmitButtonLabel()
        {
            SubmitBtnLabel = _localizationService.Get(IsSubmitting ? "feedbackSending" : "feedbackSubmit");
        }

        [RelayCommand]
        private void SelectRating(string ratingText)
        {
            if (int.TryParse(ratingText, out int rating) && rating is >= 1 and <= 5)
            {
                SelectedRating = rating;
                if (IsStatusError)
                {
                    StatusMessage = string.Empty;
                    IsStatusError = false;
                }
            }
        }

        private bool CanSubmit() => !IsSubmitting && SelectedRating is >= 1 and <= 5;

        [RelayCommand(CanExecute = nameof(CanSubmit))]
        private async Task SubmitAsync()
        {
            if (IsSubmitting) return;

            if (!FeedbackPromptPolicy.CanSubmitFeedback(_settingsService.Current, DateTime.UtcNow))
            {
                IsStatusError = true;
                StatusMessage = _localizationService.Get("feedbackLimitReached");
                return;
            }

            if (SelectedRating is < 1 or > 5)
            {
                IsStatusError = true;
                StatusMessage = _localizationService.Get("feedbackSelectRating");
                return;
            }

            FeedbackSanitizationResult check = FeedbackSanitizer.SanitizeAndValidate(CommentText);
            if (!check.IsValid)
            {
                IsStatusError = true;
                StatusMessage = _localizationService.Get(check.ErrorKey ?? "feedbackCommentInvalidChars");
                return;
            }

            IsSubmitting = true;
            IsStatusError = false;
            StatusMessage = string.Empty;

            try
            {
                var submission = new FeedbackSubmission(
                    SelectedRating,
                    check.SanitizedComment,
                    AppVersionProvider.Version,
                    _localizationService.CurrentLanguage);

                FeedbackSubmitResult result = await _feedbackService.SubmitFeedbackAsync(submission, _cts.Token);
                if (result.Success)
                {
                    FeedbackPromptPolicy.RecordSubmission(_settingsService, DateTime.UtcNow);
                    IsStatusError = false;
                    StatusMessage = _localizationService.Get("feedbackSuccess");
                    await Task.Delay(900, _cts.Token);
                    CloseRequested?.Invoke();
                }
                else
                {
                    IsStatusError = true;
                    StatusMessage = result.ErrorMessage ?? _localizationService.Get("feedbackNotConfigured");
                }
            }
            catch (OperationCanceledException)
            {
                // Window closed before completion
            }
            finally
            {
                IsSubmitting = false;
            }
        }

        [RelayCommand]
        private void OpenKofi()
        {
            try
            {
                string? preferredUrl = AppLinks.GetSupportPlatformUrl(_settingsService.Current.PreferredSupportPlatform);
                if (!string.IsNullOrWhiteSpace(preferredUrl))
                {
                    _launcher.OpenUrl(preferredUrl);
                    return;
                }

                bool isPt = string.Equals(_localizationService.CurrentLanguage, "pt", StringComparison.OrdinalIgnoreCase);
                _launcher.OpenUrl(isPt ? AppLinks.LivePixUrl : AppLinks.KofiUrl);
            }
            catch
            {
                // Keep feedback dialog open if browser launch fails
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _localizationService.LanguageChanged -= UpdateLocalizedTexts;
            _settingsService.SettingsChanged -= OnSettingsChanged;
            _cts.Cancel();
            _cts.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
