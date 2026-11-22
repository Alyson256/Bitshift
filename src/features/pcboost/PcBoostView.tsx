import React from "react";
import { HardDrive, Trash2, Zap } from "lucide-react";
import type {
  AccentTheme,
  PcBoostModeId,
  PcBoostSubTab,
  Win32RamSnapshot,
} from "../../types/bitshift";
import { PcBoostTweaksTab } from "./PcBoostTweaksTab";
import { PcBoostCleanerTab } from "./PcBoostCleanerTab";
import { PcBoostRamTab } from "./PcBoostRamTab";

interface PcBoostViewProps {
  isDarkMode: boolean;
  activeTheme: AccentTheme;
  subTab: PcBoostSubTab;
  onChangeSubTab: (tab: PcBoostSubTab) => void;
  activeMode: PcBoostModeId;
  modeResult: { mode: PcBoostModeId; timestamp: string } | null;
  onDismissModeResult: () => void;
  onSelectMode: (mode: PcBoostModeId) => void;
  cleanerSelection: Record<string, boolean>;
  onToggleCleanerItem: (id: string) => void;
  unusedDaysThreshold: number;
  onChangeUnusedDays: (days: number) => void;
  cleanerScannedSizesMb: Record<string, number | null>;
  isCleaningSystem: boolean;
  systemCleanResult: { timestamp: string } | null;
  onDismissSystemCleanResult: () => void;
  onCleanSystem: () => void;
  ramSnapshot: Win32RamSnapshot;
  isCleaningRam: boolean;
  ramCleanResult: { timestamp: string } | null;
  onDismissRamCleanResult: () => void;
  onCleanRam: () => void;
  t: (key: string) => string;
}

export const PcBoostView: React.FC<PcBoostViewProps> = ({
  isDarkMode,
  activeTheme,
  subTab,
  onChangeSubTab,
  activeMode,
  modeResult,
  onDismissModeResult,
  onSelectMode,
  cleanerSelection,
  onToggleCleanerItem,
  unusedDaysThreshold,
  onChangeUnusedDays,
  cleanerScannedSizesMb,
  isCleaningSystem,
  systemCleanResult,
  onDismissSystemCleanResult,
  onCleanSystem,
  ramSnapshot,
  isCleaningRam,
  ramCleanResult,
  onDismissRamCleanResult,
  onCleanRam,
  t,
}) => {
  const cardSurface = isDarkMode
    ? "bg-[#14141d] border-zinc-800 text-zinc-100"
    : "bg-white border-zinc-200 text-zinc-900 shadow-xs";

  return (
    <div className="space-y-6">
      {/* Header + Sub-tabs */}
      <div className={`border rounded-xl p-5 space-y-4 ${cardSurface}`}>
        <div>
          <h1
            className={`text-base font-bold flex items-center gap-2 ${
              isDarkMode ? "text-zinc-100" : "text-zinc-900"
            }`}
          >
            <Zap className="w-4 h-4 text-zinc-400" />
            {t("nav.pcboost")}
          </h1>
          <p className={`text-xs mt-0.5 ${isDarkMode ? "text-zinc-400" : "text-zinc-500"}`}>
            {t("pcboost.subtitle")}
          </p>
        </div>

        <div
          className={`flex flex-wrap items-center gap-2 border-b pb-2 ${
            isDarkMode ? "border-zinc-800/80" : "border-zinc-200"
          }`}
        >
          {(
            [
              { id: "tweaks", labelKey: "pcboost.tab_tweaks", Icon: Zap },
              { id: "cleaner", labelKey: "pcboost.tab_cleaner", Icon: Trash2 },
              { id: "ram", labelKey: "pcboost.tab_ram", Icon: HardDrive },
            ] as const
          ).map(({ id, labelKey, Icon }) => {
            const active = subTab === id;
            return (
              <button
                key={id}
                type="button"
                onClick={() => onChangeSubTab(id)}
                className={`px-4 py-2 rounded-lg text-xs font-semibold transition-colors duration-150 shrink-0 flex items-center gap-1.5 ${
                  active
                    ? isDarkMode
                      ? "bg-zinc-800/90 text-white shadow-xs border border-zinc-700/80"
                      : "bg-zinc-100 text-zinc-900 shadow-xs border border-zinc-300"
                    : isDarkMode
                      ? "text-zinc-400 hover:text-zinc-200 hover:bg-zinc-800/40"
                      : "text-zinc-600 hover:text-zinc-900 hover:bg-zinc-100"
                }`}
                style={{
                  borderBottom: active ? `2px solid ${activeTheme.solid}` : undefined,
                }}
              >
                <Icon className="w-3.5 h-3.5" />
                <span>{t(labelKey)}</span>
              </button>
            );
          })}
        </div>
      </div>

      {subTab === "tweaks" && (
        <PcBoostTweaksTab
          isDarkMode={isDarkMode}
          activeTheme={activeTheme}
          cardSurface={cardSurface}
          activeMode={activeMode}
          modeResult={modeResult}
          onDismissModeResult={onDismissModeResult}
          onSelectMode={onSelectMode}
          t={t}
        />
      )}

      {subTab === "cleaner" && (
        <PcBoostCleanerTab
          isDarkMode={isDarkMode}
          activeTheme={activeTheme}
          cardSurface={cardSurface}
          cleanerSelection={cleanerSelection}
          onToggleCleanerItem={onToggleCleanerItem}
          unusedDaysThreshold={unusedDaysThreshold}
          onChangeUnusedDays={onChangeUnusedDays}
          cleanerScannedSizesMb={cleanerScannedSizesMb}
          isCleaningSystem={isCleaningSystem}
          systemCleanResult={systemCleanResult}
          onDismissSystemCleanResult={onDismissSystemCleanResult}
          onCleanSystem={onCleanSystem}
          t={t}
        />
      )}

      {subTab === "ram" && (
        <PcBoostRamTab
          isDarkMode={isDarkMode}
          activeTheme={activeTheme}
          cardSurface={cardSurface}
          ramSnapshot={ramSnapshot}
          isCleaningRam={isCleaningRam}
          ramCleanResult={ramCleanResult}
          onDismissRamCleanResult={onDismissRamCleanResult}
          onCleanRam={onCleanRam}
          t={t}
        />
      )}
    </div>
  );
};
