using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using Bitshift.Services.Abstractions;
using Bitshift.Services.Localization;

namespace Bitshift.Services
{
    public class LocalizationService : ILocalizationService
    {
        private static readonly CultureInfo PtCulture = CultureInfo.GetCultureInfo("pt-BR");
        private static readonly CultureInfo EnCulture = CultureInfo.GetCultureInfo("en-US");

        private string _currentLanguage = "en";
        private readonly Dictionary<string, Dictionary<string, string>> _translations;

        public string CurrentLanguage => _currentLanguage;
        public CultureInfo CurrentCulture { get; private set; } = EnCulture;
        public event Action? LanguageChanged;

        public LocalizationService()
        {
            _translations = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
            CommonTranslations.Register(_translations);
            DashboardTranslations.Register(_translations);
            BoostTranslations.Register(_translations);
            SpecsTranslations.Register(_translations);
            TweaksTranslations.Register(_translations);
            SettingsTranslations.Register(_translations);
            AboutTranslations.Register(_translations);
            ApplyCulture(CurrentCulture);
        }

        public string Get(string key)
        {
            if (_translations.TryGetValue(key, out var entry))
            {
                if (entry.TryGetValue(_currentLanguage, out var value))
                {
                    return value;
                }

                if (entry.TryGetValue("en", out var fallback))
                {
                    return fallback;
                }
            }

            return key;
        }

        public string Format(string key, params object?[] args)
        {
            string template = Get(key);
            return args is { Length: > 0 }
                ? string.Format(CurrentCulture, template, args)
                : template;
        }

        public void SetLanguage(string language)
        {
            if (language != "pt" && language != "en") return;

            _currentLanguage = language;
            CurrentCulture = language == "pt" ? PtCulture : EnCulture;
            ApplyCulture(CurrentCulture);
            LanguageChanged?.Invoke();
        }

        private static void ApplyCulture(CultureInfo culture)
        {
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            var mainWindow = Application.Current?.MainWindow;
            if (mainWindow != null)
            {
                if (mainWindow.Dispatcher.CheckAccess())
                {
                    mainWindow.Language = XmlLanguage.GetLanguage(culture.IetfLanguageTag);
                }
                else if (!mainWindow.Dispatcher.HasShutdownStarted)
                {
                    mainWindow.Dispatcher.BeginInvoke(() =>
                        mainWindow.Language = XmlLanguage.GetLanguage(culture.IetfLanguageTag));
                }
            }
        }
    }
}
