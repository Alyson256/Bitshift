import React from "react";
import { CheckCircle2, Trash2, X } from "lucide-react";
import { EMPTY_SPEC_VALUE } from "../../data/hardwareSpecs";
import { CLEANER_CATEGORIES } from "../../data/pcBoost";
import type { AccentTheme } from "../../types/bitshift";

function formatScannedSize(mb: number | null | undefined, fallbackLabel: string): string {
  if (mb === null || mb === undefined || !Number.isFinite(mb)) return fallbackLabel;
  if (mb >= 1024) return `${(mb / 1024).toFixed(2)} GB`;
  return `${Math.round(mb)} MB`;
}

interface PcBoostCleanerTabProps {
  isDarkMode: boolean;
  activeTheme: AccentTheme;
  cardSurface: string;
  cleanerSelection: Record<string, boolean>;
  onToggleCleanerItem: (id: string) => void;
  unusedDaysThreshold: number;
  onChangeUnusedDays: (days: number) => void;
  cleanerScannedSizesMb: Record<string, number | null>;
  isCleaningSystem: boolean;
  systemCleanResult: { timestamp: string } | null;
  onDismissSystemCleanResult: () => void;
  onCleanSystem: () => void;
  t: (key: string) => string;
}

export const PcBoostCleanerTab: React.FC<PcBoostCleanerTabProps> = ({
  isDarkMode,
  activeTheme,
  cardSurface,
  cleanerSelection,
  onToggleCleanerItem,
  unusedDaysThreshold,
  onChangeUnusedDays,
  cleanerScannedSizesMb,
  isCleaningSystem,
  systemCleanResult,
  onDismissSystemCleanResult,
  onCleanSystem,
  t,
}) => {
  const hasAnyCleanerSelected = Object.values(cleanerSelection).some(Boolean);

  const scannedTotalMb = [...CLEANER_CATEGORIES.map((c) => c.id), "unused_files"].reduce<
    number | null
  >((acc, id) => {
    if (!cleanerSelection[id]) return acc;
    const val = cleanerScannedSizesMb[id];
    if (val === null || val === undefined) return acc;
    return (acc ?? 0) + val;
  }, null);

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
            <Trash2 className="w-4 h-4 text-emerald-500" />
            {t("cleaner.title")}
          </h2>
          <p className={`text-xs ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
            {t("cleaner.subtitle")}
          </p>
        </div>

        <div className="flex items-center gap-3 shrink-0">
          <div className="text-right">
            <span className="text-[10px] font-mono text-zinc-500 uppercase block">
              {t("cleaner.total_selected")}
            </span>
            <span className="text-base font-bold font-mono text-emerald-500">
              {formatScannedSize(scannedTotalMb, EMPTY_SPEC_VALUE)}
            </span>
          </div>

          <button
            type="button"
            onClick={onCleanSystem}
            disabled={isCleaningSystem || !hasAnyCleanerSelected}
            className="flex items-center justify-center px-5 py-2.5 rounded-xl text-xs font-bold text-white transition-all shadow-md disabled:opacity-50"
            style={{ backgroundColor: activeTheme.solid }}
          >
            {isCleaningSystem ? t("cleaner.cleaning") : t("cleaner.clean_btn")}
          </button>
        </div>
      </div>

      {systemCleanResult && (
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
              {t("cleaner.success")} ({systemCleanResult.timestamp})
            </span>
          </div>
          <button
            type="button"
            onClick={onDismissSystemCleanResult}
            aria-label={t("common.close")}
            className="text-emerald-500 hover:text-emerald-300 p-1"
          >
            <X className="w-3.5 h-3.5" />
          </button>
        </div>
      )}

      {/* Cleaner Category Cards */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-3.5">
        {CLEANER_CATEGORIES.map((cat) => {
          const checked = Boolean(cleanerSelection[cat.id]);
          const sizeLabel = formatScannedSize(cleanerScannedSizesMb[cat.id], EMPTY_SPEC_VALUE);
          return (
            <label
              key={cat.id}
              className={`p-4 rounded-xl border transition-colors duration-150 cursor-pointer flex items-start gap-3.5 ${
                checked
                  ? isDarkMode
                    ? "bg-[#161623] border-zinc-700"
                    : "bg-white border-zinc-300 shadow-xs"
                  : isDarkMode
                    ? "bg-[#14141d] border-zinc-800/80 hover:border-zinc-700/80 opacity-80"
                    : "bg-zinc-50 border-zinc-200 hover:border-zinc-300 opacity-85"
              }`}
            >
              <input
                type="checkbox"
                checked={checked}
                onChange={() => onToggleCleanerItem(cat.id)}
                className="mt-1 rounded w-4 h-4 cursor-pointer"
              />
              <div className="flex-1 space-y-1">
                <div className="flex items-center justify-between">
                  <h3
                    className={`text-xs font-bold ${
                      isDarkMode ? "text-zinc-100" : "text-zinc-900"
                    }`}
                  >
                    {t(cat.titleKey)}
                  </h3>
                  {cleanerScannedSizesMb[cat.id] !== null &&
                    cleanerScannedSizesMb[cat.id] !== undefined && (
                      <span
                        className={`text-[11px] font-mono px-2 py-0.5 rounded border ${
                          isDarkMode
                            ? "text-zinc-300 bg-zinc-800/80 border-zinc-700/60"
                            : "text-zinc-700 bg-zinc-100 border-zinc-200"
                        }`}
                      >
                        {sizeLabel}
                      </span>
                    )}
                </div>
                <p className={`text-[11px] ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
                  {t(cat.descKey)}
                </p>
              </div>
            </label>
          );
        })}

        {/* Configurable X days unused files */}
        <div
          className={`p-4 rounded-xl border transition-colors duration-150 md:col-span-2 ${
            cleanerSelection.unused_files
              ? isDarkMode
                ? "bg-[#161623] border-zinc-700"
                : "bg-white border-zinc-300 shadow-xs"
              : isDarkMode
                ? "bg-[#14141d] border-zinc-800/80 opacity-80"
                : "bg-zinc-50 border-zinc-200 opacity-85"
          }`}
        >
          <div className="flex items-start gap-3.5">
            <input
              type="checkbox"
              checked={Boolean(cleanerSelection.unused_files)}
              onChange={() => onToggleCleanerItem("unused_files")}
              aria-label={t("cleaner.cat_unused_files")}
              className="mt-1 rounded w-4 h-4 cursor-pointer"
            />
            <div className="flex-1 space-y-3">
              <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-2">
                <div>
                  <h3
                    className={`text-xs font-bold ${
                      isDarkMode ? "text-zinc-100" : "text-zinc-900"
                    }`}
                  >
                    {t("cleaner.cat_unused_files")}
                  </h3>
                  <p
                    className={`text-[11px] mt-0.5 ${
                      isDarkMode ? "text-zinc-400" : "text-zinc-600"
                    }`}
                  >
                    {t("cleaner.cat_unused_files_desc")}
                  </p>
                </div>
                {cleanerScannedSizesMb.unused_files !== null &&
                  cleanerScannedSizesMb.unused_files !== undefined && (
                    <span
                      className={`text-[11px] font-mono px-2.5 py-0.5 rounded border self-start sm:self-auto ${
                        isDarkMode
                          ? "text-zinc-300 bg-zinc-800/80 border-zinc-700/60"
                          : "text-zinc-700 bg-zinc-100 border-zinc-200"
                      }`}
                    >
                      {formatScannedSize(cleanerScannedSizesMb.unused_files, EMPTY_SPEC_VALUE)}
                    </span>
                  )}
              </div>

              <div
                className={`p-3 rounded-lg border flex flex-col sm:flex-row sm:items-center justify-between gap-3 ${
                  isDarkMode
                    ? "bg-[#101018] border-zinc-800/90"
                    : "bg-zinc-50 border-zinc-200"
                }`}
              >
                <div className="flex items-center gap-2">
                  <span
                    className={`text-xs font-medium ${
                      isDarkMode ? "text-zinc-300" : "text-zinc-700"
                    }`}
                  >
                    {t("cleaner.days_config")}:
                  </span>
                  <input
                    type="number"
                    min={7}
                    max={120}
                    value={unusedDaysThreshold}
                    onChange={(e) =>
                      onChangeUnusedDays(Math.max(7, Math.min(120, Number(e.target.value) || 7)))
                    }
                    aria-label={t("cleaner.days_config")}
                    className={`w-16 border rounded px-2 py-0.5 text-xs font-mono text-center focus:outline-none focus:border-emerald-500 ${
                      isDarkMode
                        ? "bg-zinc-900 border-zinc-700 text-zinc-100"
                        : "bg-white border-zinc-300 text-zinc-900"
                    }`}
                  />
                  <span className="text-xs text-zinc-400 font-mono">
                    {t("cleaner.days_unit")}
                  </span>
                </div>

                <div className="flex items-center gap-3 flex-1 max-w-xs">
                  <span className="text-[10px] text-zinc-500 font-mono">7d</span>
                  <input
                    type="range"
                    min={7}
                    max={90}
                    step={1}
                    value={unusedDaysThreshold}
                    onChange={(e) => onChangeUnusedDays(Number(e.target.value))}
                    aria-label={t("cleaner.days_config")}
                    className="flex-1 accent-emerald-500 cursor-pointer h-1.5 bg-zinc-700 rounded-lg"
                  />
                  <span className="text-[10px] text-zinc-500 font-mono">90d</span>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
