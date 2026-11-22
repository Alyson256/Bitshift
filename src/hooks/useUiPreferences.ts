import { useCallback, useEffect, useMemo, useState } from "react";
import { ACCENT_THEMES } from "../data/themes";
import { getTranslation, type Language } from "../i18n";

const UI_PREFS_STORAGE_KEY = "bitshift_ui_preferences";

interface StoredUiPreferences {
  language: Language;
  isDarkMode: boolean;
  activeThemeId: string;
}

const DEFAULT_UI_PREFS: StoredUiPreferences = {
  language: "pt",
  isDarkMode: true,
  activeThemeId: "win11-blue",
};

function loadUiPreferences(): StoredUiPreferences {
  try {
    const raw = window.localStorage.getItem(UI_PREFS_STORAGE_KEY);
    if (!raw) return DEFAULT_UI_PREFS;
    const parsed = JSON.parse(raw) as Partial<StoredUiPreferences>;
    const validTheme = ACCENT_THEMES.some((th) => th.id === parsed.activeThemeId);
    return {
      language: parsed.language === "en" || parsed.language === "pt" ? parsed.language : "pt",
      isDarkMode: typeof parsed.isDarkMode === "boolean" ? parsed.isDarkMode : true,
      activeThemeId:
        validTheme && parsed.activeThemeId ? parsed.activeThemeId : DEFAULT_UI_PREFS.activeThemeId,
    };
  } catch {
    return DEFAULT_UI_PREFS;
  }
}

export function useUiPreferences() {
  const initial = useMemo(() => loadUiPreferences(), []);
  const [language, setLanguage] = useState<Language>(initial.language);
  const [isDarkMode, setIsDarkMode] = useState<boolean>(initial.isDarkMode);
  const [activeThemeId, setActiveThemeId] = useState<string>(initial.activeThemeId);

  const activeTheme = useMemo(
    () => ACCENT_THEMES.find((th) => th.id === activeThemeId) || ACCENT_THEMES[0],
    [activeThemeId]
  );

  useEffect(() => {
    try {
      const payload: StoredUiPreferences = { language, isDarkMode, activeThemeId };
      window.localStorage.setItem(UI_PREFS_STORAGE_KEY, JSON.stringify(payload));
    } catch {
      // Ignore storage restrictions
    }
  }, [language, isDarkMode, activeThemeId]);

  useEffect(() => {
    const root = document.documentElement;
    root.lang = language === "pt" ? "pt-BR" : "en";
    root.style.colorScheme = isDarkMode ? "dark" : "light";
    root.style.setProperty("--accent-solid", activeTheme.solid);
    root.style.setProperty("--accent-hover", activeTheme.hover);
    root.style.setProperty("--accent-subtle", activeTheme.subtle);
    root.style.setProperty("--accent-border", activeTheme.border);
    root.style.setProperty("--accent-text", activeTheme.text);
  }, [activeTheme, isDarkMode, language]);

  const toggleDarkMode = useCallback(() => {
    setIsDarkMode((prev) => !prev);
  }, []);

  const resetUiPreferences = useCallback(() => {
    setLanguage(DEFAULT_UI_PREFS.language);
    setIsDarkMode(DEFAULT_UI_PREFS.isDarkMode);
    setActiveThemeId(DEFAULT_UI_PREFS.activeThemeId);
  }, []);

  const t = useCallback((key: string) => getTranslation(key, language), [language]);

  return {
    language,
    setLanguage,
    isDarkMode,
    toggleDarkMode,
    activeThemeId,
    setActiveThemeId,
    activeTheme,
    resetUiPreferences,
    t,
  };
}
