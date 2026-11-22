import React from "react";
import {
  AlertTriangle,
  Check,
  CheckCircle2,
  ChevronRight,
  Copy,
  Download,
  FileCode,
  Play,
  RefreshCw,
  RotateCcw,
  Terminal,
  XCircle,
} from "lucide-react";
import { ToggleSwitch } from "../../components/ui/ToggleSwitch";
import { CATEGORY_META, SYSTEM_TWEAKS } from "../../data/tweaks";
import { classifyLogLine } from "../../utils/logStatus";
import type {
  AccentTheme,
  BatScriptMode,
  TweakCategory,
  TweaksPendingAction,
} from "../../types/bitshift";

interface TweaksViewProps {
  currentCategory: TweakCategory;
  onSelectCategory: (cat: TweakCategory) => void;
  scriptMode: BatScriptMode;
  onChangeScriptMode: (mode: BatScriptMode) => void;
  selectedTweakIds: Set<string>;
  onToggleTweak: (id: string) => void;
  generatedBatScript: string;
  generatedUndoBatScript: string;
  copiedScript: boolean;
  onRequestAction: (action: TweaksPendingAction) => void;
  isExecuting: boolean;
  execCompleted: boolean;
  lastExecMode: BatScriptMode;
  terminalLogs: string[];
  isDarkMode: boolean;
  activeTheme: AccentTheme;
  t: (key: string) => string;
}

