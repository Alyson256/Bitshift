import React from "react";
import type { AccentTheme } from "../../types/bitshift";

interface BottomSummaryBarProps {
  totalActiveCount: number;
  selectedTweaksCount: number;
  isExecuting: boolean;
  isDarkMode: boolean;
  activeTheme: AccentTheme;
  onViewBatch: () => void;
  onDownloadBat: () => void;
  onRunOptimization: () => void;
  t: (key: string) => string;
}

export const BottomSummaryBar: React.FC<BottomSummaryBarProps> = ({
  totalActiveCount,
  selectedTweaksCount,
  isExecuting,
  isDarkMode,
  activeTheme,
  onViewBatch,
  onDownloadBat,
  onRunOptimization,
  t,
}) => {
  return (
    <div
      className={`border-t px-6 py-2.5 flex flex-wrap items-center justify-between gap-3 shrink-0 ${
        isDarkMode
          ? "bg-[#12121a] border-zinc-800"
          : "bg-white border-zinc-200"
      }`}
    >
      <div className="flex items-center gap-3 text-xs">
        <span className={isDarkMode ? "text-zinc-400" : "text-zinc-600"}>
          {t("bar.total_active")}{" "}
          <strong className={isDarkMode ? "text-zinc-200" : "text-zinc-900"}>
            {totalActiveCount}
          </strong>{" "}
          {t("bar.items_selected")}
        </span>
        <span className="text-zinc-500">·</span>
        <span className="text-zinc-500 text-[11px]">
          {selectedTweaksCount} {t("bar.system_tweaks_count")}
        </span>
      </div>

      <div className="flex items-center gap-2">
        <button
          type="button"
          onClick={onViewBatch}
          className={`px-3 py-1.5 rounded-lg text-xs font-medium transition-colors ${
            isDarkMode
              ? "text-zinc-300 hover:text-white bg-zinc-800 hover:bg-zinc-700"
              : "text-zinc-700 hover:text-zinc-900 bg-zinc-100 hover:bg-zinc-200"
          }`}
        >
          {t("bar.btn_view_bat")}
        </button>
        <button
          type="button"
          onClick={onDownloadBat}
          className={`px-3 py-1.5 rounded-lg text-xs font-medium transition-colors ${
            isDarkMode
              ? "text-zinc-300 hover:text-white bg-zinc-800 hover:bg-zinc-700"
              : "text-zinc-700 hover:text-zinc-900 bg-zinc-100 hover:bg-zinc-200"
          }`}
        >
          {t("bar.btn_download")}
        </button>
        <button
          type="button"
          onClick={onRunOptimization}
          disabled={isExecuting || selectedTweaksCount === 0}
          className="px-4 py-1.5 rounded-lg text-xs font-bold text-white shadow-sm transition-all disabled:opacity-45 disabled:cursor-not-allowed"
          style={{ backgroundColor: activeTheme.solid }}
        >
          {isExecuting ? t("tweaks.btn_applying") : t("bar.btn_run")}
        </button>
      </div>
    </div>
  );
};
