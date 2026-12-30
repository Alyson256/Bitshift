using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Bitshift.Services.Abstractions;
using Bitshift.ViewModels;
using Bitshift.Views;

namespace Bitshift.Services
{
    /// <summary>
    /// Coordinates automatic (frequency-capped) feedback prompts, manual feedback dialogs,
    /// and the 6-day sidebar Ko-fi support callout without coupling ViewModels to WPF windows.
    /// </summary>
    public sealed class FeedbackCoordinator : IFeedbackCoordinator
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ISettingsService _settingsService;
        private bool _isDialogOpen;

        public event Action? KofiNudgeRequested;

        public FeedbackCoordinator(IServiceProvider serviceProvider, ISettingsService settingsService)
        {
            _serviceProvider = serviceProvider;
            _settingsService = settingsService;
        }

        public void NotifyOptimizationApplied(bool allowDonationNudge = false)
        {
            DateTime utcNow = DateTime.UtcNow;
            bool shouldShowKofiNudge = allowDonationNudge &&
                                       FeedbackPromptPolicy.ShouldShowKofiNudge(_settingsService.Current, utcNow);
            bool shouldPromptFeedback = !shouldShowKofiNudge &&
                                        FeedbackPromptPolicy.ShouldAutoPrompt(_settingsService.Current, utcNow);

            if (!shouldShowKofiNudge && !shouldPromptFeedback)
            {
                return;
            }

            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null || dispatcher.HasShutdownStarted) return;

            _ = dispatcher.BeginInvoke(() =>
            {
                Window? owner = Application.Current?.MainWindow;
                if (owner == null || !owner.IsVisible || owner.WindowState == WindowState.Minimized || _isDialogOpen)
                {
                    return;
                }

                DateTime now = DateTime.UtcNow;
                if (allowDonationNudge &&
                    FeedbackPromptPolicy.ShouldShowKofiNudge(_settingsService.Current, now))
                {
                    FeedbackPromptPolicy.RecordKofiNudgeShown(_settingsService, now);
                    KofiNudgeRequested?.Invoke();
                    return;
                }

                if (FeedbackPromptPolicy.ShouldAutoPrompt(_settingsService.Current, now))
                {
                    FeedbackPromptPolicy.RecordPromptShown(_settingsService, now);
                    ShowFeedbackWindow(owner);
                }
            });
        }

        public void OpenFeedbackDialog()
        {
            if (!FeedbackPromptPolicy.CanSubmitFeedback(_settingsService.Current, DateTime.UtcNow)) return;

            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null || dispatcher.HasShutdownStarted) return;

            _ = dispatcher.BeginInvoke(() =>
            {
                if (_isDialogOpen || !FeedbackPromptPolicy.CanSubmitFeedback(_settingsService.Current, DateTime.UtcNow)) return;
                ShowFeedbackWindow(Application.Current?.MainWindow);
            });
        }

        private void ShowFeedbackWindow(Window? owner)
        {
            _isDialogOpen = true;
            IServiceScope? scope = null;
            try
            {
                scope = _serviceProvider.CreateScope();
                var vm = scope.ServiceProvider.GetRequiredService<FeedbackViewModel>();
                var window = new FeedbackWindow(vm);
                if (owner != null && owner.IsLoaded && owner.IsVisible)
                {
                    window.Owner = owner;
                }
                else
                {
                    window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                }

                IServiceScope capturedScope = scope;
                scope = null;
                window.Closed += (_, _) =>
                {
                    _isDialogOpen = false;
                    capturedScope.Dispose();
                };
                window.Show();
            }
            catch
            {
                scope?.Dispose();
                _isDialogOpen = false;
            }
        }
    }
}
