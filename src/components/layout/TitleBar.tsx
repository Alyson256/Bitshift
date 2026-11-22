import React from "react";
import { Minus, Moon, Palette, Search, Shield, Square, Sun, X } from "lucide-react";
import type { Language } from "../../i18n/types";
import type { AccentTheme } from "../../types/bitshift";

interface TitleBarProps {
  language: Language;
  onChangeLanguage: (lang: Language) => void;
  isDarkMode: boolean;
  onToggleDarkMode: () => void;
  isAdminMode: boolean;
  onOpenUacModal: () => void;
  onOpenColorModal: () => void;
  onMinimize: () => void;
  onClose: () => void;
  searchQuery: string;
  onChangeSearch: (q: string) => void;
  activeTheme: AccentTheme;
  t: (key: string) => string;
}

export const TitleBar: React.FC<TitleBarProps> = ({
  language,
  onChangeLanguage,
  isDarkMode,
  onToggleDarkMode,
  isAdminMode,
  onOpenUacModal,
  onOpenColorModal,
  onMinimize,
  onClose,
  searchQuery,
  onChangeSearch,
  activeTheme,
  t,
}) => {
  return (
    <header
      className={`h-10 border-b flex items-center justify-between sm:grid sm:grid-cols-[1fr_auto_1fr] sm:gap-3 px-3 text-xs tracking-wide shrink-0 z-20 ${
        isDarkMode ? "bg-[#121218] border-zinc-800/80" : "bg-white border-zinc-200"
      }`}
    >
      {/* Left: Window Glyph & App Title */}
      <div className="flex items-center gap-2.5 justify-self-start min-w-0">
        <div
          className="w-5 h-5 rounded flex items-center justify-center font-bold text-white text-[11px] shadow-sm transition-colors shrink-0"
          style={{ backgroundColor: activeTheme.solid }}
        >
          B
        </div>
        <span
          className={`font-semibold tracking-normal text-xs truncate ${
            isDarkMode ? "text-zinc-200" : "text-zinc-800"
          }`}
        >
          {t("app.title")}
        </span>
      </div>

      {/* Center: Search Box */}
      <div className="relative w-48 md:w-64 lg:w-72 max-w-sm hidden sm:block justify-self-center">
        <Search className="w-3.5 h-3.5 absolute left-2.5 top-1/2 -translate-y-1/2 text-zinc-500" />
        <input
          type="text"
          value={searchQuery}
          onChange={(e) => onChangeSearch(e.target.value)}
          placeholder={t("nav.search_placeholder")}
          aria-label={t("nav.search_placeholder")}
          className={`w-full border rounded-md pl-8 pr-7 py-1 text-xs focus:outline-none transition-colors ${
            isDarkMode
              ? "bg-[#181822] border-zinc-700/60 text-zinc-200 placeholder:text-zinc-500 focus:border-zinc-500"
              : "bg-zinc-50 border-zinc-300 text-zinc-800 placeholder:text-zinc-400 focus:border-zinc-400"
          }`}
        />
        {searchQuery && (
          <button
            type="button"
            onClick={() => onChangeSearch("")}
            aria-label={t("search.clear_btn")}
            className="absolute right-2 top-1/2 -translate-y-1/2 text-zinc-500 hover:text-zinc-300"
          >
            <X className="w-3 h-3" />
          </button>
        )}
      </div>

      {/* Right: Controls & Window Captions */}
      <div className="flex items-center gap-1.5 justify-self-end">
        {/* Language Selector */}
        <div
          className={`flex items-center border rounded p-0.5 text-xs font-mono shrink-0 ${
            isDarkMode ? "bg-zinc-900 border-zinc-800" : "bg-zinc-100 border-zinc-300"
          }`}
        >
          <button
            type="button"
            onClick={() => onChangeLanguage("pt")}
            className={`px-2 py-0.5 rounded text-[10px] font-semibold transition-colors ${
              language === "pt"
                ? isDarkMode
                  ? "bg-zinc-700 text-white"
                  : "bg-zinc-800 text-white"
                : isDarkMode
                  ? "text-zinc-400 hover:text-zinc-200"
                  : "text-zinc-600 hover:text-zinc-900"
            }`}
            title={t("header.lang_pt_title")}
          >
            PT
          </button>
          <button
            type="button"
            onClick={() => onChangeLanguage("en")}
            className={`px-2 py-0.5 rounded text-[10px] font-semibold transition-colors ${
              language === "en"
                ? isDarkMode
                  ? "bg-zinc-700 text-white"
                  : "bg-zinc-800 text-white"
                : isDarkMode
                  ? "text-zinc-400 hover:text-zinc-200"
                  : "text-zinc-600 hover:text-zinc-900"
            }`}
            title={t("header.lang_en_title")}
          >
            EN
          </button>
        </div>

        {/* Theme Mode Toggle */}
        <button
          type="button"
          onClick={onToggleDarkMode}
          className={`p-1 rounded border transition-colors flex items-center justify-center shrink-0 ${
            isDarkMode
              ? "bg-zinc-900 border-zinc-800 hover:bg-zinc-800 text-zinc-300 hover:text-white"
              : "bg-zinc-100 border-zinc-300 hover:bg-zinc-200 text-zinc-700 hover:text-zinc-900"
          }`}
          title={isDarkMode ? t("overview.theme_light") : t("overview.theme_dark")}
          aria-label={isDarkMode ? t("overview.theme_light") : t("overview.theme_dark")}
        >
          {isDarkMode ? (
            <Sun className="w-3.5 h-3.5 text-amber-300" />
          ) : (
            <Moon className="w-3.5 h-3.5 text-zinc-700" />
          )}
        </button>

        {/* Color Accent Picker */}
        <button
          type="button"
          onClick={onOpenColorModal}
          className={`p-1.5 rounded transition-colors ${
            isDarkMode
              ? "hover:bg-zinc-800 text-zinc-400 hover:text-zinc-200"
              : "hover:bg-zinc-100 text-zinc-600 hover:text-zinc-900"
          }`}
          title={t("header.accent_tooltip")}
          aria-label={t("header.accent_tooltip")}
        >
          <Palette className="w-3.5 h-3.5" />
        </button>

        {/* Admin Mode Status Chip */}
        <button
          type="button"
          onClick={onOpenUacModal}
          className={`flex items-center gap-1.5 px-2 py-1 rounded border transition-colors text-[11px] ${
            isDarkMode
              ? "border-zinc-700/60 bg-zinc-800/60 text-zinc-300 hover:text-white"
              : "border-zinc-300 bg-zinc-100 text-zinc-700 hover:text-zinc-900"
          }`}
          title={t("header.uac_tooltip")}
        >
          <Shield className="w-3 h-3 text-zinc-400" />
          <span className="hidden lg:inline">
            {isAdminMode ? t("header.admin_active") : t("header.safe_mode")}
          </span>
        </button>

        <div
          className={`w-[1px] h-4 ml-4 mr-3 ${isDarkMode ? "bg-zinc-800" : "bg-zinc-200"}`}
        />

        {/* Window Caption Buttons */}
        <div className="flex items-center gap-1">
          <button
            type="button"
            onClick={onMinimize}
            title={t("header.win_minimize")}
            aria-label={t("header.win_minimize")}
            className={`w-7 h-7 flex items-center justify-center rounded transition-colors ${
              isDarkMode
                ? "hover:bg-zinc-800 text-zinc-400 hover:text-zinc-200"
                : "hover:bg-zinc-100 text-zinc-500 hover:text-zinc-900"
            }`}
          >
            <Minus className="w-3.5 h-3.5" />
          </button>
          <button
            type="button"
            title={t("header.win_maximize")}
            aria-label={t("header.win_maximize")}
            className={`w-7 h-7 flex items-center justify-center rounded ${
              isDarkMode
                ? "hover:bg-zinc-800 text-zinc-400 hover:text-zinc-200"
                : "hover:bg-zinc-100 text-zinc-500 hover:text-zinc-900"
            }`}
          >
            <Square className="w-3 h-3" />
          </button>
          <button
            type="button"
            onClick={onClose}
            title={t("header.win_close")}
            aria-label={t("header.win_close")}
            className="w-7 h-7 flex items-center justify-center hover:bg-red-600 text-zinc-400 hover:text-white rounded transition-colors"
          >
            <X className="w-3.5 h-3.5" />
          </button>
        </div>
      </div>
    </header>
  );
};