export const TweaksView: React.FC<TweaksViewProps> = ({
  currentCategory,
  onSelectCategory,
  scriptMode,
  onChangeScriptMode,
  selectedTweakIds,
  onToggleTweak,
  generatedBatScript,
  generatedUndoBatScript,
  copiedScript,
  onRequestAction,
  isExecuting,
  execCompleted,
  lastExecMode,
  terminalLogs,
  isDarkMode,
  activeTheme,
  t,
}) => {
  const meta = CATEGORY_META[currentCategory];
  const IconComponent = meta.icon;
  const tweaksInCat = SYSTEM_TWEAKS.filter((tw) => tw.category === currentCategory);

  const isUndoMode = scriptMode === "undo";
  const activeScript = isUndoMode ? generatedUndoBatScript : generatedBatScript;
  const activeFileName = isUndoMode ? "bitshift_win11_undo.bat" : "bitshift_win11_debloat.bat";

  return (
    <div className="space-y-5">
      {/* Category Header Card */}
      <div
        className={`border rounded-xl p-4 flex flex-col md:flex-row md:items-center justify-between gap-4 ${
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
            <IconComponent className="w-5 h-5" />
          </div>
          <div className="space-y-0.5">
            <h1
              className={`text-base font-bold ${
                isDarkMode ? "text-zinc-100" : "text-zinc-900"
              }`}
            >
              {t(`cat.${currentCategory}.label`) || meta.label}
            </h1>
            <p
              className={`text-xs leading-relaxed max-w-2xl ${
                isDarkMode ? "text-zinc-400" : "text-zinc-600"
              }`}
            >
              {t(`cat.${currentCategory}.desc`) || meta.description}
            </p>
          </div>
        </div>

        {/* Local Action Buttons */}
        {currentCategory === "batch" ? (
          <div className="flex items-center gap-2 shrink-0 flex-wrap">
            <button
              type="button"
              onClick={() =>
                onRequestAction({
                  type: "download_bat",
                  scriptText: activeScript,
                  fileName: activeFileName,
                  mode: scriptMode,
                })
              }
              className={`flex items-center gap-1.5 px-3 min-h-[36px] rounded text-xs font-medium border transition-colors ${
                isDarkMode
                  ? "bg-zinc-800 hover:bg-zinc-700 text-zinc-200 border-zinc-700/80"
                  : "bg-zinc-100 hover:bg-zinc-200 text-zinc-800 border-zinc-300"
              }`}
            >
              <Download className="w-3.5 h-3.5" />
              <span>{t("bar.btn_download")}</span>
            </button>
            <button
              type="button"
              onClick={() =>
                onRequestAction({
                  type: "copy_script",
                  scriptText: activeScript,
                  fileName: activeFileName,
                  mode: scriptMode,
                })
              }
              className={`flex items-center gap-1.5 px-3 min-h-[36px] rounded text-xs font-medium border transition-colors ${
                isDarkMode
                  ? "bg-zinc-800/70 hover:bg-zinc-700/80 text-zinc-300 border-zinc-800"
                  : "bg-zinc-100 hover:bg-zinc-200 text-zinc-700 border-zinc-200"
              }`}
            >
              {copiedScript ? (
                <Check className="w-3.5 h-3.5 text-emerald-500" />
              ) : (
                <Copy className="w-3.5 h-3.5" />
              )}
              <span>{copiedScript ? t("common.copied") : t("common.copy")}</span>
            </button>
            {isUndoMode ? (
              <button
                type="button"
                onClick={() => onRequestAction({ type: "run_undo" })}
                disabled={isExecuting || selectedTweakIds.size === 0}
                className="flex items-center gap-1.5 px-4 min-h-[36px] rounded text-xs font-bold text-white bg-amber-600 hover:bg-amber-500 transition-all shadow-md disabled:opacity-45 disabled:cursor-not-allowed"
              >
                {isExecuting ? (
                  <RefreshCw className="w-3.5 h-3.5 animate-spin" />
                ) : (
                  <RotateCcw className="w-3.5 h-3.5" />
                )}
                <span>{isExecuting ? t("tweaks.btn_reverting") : t("tweaks.btn_run_undo")}</span>
              </button>
            ) : (
              <button
                type="button"
                onClick={() => onRequestAction({ type: "run_apply" })}
                disabled={isExecuting || selectedTweakIds.size === 0}
                className="flex items-center gap-1.5 px-4 min-h-[36px] rounded text-xs font-bold text-white transition-all shadow-md disabled:opacity-45 disabled:cursor-not-allowed"
                style={{ backgroundColor: activeTheme.solid }}
              >
                {isExecuting ? (
                  <RefreshCw className="w-3.5 h-3.5 animate-spin" />
                ) : (
                  <Play className="w-3.5 h-3.5 fill-current" />
                )}
                <span>
                  {isExecuting ? t("tweaks.btn_applying") : t("tweaks.btn_run_windows")}
                </span>
              </button>
            )}
          </div>
        ) : (
          <div className="flex items-center gap-2 shrink-0 flex-wrap">
            <button
              type="button"
              onClick={() =>
                onRequestAction({ type: "recommend_category", category: currentCategory })
              }
              className={`px-2.5 min-h-[34px] text-xs font-medium rounded border transition-colors ${
                isDarkMode
                  ? "bg-zinc-800 hover:bg-zinc-700 text-zinc-200 border-zinc-700/60"
                  : "bg-zinc-100 hover:bg-zinc-200 text-zinc-800 border-zinc-300"
              }`}
            >
              {t("tweaks.btn_recommended")}
            </button>
            <button
              type="button"
              onClick={() =>
                onRequestAction({ type: "select_all_category", category: currentCategory })
              }
              className={`px-2.5 min-h-[34px] text-xs font-medium rounded border transition-colors ${
                isDarkMode
                  ? "bg-zinc-800/60 hover:bg-zinc-700 text-zinc-300 border-zinc-800"
                  : "bg-zinc-100 hover:bg-zinc-200 text-zinc-700 border-zinc-200"
              }`}
            >
              {t("tweaks.btn_select_all")}
            </button>
            <button
              type="button"
              disabled={selectedTweakIds.size === 0}
              onClick={() => onRequestAction({ type: "clear_all" })}
              className={`px-2.5 min-h-[34px] text-xs font-medium rounded border transition-colors disabled:opacity-45 disabled:cursor-not-allowed ${
                isDarkMode
                  ? "bg-zinc-900 hover:bg-zinc-800 text-zinc-400 hover:text-zinc-200 border-zinc-800 disabled:hover:bg-zinc-900 disabled:hover:text-zinc-400"
                  : "bg-white hover:bg-zinc-100 text-zinc-600 hover:text-zinc-900 border-zinc-200 disabled:hover:bg-white disabled:hover:text-zinc-600"
              }`}
            >
              {t("tweaks.btn_clear")}
            </button>
            <button
              type="button"
              onClick={() => onRequestAction({ type: "open_undo" })}
              className={`flex items-center gap-1.5 px-2.5 min-h-[34px] text-xs font-medium rounded border transition-colors ${
                isDarkMode
                  ? "bg-amber-950/30 hover:bg-amber-900/40 text-amber-300 border-amber-800/60"
                  : "bg-amber-50 hover:bg-amber-100 text-amber-800 border-amber-300"
              }`}
            >
              <RotateCcw className="w-3.5 h-3.5" />
              <span>{t("tweaks.btn_undo_bat")}</span>
            </button>
          </div>
        )}
      </div>

      {/* Category Subtabs (wrapped cleanly without horizontal clipping) */}
      <div className="flex flex-wrap items-center gap-2">
        {(Object.keys(CATEGORY_META) as TweakCategory[]).map((catKey) => {
          const isCatActive = currentCategory === catKey;
          const catM = CATEGORY_META[catKey];
          const CatIcon = catM.icon;
          return (
            <button
              key={catKey}
              type="button"
              onClick={() => onSelectCategory(catKey)}
              className={`flex items-center gap-2 px-3 py-2 rounded-lg text-xs font-medium transition-colors border ${
                isCatActive
                  ? isDarkMode
                    ? "bg-zinc-800 text-white border-zinc-600 shadow-xs"
                    : "bg-white text-zinc-900 border-zinc-300 shadow-xs"
                  : isDarkMode
                    ? "bg-[#14141c] text-zinc-400 hover:text-zinc-200 hover:bg-zinc-800/60 border-zinc-800/80"
                    : "bg-zinc-100/70 text-zinc-600 hover:text-zinc-900 hover:bg-white border-zinc-200"
              }`}
              style={{
                borderBottom: isCatActive ? `2px solid ${activeTheme.solid}` : undefined,
              }}
            >
              <CatIcon
                className={`w-3.5 h-3.5 shrink-0 ${
                  isCatActive
                    ? isDarkMode
                      ? "text-white"
                      : "text-zinc-900"
                    : "text-zinc-400"
                }`}
              />
              <span>{t(`cat.${catKey}.label`) || catM.label}</span>
            </button>
          );
        })}
      </div>

      {/* Content: Batch Scripts or Tweak Rows */}
      {currentCategory === "batch" ? (
        <div className="space-y-4">
          {(isExecuting || execCompleted || terminalLogs.length > 0) && (
            <div className="bg-[#0b0b10] border border-zinc-800 rounded-xl p-4 space-y-2.5">
              <div className="flex items-center justify-between text-xs text-zinc-400 pb-2 border-b border-zinc-800/60 font-mono">
                <span className="flex items-center gap-2">
                  <Terminal className="w-4 h-4 text-zinc-400" />
                  {t("tweaks.terminal_title")}
                </span>
                {execCompleted && (
                  <span className="text-zinc-200 flex items-center gap-1 font-sans font-semibold">
                    <CheckCircle2 className="w-4 h-4 text-emerald-400" />{" "}
                    {lastExecMode === "undo"
                      ? t("tweaks.terminal_undo_done")
                      : t("tweaks.terminal_done")}
                  </span>
                )}
              </div>
              <div className="font-mono text-xs text-zinc-300 space-y-1.5 max-h-56 overflow-y-auto">
                {terminalLogs.map((log, idx) => {
                  const status = classifyLogLine(log);
                  return (
                    <div key={idx} className="flex items-start gap-2 leading-relaxed">
                      {status === "success" ? (
                        <CheckCircle2
                          className="w-3.5 h-3.5 text-emerald-400 shrink-0 mt-0.5"
                          aria-hidden="true"
                        />
                      ) : status === "warning" ? (
                        <AlertTriangle
                          className="w-3.5 h-3.5 text-amber-400 shrink-0 mt-0.5"
                          aria-hidden="true"
                        />
                      ) : status === "error" ? (
                        <XCircle
                          className="w-3.5 h-3.5 text-rose-400 shrink-0 mt-0.5"
                          aria-hidden="true"
                        />
                      ) : (
                        <ChevronRight
                          className="w-3.5 h-3.5 text-zinc-500 shrink-0 mt-0.5"
                          aria-hidden="true"
                        />
                      )}
                      <span
                        className={
                          status === "success"
                            ? "text-emerald-300 font-medium"
                            : status === "warning"
                              ? "text-amber-300"
                              : status === "error"
                                ? "text-rose-300 font-medium"
                                : "text-zinc-300"
                        }
                      >
                        {log}
                      </span>
                    </div>
                  );
                })}
              </div>
            </div>
          )}

          {isUndoMode && (
            <div
              className={`border rounded-xl px-4 py-3 flex items-center gap-3 text-xs ${
                isDarkMode
                  ? "bg-amber-950/25 border-amber-800/50 text-amber-200"
                  : "bg-amber-50 border-amber-200 text-amber-900"
              }`}
            >
              <RotateCcw className="w-4 h-4 text-amber-400 shrink-0" />
              <span>{t("tweaks.undo_banner_hint")}</span>
            </div>
          )}

          <div
            className={`border rounded-xl overflow-hidden ${
              isDarkMode ? "bg-[#12121a] border-zinc-800" : "bg-white border-zinc-200"
            }`}
          >
            <div
              className={`px-4 py-2 border-b flex flex-wrap items-center justify-between gap-2 text-xs ${
                isDarkMode
                  ? "bg-[#181824] border-zinc-800 text-zinc-400"
                  : "bg-zinc-100 border-zinc-200 text-zinc-600"
              }`}
            >
              <div className="flex items-center gap-2 font-mono">
                <FileCode className="w-4 h-4 text-zinc-400" />
                <span>{activeFileName}</span>
                <span className="text-zinc-500">
                  ({activeScript.split("\n").length} {t("tweaks.lines_unit")})
                </span>
              </div>

              <div
                className={`flex items-center gap-1 p-0.5 rounded-lg border ${
                  isDarkMode ? "bg-zinc-900 border-zinc-800" : "bg-white border-zinc-300"
                }`}
              >
                <button
                  type="button"
                  onClick={() => onChangeScriptMode("apply")}
                  className={`px-2.5 py-1 rounded-md text-[11px] font-medium transition-colors ${
                    !isUndoMode
                      ? "text-white shadow-xs"
                      : isDarkMode
                        ? "text-zinc-400 hover:text-zinc-200"
                        : "text-zinc-600 hover:text-zinc-900"
                  }`}
                  style={!isUndoMode ? { backgroundColor: activeTheme.solid } : undefined}
                >
                  {t("tweaks.mode_apply")}
                </button>
                <button
                  type="button"
                  onClick={() => onChangeScriptMode("undo")}
                  className={`flex items-center gap-1 px-2.5 py-1 rounded-md text-[11px] font-medium transition-colors ${
                    isUndoMode
                      ? "bg-amber-600 text-white shadow-xs"
                      : isDarkMode
                        ? "text-zinc-400 hover:text-zinc-200"
                        : "text-zinc-600 hover:text-zinc-900"
                  }`}
                >
                  <RotateCcw className="w-3 h-3" />
                  <span>{t("tweaks.mode_undo")}</span>
                </button>
              </div>
            </div>
            <pre className="p-4 text-xs font-mono text-zinc-300 overflow-x-auto max-h-[400px] leading-relaxed bg-[#0c0c12]">
              {activeScript}
            </pre>
          </div>
        </div>
      ) : (
        <div className="space-y-2.5">
          {tweaksInCat.map((tweak) => {
            const isChecked = selectedTweakIds.has(tweak.id);
            const title = t(`${tweak.key}.title`) || tweak.title;
            const desc = t(`${tweak.key}.desc`) || tweak.desc;

            return (
              <div
                key={tweak.id}
                onClick={() => onToggleTweak(tweak.id)}
                className={`border rounded-xl p-4 flex items-center justify-between gap-4 transition-colors duration-150 cursor-pointer ${
                  isChecked
                    ? isDarkMode
                      ? "border-zinc-700 bg-[#171724]"
                      : "border-zinc-300 bg-white shadow-xs"
                    : isDarkMode
                      ? "bg-[#14141c] border-zinc-800/80 hover:border-zinc-700/80"
                      : "bg-zinc-50 border-zinc-200 hover:border-zinc-300"
                }`}
              >
                <div className="space-y-1 min-w-0 flex-1">
                  <span
                    className={`text-xs font-semibold leading-snug block ${
                      isDarkMode ? "text-zinc-200" : "text-zinc-900"
                    }`}
                  >
                    {title}
                  </span>
                  <p
                    className={`text-xs leading-normal ${
                      isDarkMode ? "text-zinc-400" : "text-zinc-600"
                    }`}
                  >
                    {desc}
                  </p>
                </div>

                <ToggleSwitch
                  checked={isChecked}
                  onToggle={() => onToggleTweak(tweak.id)}
                  accentColor={activeTheme.solid}
                  isDarkMode={isDarkMode}
                  label={title}
                  stopPropagation
                />
              </div>
            );
          })}
        </div>
      )}
    </div>
  );
};
