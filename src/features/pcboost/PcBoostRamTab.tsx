import React from "react";
import { CheckCircle2, HardDrive, X } from "lucide-react";
import { EMPTY_SPEC_VALUE } from "../../data/hardwareSpecs";
import type { AccentTheme, Win32RamSnapshot } from "../../types/bitshift";

interface PcBoostRamTabProps {
  isDarkMode: boolean;
  activeTheme: AccentTheme;
  cardSurface: string;
  ramSnapshot: Win32RamSnapshot;
  isCleaningRam: boolean;
  ramCleanResult: { timestamp: string } | null;
  onDismissRamCleanResult: () => void;
  onCleanRam: () => void;
  t: (key: string) => string;
}

export const PcBoostRamTab: React.FC<PcBoostRamTabProps> = ({
  isDarkMode,
  activeTheme,
  cardSurface,
  ramSnapshot,
  isCleaningRam,
  ramCleanResult,
  onDismissRamCleanResult,
  onCleanRam,
  t,
}) => {
  const ramInUseDisplay =
    ramSnapshot.usedGb !== null ? `${ramSnapshot.usedGb.toFixed(1)} GB` : EMPTY_SPEC_VALUE;
  const ramFreeDisplay =
    ramSnapshot.freeGb !== null ? `${ramSnapshot.freeGb.toFixed(1)} GB` : EMPTY_SPEC_VALUE;
  const ramUsagePercent =
    ramSnapshot.usagePercent !== null
      ? Math.max(0, Math.min(100, Math.round(ramSnapshot.usagePercent)))
      : 0;
  const ramPercentDisplay =
    ramSnapshot.usagePercent !== null
      ? `${ramUsagePercent}% ${t("pcboost.ram_of_total")}`
      : EMPTY_SPEC_VALUE;
  const ramFreqDisplay = ramSnapshot.configuredSpeed || EMPTY_SPEC_VALUE;
  const ramBusDisplay = ramSnapshot.memoryBus || EMPTY_SPEC_VALUE;

  return (
    <div className="space-y-5">
      <div
        className={`border rounded-xl p-5 flex flex-col md:flex-row md:items-center justify-between gap-4 ${cardSurface}`}
      >
        <div className="space-y-1">
          <h2
            className={`text-sm font-bold flex items-center gap-2 ${
              isDarkMode ? "text-zinc-100" : "text-zinc-900"
            }`}
          >
            <HardDrive className="w-4 h-4 text-emerald-500" />
            {t("pcboost.tab_ram")}
          </h2>
          <p className={`text-xs ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
            {t("pcboost.ram_desc")}
          </p>
        </div>

        <button
          type="button"
          onClick={onCleanRam}
          disabled={isCleaningRam}
          className="flex items-center justify-center px-5 py-2.5 rounded-xl text-xs font-bold text-white transition-all shadow-md disabled:opacity-50 shrink-0"
          style={{ backgroundColor: activeTheme.solid }}
        >
          {isCleaningRam ? t("pcboost.cleaning_ram") : t("pcboost.clean_ram_btn")}
        </button>
      </div>

      {ramCleanResult && (
        <div
          className={`p-3.5 border rounded-xl flex items-center justify-between text-xs ${
            isDarkMode
              ? "bg-emerald-950/40 border-emerald-800/60 text-emerald-300"
              : "bg-emerald-50 border-emerald-200 text-emerald-800"
          }`}
        >
          <div className="flex items-center gap-2">
            <CheckCircle2 className="w-4 h-4 text-emerald-500 shrink-0" />
            <span>
              {t("pcboost.ram_cleaned_success")} ({ramCleanResult.timestamp})
            </span>
          </div>
          <button
            type="button"
            onClick={onDismissRamCleanResult}
            aria-label={t("common.close")}
            className="text-emerald-500 hover:text-emerald-300 p-1"
          >
            <X className="w-3.5 h-3.5" />
          </button>
        </div>
      )}

      <div className="grid grid-cols-1 md:grid-cols-3 gap-4 text-xs">
        <div className={`border rounded-xl p-4 flex flex-col justify-between gap-2 text-center ${cardSurface}`}>
          <div className="space-y-1">
            <span className="text-[10px] font-mono text-zinc-400 uppercase">
              {t("pcboost.ram_in_use")}
            </span>
            <div
              className={`text-2xl font-bold font-mono ${
                isDarkMode ? "text-zinc-100" : "text-zinc-900"
              }`}
            >
              {ramInUseDisplay}
            </div>
            <span className="text-[11px] text-zinc-500 font-mono">{ramPercentDisplay}</span>
          </div>
          <div
            role="progressbar"
            aria-label={t("pcboost.ram_in_use")}
            aria-valuenow={ramUsagePercent}
            aria-valuemin={0}
            aria-valuemax={100}
            className={`w-full h-1.5 rounded-full overflow-hidden ${
              isDarkMode ? "bg-zinc-800" : "bg-zinc-200"
            }`}
          >
            <div
              className="h-full rounded-full transition-[width] duration-300 motion-reduce:transition-none"
              style={{
                width: `${ramUsagePercent}%`,
                backgroundColor:
                  ramUsagePercent >= 85 ? "#f59e0b" : activeTheme.solid,
              }}
            />
          </div>
        </div>

        <div className={`border rounded-xl p-4 space-y-1 text-center ${cardSurface}`}>
          <span className="text-[10px] font-mono text-zinc-400 uppercase">
            {t("pcboost.ram_free")}
          </span>
          <div className="text-2xl font-bold font-mono text-emerald-500">{ramFreeDisplay}</div>
          <span className="text-[11px] text-zinc-500 font-mono">
            {t("pcboost.ram_available_now")}
          </span>
        </div>

        <div className={`border rounded-xl p-4 space-y-1 text-center ${cardSurface}`}>
          <span className="text-[10px] font-mono text-zinc-400 uppercase">
            {t("pcboost.ram_freq")}
          </span>
          <div
            className={`text-2xl font-bold font-mono ${
              isDarkMode ? "text-zinc-100" : "text-zinc-900"
            }`}
          >
            {ramFreqDisplay}
          </div>
          <span className="text-[11px] text-zinc-500 font-mono">{ramBusDisplay}</span>
        </div>
      </div>
    </div>
  );
};
