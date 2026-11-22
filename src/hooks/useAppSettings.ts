import { useCallback, useEffect, useState } from "react";
import { syncHostSettings } from "../services/win32TelemetryBridge";
import type { AppSettings } from "../types/bitshift";

export const DEFAULT_APP_SETTINGS: AppSettings = {
  minimizeToTray: true,
  showTrayNotificationOnMinimize: true,
  autoCheckUpdatesOnStartup: true,
};

const SETTINGS_STORAGE_KEY = "bitshift_settings";

function loadInitialSettings(): AppSettings {
  try {
    const raw = window.localStorage.getItem(SETTINGS_STORAGE_KEY);
    if (!raw) return DEFAULT_APP_SETTINGS;
    const parsed = JSON.parse(raw) as Partial<AppSettings>;
    return {
      minimizeToTray:
        typeof parsed.minimizeToTray === "boolean"
          ? parsed.minimizeToTray
          : DEFAULT_APP_SETTINGS.minimizeToTray,
      showTrayNotificationOnMinimize:
        typeof parsed.showTrayNotificationOnMinimize === "boolean"
          ? parsed.showTrayNotificationOnMinimize
          : DEFAULT_APP_SETTINGS.showTrayNotificationOnMinimize,
      autoCheckUpdatesOnStartup:
        typeof parsed.autoCheckUpdatesOnStartup === "boolean"
          ? parsed.autoCheckUpdatesOnStartup
          : DEFAULT_APP_SETTINGS.autoCheckUpdatesOnStartup,
    };
  } catch {
    return DEFAULT_APP_SETTINGS;
  }
}

export function useAppSettings() {
  const [appSettings, setAppSettings] = useState<AppSettings>(() => loadInitialSettings());

  useEffect(() => {
    try {
      window.localStorage.setItem(SETTINGS_STORAGE_KEY, JSON.stringify(appSettings));
    } catch {
      // Ignore storage restrictions
    }
    syncHostSettings(appSettings);
  }, [appSettings]);

  const updateSettings = useCallback((updater: (prev: AppSettings) => AppSettings) => {
    setAppSettings((prev) => updater(prev));
  }, []);

  const resetSettings = useCallback(() => {
    setAppSettings(DEFAULT_APP_SETTINGS);
  }, []);

  return {
    appSettings,
    updateSettings,
    resetSettings,
  };
}
