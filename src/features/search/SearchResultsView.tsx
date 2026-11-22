import React from "react";
import { ToggleSwitch } from "../../components/ui/ToggleSwitch";
import { CATEGORY_META } from "../../data/tweaks";
import type { AccentTheme, SystemTweak } from "../../types/bitshift";

interface SearchResultsViewProps {
  searchQuery: string;
  results: SystemTweak[];
  selectedTweakIds: Set<string>;
  onToggleTweak: (id: string) => void;
  onClearSearch: () => void;
  isDarkMode: boolean;
  activeTheme: AccentTheme;
  t: (key: string) => string;
}

export const SearchResultsView: React.FC<SearchResultsViewProps> = ({
  searchQuery,
  results,
  selectedTweakIds,
  onToggleTweak,
  onClearSearch,
  isDarkMode,
  activeTheme,
  t,
}) => {
  return (
    <div className="space-y-4">
      <div
        className={`flex items-center justify-between pb-2 border-b ${
          isDarkMode ? "border-zinc-800" : "border-zinc-200"
        }`}
      >
        <div>
          <h2
            className={`text-sm font-semibold ${
              isDarkMode ? "text-zinc-100" : "text-zinc-900"
            }`}
          >
            {t("search.title_prefix")} "{searchQuery}"
          </h2>
          <p className={`text-xs ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
            {results.length}{" "}
            {results.length === 1 ? t("search.found_singular") : t("search.found_plural")}
          </p>
        </div>
        <button
          type="button"
          onClick={onClearSearch}
          className={`px-2.5 py-1 text-xs rounded transition-colors ${
            isDarkMode
              ? "text-zinc-400 hover:text-zinc-200 bg-zinc-800"
              : "text-zinc-700 hover:text-zinc-900 bg-zinc-200"
          }`}
        >
          {t("search.clear_btn")}
        </button>
      </div>

      {results.length === 0 ? (
        <div className="py-12 text-center text-zinc-500 text-xs">{t("search.empty")}</div>
      ) : (
        <div className="space-y-2">
          {results.map((tweak) => {
            const isChecked = selectedTweakIds.has(tweak.id);
            const title = t(`${tweak.key}.title`) || tweak.title;
            const desc = t(`${tweak.key}.desc`) || tweak.desc;

            return (
              <div
                key={tweak.id}
                onClick={() => onToggleTweak(tweak.id)}
                className={`border rounded-xl p-3.5 flex items-center justify-between gap-4 transition-colors duration-150 cursor-pointer ${
                  isDarkMode
                    ? "bg-[#161622] border-zinc-800/90 hover:border-zinc-700"
                    : "bg-white border-zinc-200 hover:border-zinc-300 shadow-xs"
                }`}
              >
                <div className="space-y-0.5 min-w-0">
                  <div className="flex items-center gap-2 flex-wrap">
                    <span
                      className={`text-xs font-semibold ${
                        isDarkMode ? "text-zinc-200" : "text-zinc-900"
                      }`}
                    >
                      {title}
                    </span>
                    <span
                      className={`text-[10px] px-1.5 py-0.2 rounded font-mono ${
                        isDarkMode
                          ? "bg-zinc-800 text-zinc-400"
                          : "bg-zinc-100 text-zinc-600"
                      }`}
                    >
                      {t(`cat.${tweak.category}.label`) ||
                        CATEGORY_META[tweak.category].label}
                    </span>
                  </div>
                  <p
                    className={`text-[11px] ${
                      isDarkMode ? "text-zinc-400" : "text-zinc-600"
                    }`}
                  >
                    {desc}
                  </p>
                </div>

                <ToggleSwitch
                  size="sm"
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
