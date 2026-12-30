using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using Bitshift.Services.Abstractions;
using Bitshift.Services.Localization;

namespace Bitshift.Services
{
    public sealed class LocalizationService : ILocalizationService
    {
        private static readonly CultureInfo PtCulture = CultureInfo.GetCultureInfo("pt-BR");
        private static readonly CultureInfo EnCulture = CultureInfo.GetCultureInfo("en-US");

        private volatile string _currentLanguage = "en";
        private volatile CultureInfo _currentCulture = EnCulture;
        private readonly Dictionary<string, Dictionary<string, string>> _translations;

        public string CurrentLanguage => _currentLanguage;
        public CultureInfo CurrentCulture => _currentCulture;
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
            ApplyCulture(_currentCulture);
        }

        internal IReadOnlyDictionary<string, Dictionary<string, string>> AllTranslations => _translations;

        public string Get(string key)
        {
            string lang = _currentLanguage;
            if (_translations.TryGetValue(key, out var entry))
            {
                if (entry.TryGetValue(lang, out var value))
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
            if (args is not { Length: > 0 }) return template;

            try
            {
                return string.Format(_currentCulture, template, args);
            }
            catch (FormatException)
            {
                return template;
            }
        }

        public void SetLanguage(string language)
        {
            if (language != "pt" && language != "en") return;

            CultureInfo culture = language == "pt" ? PtCulture : EnCulture;
            _currentLanguage = language;
            _currentCulture = culture;
            ApplyCulture(culture);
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
