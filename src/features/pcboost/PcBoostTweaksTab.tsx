import React from "react";
import {
  BatteryCharging,
  CheckCircle2,
  Cpu,
  Scale,
  X,
  Zap,
} from "lucide-react";
import { PC_BOOST_MODES } from "../../data/pcBoost";
import type { AccentTheme, PcBoostModeId } from "../../types/bitshift";

interface PcBoostTweaksTabProps {
  isDarkMode: boolean;
  activeTheme: AccentTheme;
  cardSurface: string;
  activeMode: PcBoostModeId;
  modeResult: { mode: PcBoostModeId; timestamp: string } | null;
  onDismissModeResult: () => void;
  onSelectMode: (mode: PcBoostModeId) => void;
  t: (key: string) => string;
}

const MODE_ICON_MAP: Record<PcBoostModeId, React.ComponentType<{ className?: string }>> = {
  eco: BatteryCharging,
  balanced: Scale,
  performance: Zap,
};

export const PcBoostTweaksTab: React.FC<PcBoostTweaksTabProps> = ({
  isDarkMode,
  activeTheme,
  cardSurface,
  activeMode,
  modeResult,
  onDismissModeResult,
  onSelectMode,
  t,
}) => {
  return (
    <div className="space-y-6">
      {/* Section 1: 3 Power Profile Cards */}
      <div className="space-y-3">
        <div>
          <h2 className={`text-sm font-bold ${isDarkMode ? "text-zinc-100" : "text-zinc-900"}`}>
            {t("pcboost.section_modes_title")}
          </h2>
          <p className={`text-xs mt-0.5 ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
            {t("pcboost.section_modes_desc")}
          </p>
        </div>

        {modeResult && (
          <div
            className={`p-3.5 border rounded-xl flex items-center justify-between text-xs ${
              isDarkMode
                ? "bg-emerald-950/35 border-emerald-800/60 text-emerald-300"
                : "bg-emerald-50 border-emerald-200 text-emerald-800"
            }`}
          >
            <div className="flex items-center gap-2">
              <CheckCircle2 className="w-4 h-4 text-emerald-500 shrink-0" />
              <span>
                <strong>
                  {t(
                    PC_BOOST_MODES.find((m) => m.id === modeResult.mode)?.titleKey ??
                      "pcboost.mode_balanced_title"
                  )}
                </strong>{" "}
                — {t("pcboost.mode_applied_banner")} ({modeResult.timestamp})
              </span>
            </div>
            <button
              type="button"
              onClick={onDismissModeResult}
              aria-label={t("common.close")}
              className="text-emerald-500 hover:text-emerald-300 p-1"
            >
              <X className="w-3.5 h-3.5" />
            </button>
          </div>
        )}

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4 items-stretch">
          {PC_BOOST_MODES.map((mode) => {
            const isActive = activeMode === mode.id;
            const ModeIcon = MODE_ICON_MAP[mode.id] || Cpu;

            return (
              <div
                key={mode.id}
                className={`border rounded-xl p-5 flex flex-col justify-between gap-4 transition-colors duration-150 ${
                  isActive
                    ? isDarkMode
                      ? "bg-[#171724] border-zinc-600 shadow-sm"
                      : "bg-white border-zinc-400 shadow-xs"
                    : cardSurface
                }`}
                style={
                  isActive
                    ? {
                        borderColor: activeTheme.border,
                      }
                    : undefined
                }
              >
                <div className="space-y-3">
                  <div className="flex items-center justify-between gap-2">
                    <div
                      className={`w-9 h-9 rounded-lg border flex items-center justify-center shrink-0 ${
                        isDarkMode
                          ? "bg-zinc-800/80 border-zinc-700/60 text-zinc-200"
                          : "bg-zinc-100 border-zinc-200 text-zinc-700"
                      }`}
                      style={
                        isActive
                          ? {
                              backgroundColor: activeTheme.subtle,
                              borderColor: activeTheme.border,
                              color: activeTheme.text,
                            }
                          : undefined
                      }
                    >
                      <ModeIcon className="w-4 h-4" />
                    </div>

                    <span
                      className={`text-[10px] font-mono uppercase px-2 py-0.5 rounded border ${
                        isActive
                          ? "font-semibold"
                          : isDarkMode
                            ? "bg-zinc-900 border-zinc-800 text-zinc-400"
                            : "bg-zinc-100 border-zinc-200 text-zinc-600"
                      }`}
                      style={
                        isActive
                          ? {
                              backgroundColor: activeTheme.subtle,
                              borderColor: activeTheme.border,
                              color: activeTheme.text,
                            }
                          : undefined
                      }
                    >
                      {isActive ? t("pcboost.mode_active_badge") : t(mode.badgeKey)}
                    </span>
                  </div>

                  <div>
                    <h3
                      className={`text-sm font-bold ${
                        isDarkMode ? "text-zinc-100" : "text-zinc-900"
                      }`}
                    >
                      {t(mode.titleKey)}
                    </h3>
                    <p
                      className={`text-xs mt-1 leading-relaxed ${
                        isDarkMode ? "text-zinc-400" : "text-zinc-600"
                      }`}
                    >
                      {t(mode.descKey)}
                    </p>
                  </div>

                  <ul
                    className={`space-y-1.5 pt-2 border-t text-[11px] ${
                      isDarkMode
                        ? "border-zinc-800/70 text-zinc-300"
                        : "border-zinc-200 text-zinc-700"
                    }`}
                  >
                    {mode.effectsKeys.map((key) => (
                      <li key={key} className="flex items-start gap-1.5">
                        <span
                          className="mt-1.5 w-1.5 h-1.5 rounded-full shrink-0"
                          style={{ backgroundColor: activeTheme.solid }}
                        />
                        <span>{t(key)}</span>
                      </li>
                    ))}
                  </ul>
                </div>

                <button
                  type="button"
                  onClick={() => onSelectMode(mode.id)}
                  className={`w-full min-h-[44px] rounded-xl text-xs font-bold transition-colors ${
                    isActive
                      ? "text-white shadow-xs"
                      : isDarkMode
                        ? "bg-zinc-800 hover:bg-zinc-700 text-zinc-100 border border-zinc-700/80"
                        : "bg-zinc-100 hover:bg-zinc-200 text-zinc-900 border border-zinc-300"
                  }`}
                  style={isActive ? { backgroundColor: activeTheme.solid } : undefined}
                >
                  {isActive ? t("pcboost.mode_is_active_btn") : t("pcboost.mode_activate_btn")}
                </button>
              </div>
            );
          })}
        </div>
      </div>

    </div>
  );
};
