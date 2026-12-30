using System;
using System.Windows;
using Bitshift.Services.Abstractions;

namespace Bitshift.ViewModels.Shared
{
    /// <summary>
    /// Centralizes UAC Administrator relaunch prompts and error reporting across
    /// MainViewModel, CustomTweaksViewModel, and PcBoostViewModel.
    /// </summary>
    internal sealed class ElevationPrompter
    {
        private readonly IBatchExecutionService _batchService;
        private readonly ILauncher _launcher;
        private readonly IDialogService _dialogService;
        private readonly ILocalizationService _localizationService;

        public ElevationPrompter(
            IBatchExecutionService batchService,
            ILauncher launcher,
            IDialogService dialogService,
            ILocalizationService localizationService)
        {
            _batchService = batchService;
            _launcher = launcher;
            _dialogService = dialogService;
            _localizationService = localizationService;
        }

        public bool IsAdministrator => _batchService.IsAdministrator();

        /// <summary>
        /// Attempts to relaunch BitShift elevated via UAC, reporting denial/cancellation or error dialogs.
        /// Returns true if the elevated instance was launched and the current app is shutting down.
        /// </summary>
        public bool TryRelaunchElevated()
        {
            try
            {
                bool launched = Application.Current is App app
                    ? app.TryRelaunchAsAdministrator(_launcher)
                    : _launcher.RelaunchAsAdministrator();

                if (!launched)
                {
                    _dialogService.Show(
                        _localizationService.Get("uacDialogTitle"),
                        _localizationService.Get("uacDeniedOrCancelled"),
                        DialogMessageType.Warning);
                }

                return launched;
            }
            catch (Exception ex)
            {
                _dialogService.Show(
                    _localizationService.Get("uacDialogTitle"),
                    ex.Message,
                    DialogMessageType.Error);
                return false;
            }
        }

        /// <summary>
        /// Prompts the user to restart elevated if not already running as Administrator.
        /// Returns true if already running as Administrator; returns false otherwise (after prompting/relaunching).
        /// </summary>
        public bool EnsureAdministratorOrPrompt(string promptMessageKey)
        {
            if (IsAdministrator) return true;

            bool wantsElevate = _dialogService.Confirm(
                _localizationService.Get("uacPromptElevateTitle"),
                _localizationService.Get(promptMessageKey),
                DialogMessageType.Warning);

            if (!wantsElevate) return false;

            _ = TryRelaunchElevated();
            return false;
        }

        /// <summary>
        /// Optional elevation prompt (e.g., PC Boost cleaner with Windows Update selected):
        /// returns true ONLY if the user chose to elevate and the elevated instance started (caller should abort local run).
        /// Returns false if the user declined elevation so the caller can proceed with non-admin categories.
        /// </summary>
        public bool TryPromptOptionalElevation(string promptMessageKey, out bool userAttemptedAndFailed)
        {
            userAttemptedAndFailed = false;
            if (IsAdministrator) return false;

            bool wantsElevate = _dialogService.Confirm(
                _localizationService.Get("uacPromptElevateTitle"),
                _localizationService.Get(promptMessageKey),
                DialogMessageType.Warning);

            if (!wantsElevate) return false;

            bool launched = TryRelaunchElevated();
            userAttemptedAndFailed = !launched;
            return launched;
        }
    }
}
