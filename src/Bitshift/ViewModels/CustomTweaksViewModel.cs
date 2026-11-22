using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Bitshift.Models;
using Bitshift.Services;

namespace Bitshift.ViewModels
{
    public partial class CustomTweaksViewModel : ObservableObject, IDisposable
    {
        private readonly ITweakService _tweakService;
        private readonly IBatchExecutionService _batchService;
        private readonly ILocalizationService _localizationService;
        private bool _disposed;

        public ObservableCollection<TweakItem> FilteredTweaks { get; } = new();
        public ObservableCollection<ConsoleLogEntry> ConsoleLogs { get; } = new();

        [ObservableProperty]
        private string activeCategory = "all";

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ApplySelectedCommand))]
        [NotifyCanExecuteChangedFor(nameof(ClearAllCommand))]
        [NotifyCanExecuteChangedFor(nameof(UndoAllCommand))]
        private bool isExecuting;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ApplySelectedCommand))]
        [NotifyCanExecuteChangedFor(nameof(ClearAllCommand))]
        private bool hasSelectedTweaks;

        [ObservableProperty]
        private string executionStatus = "Pronto para aplicar";

        [ObservableProperty]
        private string selectedCountText = "0 selecionados";

        // Localized labels
        [ObservableProperty] private string pageTitle = "Scripts Customizados";
        [ObservableProperty] private string pageDesc = "Selecione opções individuais para montar sua otimização ideal.";
        [ObservableProperty] private string applySelectedLabel = "Aplicar Selecionados";
        [ObservableProperty] private string selectAllLabel = "Marcar Todos";
        [ObservableProperty] private string clearAllLabel = "Desmarcar Todos";

        public CustomTweaksViewModel(ITweakService tweakService, IBatchExecutionService batchService, ILocalizationService localizationService)
        {
            _tweakService = tweakService;
            _batchService = batchService;
            _localizationService = localizationService;

            _batchService.OutputReceived += OnBatchOutputReceived;
            _localizationService.LanguageChanged += UpdateLocalizedTexts;

            foreach (var tweak in _tweakService.GetAllTweaks())
            {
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
            if (_disposed) return;
            Application.Current?.Dispatcher.BeginInvoke(() =>
            {
                if (_disposed) return;
                ConsoleLogs.Insert(0, ConsoleLogEntry.FromRawLine(line));
                if (ConsoleLogs.Count > 100)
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
            var all = _tweakService.GetAllTweaks();

            var filtered = ActiveCategory switch
            {
                "performance" => all.Where(t => t.Category == "performance"),
                "privacy" => all.Where(t => t.Category == "privacy"),
                "network" => all.Where(t => t.Category == "network"),
                "system" => all.Where(t => t.Category == "system"),
                "interface" => all.Where(t => t.Category == "interface"),
                _ => all
            };

            foreach (var tweak in filtered)
            {
                FilteredTweaks.Add(tweak);
            }

            UpdateSelectedCount();
        }

        [RelayCommand]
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
            var confirm = MessageBox.Show(
                "Deseja desmarcar todos os ajustes selecionados em todas as categorias?",
                "Desmarcar Todos os Ajustes",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            foreach (var tweak in _tweakService.GetAllTweaks())
            {
                tweak.IsSelected = false;
            }
            UpdateSelectedCount();
        }

        private void UpdateSelectedCount()
        {
            int count = _tweakService.GetAllTweaks().Count(t => t.IsSelected);
            SelectedCountText = $"{count} selecionado(s)";
            HasSelectedTweaks = count > 0;
        }

        private bool CanApplySelected() => HasSelectedTweaks && !IsExecuting;

        [RelayCommand(CanExecute = nameof(CanApplySelected))]
        private async Task ApplySelectedAsync()
        {
            var selected = _tweakService.GetAllTweaks().Where(t => t.IsSelected).ToList();
            if (selected.Count == 0 || IsExecuting) return;

            var confirm = MessageBox.Show(
                $"Deseja realmente aplicar os {selected.Count} scripts de otimização selecionados no Windows?",
                "Confirmar Otimizações",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            IsExecuting = true;
            try
            {
                ExecutionStatus = "Executando otimizações selecionadas...";

                foreach (var tweak in selected)
                {
                    ExecutionStatus = $"Executando: {tweak.LocalizedName}...";
                    await _tweakService.ExecuteTweakAsync(tweak);
                }

                ExecutionStatus = "Otimizações aplicadas com sucesso!";
            }
            catch (Exception ex)
            {
                ExecutionStatus = $"Erro ao aplicar otimizações: {ex.Message}";
            }
            finally
            {
                IsExecuting = false;
            }

            await Task.Delay(3000);
            if (!_disposed && !IsExecuting)
            {
                ExecutionStatus = "Pronto para aplicar";
            }
        }

        private bool CanUndoAll() => !IsExecuting;

        [RelayCommand(CanExecute = nameof(CanUndoAll))]
        private async Task UndoAllAsync()
        {
            if (IsExecuting) return;

            var confirm = MessageBox.Show(
                "Deseja reverter as otimizações para os padrões do Windows?",
                "Confirmar Reversão (Undo)",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            IsExecuting = true;
            try
            {
                ExecutionStatus = "Revertendo alterações para padrões do Windows...";
                var res = await _tweakService.UndoAllAsync();
                ExecutionStatus = res.Success ? "Configurações restauradas com sucesso!" : "Reversão finalizada com avisos.";
            }
            catch (Exception ex)
            {
                ExecutionStatus = $"Erro ao reverter: {ex.Message}";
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
            foreach (var tweak in _tweakService.GetAllTweaks())
            {
                tweak.PropertyChanged -= OnTweakPropertyChanged;
            }
            _batchService.OutputReceived -= OnBatchOutputReceived;
            _localizationService.LanguageChanged -= UpdateLocalizedTexts;
            GC.SuppressFinalize(this);
        }
    }
}
