import { useCallback, useState } from "react";
import { sendWindowCommand } from "../services/win32TelemetryBridge";
import type { AppSettings } from "../types/bitshift";

export type WindowVisualState =
  | "normal"
  | "minimized_tray"
  | "minimized_taskbar"
  | "exited";

interface UseSystemTrayOptions {
  appSettings: AppSettings;
  updateSettings: (updater: (prev: AppSettings) => AppSettings) => void;
  scheduleTimeout: (fn: () => void, ms: number) => number;
  onCleanRam: () => void;
  t: (key: string) => string;
}

export function useSystemTray({
  appSettings,
  updateSettings,
  scheduleTimeout,
  onCleanRam,
  t,
}: UseSystemTrayOptions) {
  const [windowState, setWindowState] = useState<WindowVisualState>("normal");
  const [showTrayBalloon, setShowTrayBalloon] = useState<boolean>(false);
  const [trayToastMessage, setTrayToastMessage] = useState<string | null>(null);

  const minimizeWindow = useCallback(() => {
    sendWindowCommand("minimize", appSettings.minimizeToTray);

    if (appSettings.minimizeToTray) {
      setWindowState("minimized_tray");
      setTrayToastMessage(null);
      if (appSettings.showTrayNotificationOnMinimize) {
        setShowTrayBalloon(true);
        scheduleTimeout(() => setShowTrayBalloon(false), 3500);
      }
    } else {
      setWindowState("minimized_taskbar");
    }
  }, [appSettings.minimizeToTray, appSettings.showTrayNotificationOnMinimize, scheduleTimeout]);

  const testMinimizeToTray = useCallback(() => {
    if (!appSettings.minimizeToTray) {
      updateSettings((prev) => ({ ...prev, minimizeToTray: true }));
    }
    setWindowState("minimized_tray");
    setTrayToastMessage(null);
    if (appSettings.showTrayNotificationOnMinimize) {
      setShowTrayBalloon(true);
      scheduleTimeout(() => setShowTrayBalloon(false), 3500);
    }
  }, [
    appSettings.minimizeToTray,
    appSettings.showTrayNotificationOnMinimize,
    scheduleTimeout,
    updateSettings,
  ]);

  const restoreFromTray = useCallback(() => {
    setWindowState("normal");
    setShowTrayBalloon(false);
    setTrayToastMessage(null);
    sendWindowCommand("restore");
  }, []);

  const cleanRamFromTray = useCallback(() => {
    onCleanRam();
    setTrayToastMessage(t("tray.ram_cleaned_toast"));
    scheduleTimeout(() => setTrayToastMessage(null), 3200);
  }, [onCleanRam, scheduleTimeout, t]);

  const exitFromTray = useCallback(() => {
    setShowTrayBalloon(false);
    setTrayToastMessage(null);
    setWindowState("exited");
    sendWindowCommand("exit");
  }, []);

  const dismissBalloon = useCallback(() => {
    setShowTrayBalloon(false);
    setTrayToastMessage(null);
  }, []);

  return {
    windowState,
    showTrayBalloon,
    trayToastMessage,
    minimizeWindow,
    testMinimizeToTray,
    restoreFromTray,
    cleanRamFromTray,
    exitFromTray,
    dismissBalloon,
  };
}
