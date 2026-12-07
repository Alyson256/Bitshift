using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Bitshift.Models;
using Bitshift.Services.Abstractions;

namespace Bitshift.ViewModels
{
    public partial class SystemSpecsViewModel : ObservableObject, IDisposable
    {
        private readonly ISystemSpecService _specService;
        private readonly ILocalizationService _localizationService;
        private bool _disposed;

        [ObservableProperty] private string titleLabel = string.Empty;
        [ObservableProperty] private string descriptionLabel = string.Empty;
        [ObservableProperty] private string wmiTooltipTitle = string.Empty;
        [ObservableProperty] private string wmiTooltipDesc = string.Empty;
        [ObservableProperty] private string loadingLabel = string.Empty;
        [ObservableProperty] private bool isLoading = true;
        [ObservableProperty] private ObservableCollection<SpecCategoryDisplay> categories = new();

        public SystemSpecsViewModel(ISystemSpecService specService, ILocalizationService localizationService)
        {
            _specService = specService;
            _localizationService = localizationService;

            _localizationService.LanguageChanged += OnLanguageChanged;
            UpdateLocalizedTexts();

            _ = LoadSpecsAsync();
        }

        private void OnLanguageChanged()
        {
            UpdateLocalizedTexts();
            foreach (var cat in Categories)
            {
                cat.Name = _localizationService.Get(cat.NameKey);
                foreach (var item in cat.Items)
                {
                    item.Label = ResolveToken(item.LabelKey);
                    item.Value = ResolveToken(item.RawValue);
                }
            }
        }

        private void UpdateLocalizedTexts()
        {
            TitleLabel = _localizationService.Get("systemSpecs");
            DescriptionLabel = _localizationService.Get("systemSpecsDesc");
            WmiTooltipTitle = _localizationService.Get("specsWmiTooltipTitle");
            WmiTooltipDesc = _localizationService.Get("specsWmiTooltipDesc");
            LoadingLabel = _localizationService.Get("specsLoading");
        }

        private async Task LoadSpecsAsync()
        {
            IsLoading = true;
            try
            {
                var specs = await _specService.GetSpecsAsync();
                if (_disposed) return;

                var displayCats = new ObservableCollection<SpecCategoryDisplay>();
                foreach (var cat in specs.Categories)
                {
                    var display = new SpecCategoryDisplay
                    {
                        NameKey = cat.Name,
                        Name = _localizationService.Get(cat.Name),
                        ColorKey = cat.ColorKey
                    };

                    foreach (var item in cat.Items)
                    {
                        display.Items.Add(new SpecItemDisplay
                        {
                            LabelKey = item.Label,
                            Label = ResolveToken(item.Label),
                            RawValue = item.Value,
                            Value = ResolveToken(item.Value)
                        });
                    }

                    displayCats.Add(display);
                }

                Categories = displayCats;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SystemSpecsViewModel] Failed to load specs: {ex.Message}");
            }
            finally
            {
                if (!_disposed)
                {
                    IsLoading = false;
                }
            }
        }

        private string ResolveToken(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return string.Empty;

            int sep = raw.IndexOf('|');
            if (sep > 0)
            {
                string key = raw[..sep];
                string arg = raw[(sep + 1)..];
                string formatted = _localizationService.Format(key, arg);
                return formatted == key ? raw : formatted;
            }

            string localized = _localizationService.Get(raw);
            return localized == raw ? raw : localized;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _localizationService.LanguageChanged -= OnLanguageChanged;
            GC.SuppressFinalize(this);
        }
    }

    public partial class SpecCategoryDisplay : ObservableObject
    {
        [ObservableProperty] private string nameKey = string.Empty;
        [ObservableProperty] private string name = string.Empty;
        [ObservableProperty] private string colorKey = "Blue500Brush";

        public ObservableCollection<SpecItemDisplay> Items { get; set; } = new();
    }

    public partial class SpecItemDisplay : ObservableObject
    {
        public string RawValue { get; set; } = string.Empty;

        [ObservableProperty] private string labelKey = string.Empty;
        [ObservableProperty] private string label = string.Empty;
        [ObservableProperty] private string value = string.Empty;
    }
}
