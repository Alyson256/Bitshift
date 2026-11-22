import React from "react";
import { Bell, Globe, Minimize2, Moon, Palette, RefreshCw, RotateCcw, Settings, Sun } from "lucide-react";
import { ToggleSwitch } from "../../components/ui/ToggleSwitch";
import type { Language } from "../../i18n";
import type { AccentTheme, AppSettings } from "../../types/bitshift";

interface SettingRowProps {
  icon: React.ReactNode;
  title: string;
  description: string;
  isDarkMode: boolean;
  control: React.ReactNode;
}

const SettingRow: React.FC<SettingRowProps> = ({
  icon,
  title,
  description,
  isDarkMode,
  control,
}) => (
  <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-3">
    <div className="flex items-start gap-3 min-w-0">
      <div className="mt-0.5 shrink-0">{icon}</div>
      <div className="space-y-0.5">
        <p className={`text-sm font-semibold ${isDarkMode ? "text-zinc-100" : "text-zinc-900"}`}>
          {title}
        </p>
        <p className={`text-xs ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
          {description}
        </p>
      </div>
    </div>
    <div className="shrink-0 flex items-center">{control}</div>
  </div>
);

interface SettingsViewProps {
  settings: AppSettings;
  onUpdateSettings: (updater: (prev: AppSettings) => AppSettings) => void;
  onResetSettings: () => void;
  onTestMinimizeToTray: () => void;
  language: Language;
  onChangeLanguage: (lang: Language) => void;
  isDarkMode: boolean;
  onToggleDarkMode: () => void;
  activeTheme: AccentTheme;
  onOpenColorModal: () => void;
  t: (key: string) => string;
}

export const SettingsView: React.FC<SettingsViewProps> = ({
  settings,
  onUpdateSettings,
  onResetSettings,
  onTestMinimizeToTray,
  language,
  onChangeLanguage,
  isDarkMode,
  onToggleDarkMode,
  activeTheme,
  onOpenColorModal,
  t,
}) => {
  const cardClass = `border rounded-xl p-5 space-y-4 ${
    isDarkMode ? "bg-[#14141d] border-zinc-800/90" : "bg-white border-zinc-200 shadow-xs"
  }`;

  const dividerClass = `border-t ${isDarkMode ? "border-zinc-800/70" : "border-zinc-200"}`;

  const outlineBtnClass = `inline-flex items-center justify-center gap-2 px-3.5 min-h-[44px] rounded-lg border text-xs font-semibold transition-colors shrink-0 ${
    isDarkMode
      ? "bg-zinc-900 border-zinc-700 text-zinc-200 hover:bg-zinc-800"
      : "bg-zinc-100 border-zinc-300 text-zinc-800 hover:bg-zinc-200"
  }`;

  return (
    <div className="space-y-5">
      {/* Header */}
      <div
        className={`border rounded-xl p-5 flex flex-col sm:flex-row sm:items-center justify-between gap-4 ${
          isDarkMode ? "bg-[#161622] border-zinc-800" : "bg-white border-zinc-200 shadow-xs"
        }`}
      >
        <div className="flex items-start gap-3.5">
          <div
            className={`p-2.5 rounded-lg border shrink-0 ${
              isDarkMode
                ? "bg-zinc-800/80 border-zinc-700/60 text-zinc-200"
                : "bg-zinc-100 border-zinc-200 text-zinc-700"
            }`}
          >
            <Settings className="w-5 h-5" />
          </div>
          <div className="space-y-1">
            <h1 className={`text-base font-bold ${isDarkMode ? "text-zinc-100" : "text-zinc-900"}`}>
              {t("settings.title")}
            </h1>
            <p
              className={`text-xs leading-relaxed max-w-2xl ${
                isDarkMode ? "text-zinc-400" : "text-zinc-600"
              }`}
            >
              {t("settings.subtitle")}
            </p>
          </div>
        </div>

        <button type="button" onClick={onResetSettings} className={outlineBtnClass}>
          <RotateCcw className="w-3.5 h-3.5" />
          {t("settings.reset_btn")}
        </button>
      </div>

      {/* System Tray Section */}
      <section aria-labelledby="settings-tray-heading" className="space-y-2.5">
        <h2
          id="settings-tray-heading"
          className={`text-xs font-bold uppercase tracking-wider px-1 ${
            isDarkMode ? "text-zinc-400" : "text-zinc-600"
          }`}
        >
          {t("settings.tray_section")}
        </h2>

        <div className={cardClass}>
          <SettingRow
            icon={<Minimize2 className="w-4 h-4" style={{ color: activeTheme.text }} />}
            title={t("settings.minimize_to_tray")}
            description={t("settings.minimize_to_tray_desc")}
            isDarkMode={isDarkMode}
            control={
              <ToggleSwitch
                checked={settings.minimizeToTray}
                onToggle={() =>
                  onUpdateSettings((prev) => ({
                    ...prev,
                    minimizeToTray: !prev.minimizeToTray,
                  }))
                }
                accentColor={activeTheme.solid}
                isDarkMode={isDarkMode}
                label={t("settings.minimize_to_tray")}
              />
            }
          />

          <div className={dividerClass} />

          <div className={settings.minimizeToTray ? "" : "opacity-50 pointer-events-none"}>
            <SettingRow
              icon={<Bell className="w-4 h-4" style={{ color: activeTheme.text }} />}
              title={t("settings.tray_notification")}
              description={t("settings.tray_notification_desc")}
              isDarkMode={isDarkMode}
              control={
                <ToggleSwitch
                  checked={settings.showTrayNotificationOnMinimize}
                  onToggle={() =>
                    onUpdateSettings((prev) => ({
                      ...prev,
                      showTrayNotificationOnMinimize: !prev.showTrayNotificationOnMinimize,
                    }))
                  }
                  accentColor={activeTheme.solid}
                  isDarkMode={isDarkMode}
                  label={t("settings.tray_notification")}
                />
              }
            />
          </div>

          <div className={dividerClass} />

          <div className="flex items-center justify-end pt-1">
            <button type="button" onClick={onTestMinimizeToTray} className={outlineBtnClass}>
              <Minimize2 className="w-3.5 h-3.5" />
              {t("settings.test_minimize")}
            </button>
          </div>
        </div>
      </section>

      {/* General Preferences Section */}
      <section aria-labelledby="settings-general-heading" className="space-y-2.5">
        <h2
          id="settings-general-heading"
          className={`text-xs font-bold uppercase tracking-wider px-1 ${
            isDarkMode ? "text-zinc-400" : "text-zinc-600"
          }`}
        >
          {t("settings.general_section")}
        </h2>

        <div className={cardClass}>
          <SettingRow
            icon={<Globe className="w-4 h-4" style={{ color: activeTheme.text }} />}
            title={t("settings.language_label")}
            description={t("settings.language_desc")}
            isDarkMode={isDarkMode}
            control={
              <div className="flex items-center gap-2">
                {(
                  [
                    { code: "pt", label: "Português (BR)" },
                    { code: "en", label: "English (US)" },
                  ] as const
                ).map(({ code, label }) => (
                  <button
                    key={code}
                    type="button"
                    onClick={() => onChangeLanguage(code)}
                    className={`px-3 min-h-[44px] rounded-lg border text-xs font-semibold transition-colors ${
                      language === code
                        ? "text-white border-transparent"
                        : isDarkMode
                          ? "bg-zinc-900 border-zinc-700 text-zinc-300 hover:bg-zinc-800"
                          : "bg-zinc-50 border-zinc-300 text-zinc-700 hover:bg-zinc-100"
                    }`}
                    style={language === code ? { backgroundColor: activeTheme.solid } : undefined}
                  >
                    {label}
                  </button>
                ))}
              </div>
            }
          />

          <div className={dividerClass} />

          <SettingRow
            icon={
              isDarkMode ? (
                <Moon className="w-4 h-4" style={{ color: activeTheme.text }} />
              ) : (
                <Sun className="w-4 h-4" style={{ color: activeTheme.text }} />
              )
            }
            title={t("settings.theme_label")}
            description={t("settings.theme_desc")}
            isDarkMode={isDarkMode}
            control={
              <button type="button" onClick={onToggleDarkMode} className={outlineBtnClass}>
                {isDarkMode ? (
                  <>
                    <Moon className="w-3.5 h-3.5" />
                    {t("overview.theme_dark")}
                  </>
                ) : (
                  <>
                    <Sun className="w-3.5 h-3.5" />
                    {t("overview.theme_light")}
                  </>
                )}
              </button>
            }
          />

          <div className={dividerClass} />

          <SettingRow
            icon={<Palette className="w-4 h-4" style={{ color: activeTheme.text }} />}
            title={t("settings.accent_label")}
            description={t("settings.accent_desc")}
            isDarkMode={isDarkMode}
            control={
              <button type="button" onClick={onOpenColorModal} className={outlineBtnClass}>
                <span
                  className="w-3 h-3 rounded-full border border-white/20"
                  style={{ backgroundColor: activeTheme.solid }}
                />
                {t("settings.accent_customize")}
              </button>
            }
          />

          <div className={dividerClass} />

          <SettingRow
            icon={<RefreshCw className="w-4 h-4" style={{ color: activeTheme.text }} />}
            title={t("settings.auto_update_check")}
            description={t("settings.auto_update_check_desc")}
            isDarkMode={isDarkMode}
            control={
              <ToggleSwitch
                checked={settings.autoCheckUpdatesOnStartup}
                onToggle={() =>
                  onUpdateSettings((prev) => ({
                    ...prev,
                    autoCheckUpdatesOnStartup: !prev.autoCheckUpdatesOnStartup,
                  }))
                }
                accentColor={activeTheme.solid}
                isDarkMode={isDarkMode}
                label={t("settings.auto_update_check")}
              />
            }
          />
        </div>
      </section>
    </div>
  );
};
