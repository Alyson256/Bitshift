using System;
using System.Globalization;

namespace Bitshift.Services.Abstractions
{
    public interface ILocalizationService
    {
        string CurrentLanguage { get; }
        CultureInfo CurrentCulture { get; }
        string Get(string key);
        string Format(string key, params object?[] args);
        void SetLanguage(string language);
        event Action? LanguageChanged;
    }
}
