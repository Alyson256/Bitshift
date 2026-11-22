using System;

namespace Bitshift.Services
{
    public interface ILocalizationService
    {
        string CurrentLanguage { get; }
        string Get(string key);
        void SetLanguage(string language);
        event Action? LanguageChanged;
    }
}
