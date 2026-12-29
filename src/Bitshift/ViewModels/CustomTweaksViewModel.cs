using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.ViewModels
{
    public partial class CustomTweaksViewModel : ObservableObject, IDisposable
    {
        private const string RestorePointTweakId = "sys_restore_point";

        private readonly ITweakService _tweakService;
        private readonly IBatchExecutionService _batchService;
        private readonly ILocalizationService _localizationService;
        private readonly IDialogService _dialogService;
        private readonly ILauncher _launcher;
        private readonly ISystemOperationCoordinator _operationCoordinator;
        private readonly IFeedbackCoordinator? _feedbackCoordinator;
        private CancellationTokenSource? _executionCts;
        private bool _disposed;

        private readonly ObservableCollection<TweakItem> _allTweaks = new();
        public ObservableCollection<TweakItem> FilteredTweaks { get; } = new();
        public ObservableCollection<ConsoleLogEntry> ConsoleLogs { get; } = new();

        [ObservableProperty]
        private string activeCategory = "all";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotExecuting))]
        [NotifyCanExecuteChangedFor(nameof(ApplySelectedCommand))]
        [NotifyCanExecuteChangedFor(nameof(SelectAllCommand))]
        [NotifyCanExecuteChangedFor(nameof(ClearAllCommand))]
        [NotifyCanExecuteChangedFor(nameof(UndoAllCommand))]
        [NotifyCanExecuteChangedFor(nameof(CancelExecutionCommand))]
        private bool isExecuting;

        public bool IsNotExecuting => !IsExecuting;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ApplySelectedCommand))]
        [NotifyCanExecuteChangedFor(nameof(ClearAllCommand))]
        private bool hasSelectedTweaks;

        [ObservableProperty]
        private string executionStatus = string.Empty;

        [ObservableProperty]
        private string selectedCountText = string.Empty;

        [ObservableProperty]
        private bool isConsoleExpanded;

        [ObservableProperty]
        private string consoleToggleLabel = string.Empty;

        // Localized labels
        [ObservableProperty] private string pageTitle = string.Empty;
        [ObservableProperty] private string pageDesc = string.Empty;
        [ObservableProperty] private string applySelectedLabel = string.Empty;
        [ObservableProperty] private string selectAllLabel = string.Empty;
        [ObservableProperty] private string clearAllLabel = string.Empty;
        [ObservableProperty] private string undoAllLabel = string.Empty;
        [ObservableProperty] private string cancelLabel = string.Empty;
        [ObservableProperty] private string catAllLabel = string.Empty;
        [ObservableProperty] private string catPerfLabel = string.Empty;
        [ObservableProperty] private string catPrivLabel = string.Empty;
        [ObservableProperty] private string catNetLabel = string.Empty;
        [ObservableProperty] private string catSysLabel = string.Empty;
        [ObservableProperty] private string catUiLabel = string.Empty;
        [ObservableProperty] private string catRepairLabel = string.Empty;
        [ObservableProperty] private string appliedBadgeLabel = string.Empty;
        [ObservableProperty] private string executingBadgeLabel = string.Empty;
        [ObservableProperty] private string consoleTitleLabel = string.Empty;
        [ObservableProperty] private string clearLogsLabel = string.Empty;

        public CustomTweaksViewModel(
            ITweakService tweakService,
            IBatchExecutionService batchService,
            ILocalizationService localizationService,
            IDialogService dialogService,
            ILauncher launcher,
            ISystemOperationCoordinator operationCoordinator,
            IFeedbackCoordinator? feedbackCoordinator = null)
        {
            _tweakService = tweakService;
            _batchService = batchService;
            _localizationService = localizationService;
            _dialogService = dialogService;
            _launcher = launcher;
            _operationCoordinator = operationCoordinator;
            _feedbackCoordinator = feedbackCoordinator;

            _batchService.OutputReceived += OnBatchOutputReceived;
            _localizationService.LanguageChanged += UpdateLocalizedTexts;

            foreach (var summary in _tweakService.GetAllTweaks())
            {
                var definition = summary.Definition;
                var tweak = new TweakItem
                {
                    Id = definition.Id,
                    ScriptFile = definition.ScriptFile,
                    NameKey = definition.NameKey,
                    DescKey = definition.DescKey,
                    DefaultName = definition.DefaultName,
                    DefaultDesc = definition.DefaultDesc,
                    Category = definition.Category,
                    IsApplied = summary.IsApplied
                };
                _allTweaks.Add(tweak);
                tweak.PropertyChanged += OnTweakPropertyChanged;
            }

            UpdateLocalizedTexts();
            RefreshFilteredList();
        }

        private void OnTweakPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(TweakItem.IsSelected))
            {
                UpdateSelectedCount();
            }
        }

        private void OnBatchOutputReceived(string line)
        {
            if (_disposed || !IsExecuting) return;
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null || dispatcher.HasShutdownStarted) return;

            _ = dispatcher.BeginInvoke(() =>
            {
                if (_disposed) return;
                ConsoleLogs.Insert(0, ConsoleLogEntry.FromRawLine(line));
                if (ConsoleLogs.Count > 150)
                {
                    ConsoleLogs.RemoveAt(ConsoleLogs.Count - 1);
                }
            });
        }

        private void UpdateLocalizedTexts()
        {
            PageTitle = _localizationService.Get("customTitle");
            PageDesc = _localizationService.Get("customDesc");
            ApplySelectedLabel = _localizationService.Get("applySelected");
            SelectAllLabel = _localizationService.Get("selectAll");
            ClearAllLabel = _localizationService.Get("clearAll");
            UndoAllLabel = _localizationService.Get("undoAll");
            CancelLabel = _localizationService.Get("cancel");
            CatAllLabel = _localizationService.Get("catAll");
            CatPerfLabel = _localizationService.Get("catPerf");
            CatPrivLabel = _localizationService.Get("catPriv");
            CatNetLabel = _localizationService.Get("catNet");
            CatSysLabel = _localizationService.Get("catSys");
            CatUiLabel = _localizationService.Get("catUi");
            CatRepairLabel = _localizationService.Get("catRepair");
            AppliedBadgeLabel = _localizationService.Get("tweakAppliedBadge");
            ExecutingBadgeLabel = _localizationService.Get("tweakExecutingBadge");
            ConsoleTitleLabel = _localizationService.Get("consoleTitle");
            ClearLogsLabel = _localizationService.Get("clearLogs");
            UpdateConsoleToggleLabel();

            if (!IsExecuting)
            {
                ExecutionStatus = _localizationService.Get("statusReady");
            }

            foreach (var tweak in _allTweaks)
            {
                string localizedName = _localizationService.Get(tweak.NameKey);
                string localizedDesc = _localizationService.Get(tweak.DescKey);
                tweak.LocalizedName = localizedName == tweak.NameKey ? tweak.DefaultName : localizedName;
                tweak.LocalizedDesc = localizedDesc == tweak.DescKey ? tweak.DefaultDesc : localizedDesc;
            }

            UpdateSelectedCount();
        }

        [RelayCommand]
        private void SetCategory(string category)
        {
            ActiveCategory = category;
            RefreshFilteredList();
        }

        private void RefreshFilteredList()
        {
            FilteredTweaks.Clear();
            var filtered = ActiveCategory switch
            {
                "performance" => _allTweaks.Where(t => t.Category == "performance"),
                "privacy" => _allTweaks.Where(t => t.Category == "privacy"),
                "network" => _allTweaks.Where(t => t.Category == "network"),
                "system" => _allTweaks.Where(t => t.Category == "system"),
                "interface" => _allTweaks.Where(t => t.Category == "interface"),
                "repair" => _allTweaks.Where(t => t.Category == "repair"),
                _ => _allTweaks
            };

            foreach (var tweak in filtered)
            {
                FilteredTweaks.Add(tweak);
            }

            UpdateSelectedCount();
        }

        private bool CanSelectAll() => !IsExecuting;

        [RelayCommand(CanExecute = nameof(CanSelectAll))]
        private void SelectAll()
        {
            foreach (var tweak in FilteredTweaks)
            {
                tweak.IsSelected = true;
            }
            UpdateSelectedCount();
        }

        private bool CanClearAll() => HasSelectedTweaks && !IsExecuting;

        [RelayCommand(CanExecute = nameof(CanClearAll))]
        private void ClearAll()
        {
            if (!_dialogService.Confirm(
                    _localizationService.Get("clearAllTitle"),
                    _localizationService.Get("clearAllConfirmMsg")))
            {
                return;
            }

            foreach (var tweak in _allTweaks)
            {
                tweak.IsSelected = false;
            }
            UpdateSelectedCount();
        }

        private void UpdateSelectedCount()
        {
            int count = _allTweaks.Count(t => t.IsSelected);
            SelectedCountText = _localizationService.Format("selectedCountFormat", count);
            HasSelectedTweaks = count > 0;
        }

        private bool CanApplySelected() => HasSelectedTweaks && !IsExecuting;

        partial void OnIsConsoleExpandedChanged(bool value)
        {
            UpdateConsoleToggleLabel();
        }

        private void UpdateConsoleToggleLabel()
        {
            ConsoleToggleLabel = _localizationService.Get(IsConsoleExpanded ? "consoleHide" : "consoleShow");
        }

        [RelayCommand]
        private void ToggleConsole()
        {
            IsConsoleExpanded = !IsConsoleExpanded;
        }

        private bool CanCancelExecution() => IsExecuting;

        [RelayCommand(CanExecute = nameof(CanCancelExecution))]
        private void CancelExecution()
        {
            _executionCts?.Cancel();
        }

        private bool EnsureAdministratorOrPromptRelaunch()
        {
            if (_batchService.IsAdministrator())
            {
                return true;
            }

            bool wantsElevate = _dialogService.Confirm(
                _localizationService.Get("uacPromptElevateTitle"),
                _localizationService.Get("uacPromptElevateTweaksMsg"),
                DialogMessageType.Warning);

            if (!wantsElevate)
            {
                return false;
            }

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
            }
            catch (Exception ex)
            {
                _dialogService.Show(_localizationService.Get("uacDialogTitle"), ex.Message, DialogMessageType.Error);
            }

            return false;
        }

        [RelayCommand(CanExecute = nameof(CanApplySelected))]
        private async Task ApplySelectedAsync()
        {
            var selected = _allTweaks
                .Where(t => t.IsSelected)
                .OrderByDescending(t => string.Equals(t.Id, RestorePointTweakId, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (selected.Count == 0 || IsExecuting) return;

            if (!EnsureAdministratorOrPromptRelaunch()) return;

            bool hasRestorePoint = selected.Any(t => string.Equals(t.Id, RestorePointTweakId, StringComparison.OrdinalIgnoreCase));
            string confirmMsg = hasRestorePoint
                ? _localizationService.Format("confirmApplyMsgFormat", selected.Count)
                : _localizationService.Format("confirmApplyNoRestoreMsgFormat", selected.Count);

            if (!_dialogService.Confirm(
                    _localizationService.Get("confirmApplyTitle"),
                    confirmMsg,
                    hasRestorePoint ? DialogMessageType.Question : DialogMessageType.Warning))
            {
                return;
            }

            using IDisposable? operationLease = await _operationCoordinator.TryAcquireAsync("SystemTweaks");
            if (operationLease == null)
            {
                _dialogService.Show("BitShift", _localizationService.Get("operationBusyMsg"), DialogMessageType.Warning);
                return;
            }

            IsConsoleExpanded = true;
            _executionCts?.Dispose();
            _executionCts = new CancellationTokenSource();
            CancellationToken token = _executionCts.Token;

            IsExecuting = true;
            bool hadFailures = false;
            try
            {
                ExecutionStatus = _localizationService.Get("execStarting");
                for (int i = 0; i < selected.Count; i++)
                {
                    TweakItem tweak = selected[i];
                    token.ThrowIfCancellationRequested();

                    ExecutionStatus = _localizationService.Format("execItemFormat", tweak.LocalizedName);
                    tweak.IsExecuting = true;
                    ScriptExecutionResult result;
                    try
                    {
                        result = await _tweakService.ExecuteTweakAsync(tweak.Id, token);
                    }
                    finally
                    {
                        tweak.IsExecuting = false;
                    }

                    tweak.IsApplied = result.Success;
                    if (!result.Success)
                    {
                        hadFailures = true;
                        ExecutionStatus = string.IsNullOrWhiteSpace(result.Error)
                            ? _localizationService.Format("execItemFailedFormat", tweak.LocalizedName)
                            : _localizationService.Format("execItemFailedWithErrorFormat", tweak.LocalizedName, result.Error);

                        // If System Restore Point creation failed and more tweaks follow, ask before proceeding unprotected
                        if (string.Equals(tweak.Id, RestorePointTweakId, StringComparison.OrdinalIgnoreCase) &&
                            i < selected.Count - 1)
                        {
                            bool continueWithoutRp = _dialogService.Confirm(
                                _localizationService.Get("restorePointFailedContinueTitle"),
                                _localizationService.Get("restorePointFailedContinueMsg"),
                                DialogMessageType.Warning);
                            if (!continueWithoutRp)
                            {
                                break;
                            }
                        }
                    }
                }

                ExecutionStatus = hadFailures
                    ? _localizationService.Get("execCompletedWithFailures")
                    : _localizationService.Get("execAllSuccess");

                if (selected.Any(t => t.IsApplied))
                {
                    _feedbackCoordinator?.NotifyOptimizationApplied(allowDonationNudge: true);
                }
            }
            catch (OperationCanceledException)
            {
                hadFailures = true;
                ExecutionStatus = _localizationService.Get("batchCancelledErr");
            }
            catch (Exception ex)
            {
                hadFailures = true;
                ExecutionStatus = _localizationService.Format("execErrorFormat", ex.Message);
            }
            finally
            {
                foreach (var tweak in selected)
                {
                    tweak.IsExecuting = false;
                }
                IsExecuting = false;
            }

            if (!hadFailures)
            {
                try
                {
                    await Task.Delay(3000, token);
                    if (!_disposed && !IsExecuting)
                    {
                        ExecutionStatus = _localizationService.Get("statusReady");
                    }
                }
                catch (OperationCanceledException)
                {
                    // Ignore delay cancellation on dispose or new run
                }
            }
        }

        private bool CanUndoAll() => !IsExecuting;

        [RelayCommand(CanExecute = nameof(CanUndoAll))]
        private async Task UndoAllAsync()
        {
            if (IsExecuting) return;

            if (!EnsureAdministratorOrPromptRelaunch()) return;

            if (!_dialogService.Confirm(
                    _localizationService.Get("undoTitle"),
                    _localizationService.Get("undoConfirmMsg"),
                    DialogMessageType.Warning))
            {
                return;
            }

            using IDisposable? operationLease = await _operationCoordinator.TryAcquireAsync("UndoAll");
            if (operationLease == null)
            {
                _dialogService.Show("BitShift", _localizationService.Get("operationBusyMsg"), DialogMessageType.Warning);
                return;
            }

            IsConsoleExpanded = true;
            _executionCts?.Dispose();
            _executionCts = new CancellationTokenSource();
            CancellationToken token = _executionCts.Token;

            IsExecuting = true;
            try
            {
                ExecutionStatus = _localizationService.Get("undoRunning");
                var res = await _tweakService.UndoAllAsync(token);
                if (res.Success)
                {
                    foreach (var tweak in _allTweaks)
                    {
                        tweak.IsApplied = false;
                    }
                    ExecutionStatus = _localizationService.Get("undoSuccess");
                }
                else
                {
                    ExecutionStatus = string.IsNullOrWhiteSpace(res.Error)
                        ? _localizationService.Get("undoWarnings")
                        : _localizationService.Format("undoFailedFormat", res.Error);
                }
            }
            catch (OperationCanceledException)
            {
                ExecutionStatus = _localizationService.Get("batchCancelledErr");
            }
            catch (Exception ex)
            {
                ExecutionStatus = _localizationService.Format("undoErrorFormat", ex.Message);
            }
            finally
            {
                IsExecuting = false;
            }
        }

        [RelayCommand]
        private void ClearLogs()
        {
            ConsoleLogs.Clear();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _executionCts?.Cancel();
            _executionCts?.Dispose();
            _executionCts = null;
            foreach (var tweak in _allTweaks)
            {
                tweak.PropertyChanged -= OnTweakPropertyChanged;
            }
            _batchService.OutputReceived -= OnBatchOutputReceived;
            _localizationService.LanguageChanged -= UpdateLocalizedTexts;
            GC.SuppressFinalize(this);
        }
    }
}
