import React from "react";
import {
  CheckCircle2,
  Coffee,
  ExternalLink,
  Home,
  Info,
  RefreshCw,
  Settings,
  Sliders,
  Zap,
} from "lucide-react";
import type { LucideIcon } from "lucide-react";
import type { AccentTheme, NavTabId } from "../../types/bitshift";
import type { UpdateCheckResult } from "../../services/githubUpdateService";

interface NavItemConfig {
  id: NavTabId;
  labelKey: string;
  icon: LucideIcon;
}

const MAIN_NAV_ITEMS: NavItemConfig[] = [
  { id: "overview", labelKey: "nav.overview", icon: Home },
  { id: "pcboost", labelKey: "nav.pcboost", icon: Zap },
  { id: "tweaks", labelKey: "nav.tweaks", icon: Sliders },
  { id: "settings", labelKey: "nav.settings", icon: Settings },
];

const ABOUT_NAV_ITEM: NavItemConfig = {
  id: "about",
  labelKey: "nav.about",
  icon: Info,
};

interface SidebarProps {
  activeNavId: NavTabId;
  isSearchActive: boolean;
  isDarkMode: boolean;
  activeTheme: AccentTheme;
  onSelectNav: (id: NavTabId) => void;
  updateState: UpdateCheckResult;
  onCheckUpdates: () => void;
  onOpenKofiModal: () => void;
  t: (key: string) => string;
}

export const Sidebar: React.FC<SidebarProps> = ({
  activeNavId,
  isSearchActive,
  isDarkMode,
  activeTheme,
  onSelectNav,
  updateState,
  onCheckUpdates,
  onOpenKofiModal,
  t,
}) => {
  const renderNavButton = ({ id, labelKey, icon: Icon }: NavItemConfig) => {
    const isActive = activeNavId === id && !isSearchActive;
    return (
      <button
        key={id}
        type="button"
        onClick={() => onSelectNav(id)}
        className={`w-full min-h-[44px] flex items-center justify-between px-3 py-2 rounded-lg text-xs font-medium transition-colors duration-200 ${
          isActive
            ? isDarkMode
              ? "bg-zinc-800/90 text-white shadow-xs"
              : "bg-zinc-200/80 text-zinc-900 shadow-xs"
            : isDarkMode
              ? "text-zinc-400 hover:text-zinc-200 hover:bg-zinc-800/40"
              : "text-zinc-600 hover:text-zinc-900 hover:bg-zinc-200/50"
        }`}
        style={{
          borderLeft: isActive
            ? `3px solid ${activeTheme.solid}`
            : "3px solid transparent",
        }}
      >
        <div className="flex items-center gap-2.5 min-w-0">
          <Icon
            className={`w-4 h-4 shrink-0 ${
              isActive
                ? isDarkMode
                  ? "text-white"
                  : "text-zinc-900"
                : "text-zinc-400"
            }`}
          />
          <span className="truncate">{t(labelKey)}</span>
        </div>
      </button>
    );
  };

  const isChecking = updateState.status === "checking";
  const hasUpdate = updateState.status === "update_available";
  const hasError = updateState.status === "error";

  const statusBadgeText = isChecking
    ? t("updates.checking")
    : hasUpdate
      ? t("updates.available")
      : hasError
        ? t("updates.error")
        : t("updates.up_to_date");

  return (
    <aside
      className={`w-64 border-r flex flex-col shrink-0 overflow-y-auto z-10 ${
        isDarkMode
          ? "bg-[#12121a] border-zinc-800/80"
          : "bg-[#fbfbfd] border-zinc-200"
      }`}
    >
      <nav
        aria-label="Main navigation"
        className="p-3 flex-1 flex flex-col justify-between gap-4"
      >
        <div className="space-y-1">
          {MAIN_NAV_ITEMS.map(renderNavButton)}
        </div>

        <div
          className={`pt-2 border-t space-y-1 ${
            isDarkMode ? "border-zinc-800/80" : "border-zinc-200"
          }`}
        >
          {/* Verificação de versão e estado do software */}
          <div className="rounded-lg">
            <button
              type="button"
              onClick={onCheckUpdates}
              disabled={isChecking}
              title={t("updates.tooltip")}
              aria-label={`${t("updates.check_btn")} - ${statusBadgeText}`}
              className={`w-full min-h-[44px] flex items-center justify-between gap-2 px-3 py-2 rounded-lg text-left transition-colors duration-200 disabled:opacity-75 ${
                isDarkMode
                  ? "text-zinc-300 hover:text-white hover:bg-zinc-800/40"
                  : "text-zinc-700 hover:text-zinc-900 hover:bg-zinc-200/50"
              }`}
              style={{ borderLeft: "3px solid transparent" }}
            >
              <div className="flex items-center gap-2.5 min-w-0">
                {!isChecking && !hasUpdate && !hasError ? (
                  <CheckCircle2 className="w-4 h-4 shrink-0 text-zinc-400" />
                ) : (
                  <RefreshCw
                    className={`w-4 h-4 shrink-0 text-zinc-400 ${
                      isChecking ? "motion-safe:animate-spin" : ""
                    }`}
                  />
                )}
                <div className="min-w-0">
                  <div className="text-xs font-medium truncate">
                    {t("updates.check_btn")}
                  </div>
                  <div className="text-[10px] font-mono text-zinc-500 truncate">
                    v{updateState.currentVersion}
                  </div>
                </div>
              </div>

              <span
                className={`text-[11px] font-semibold px-2 py-0.5 rounded shrink-0 ${
                  isDarkMode
                    ? "bg-zinc-800/90 text-zinc-200"
                    : "bg-zinc-200/80 text-zinc-800"
                }`}
              >
                {statusBadgeText}
              </span>
            </button>

            {hasUpdate && (
              <div className="px-3 pb-1.5 pt-1">
                <a
                  href={updateState.releaseUrl}
                  target="_blank"
                  rel="noopener noreferrer"
                  className="w-full min-h-[36px] inline-flex items-center justify-center gap-1.5 px-2.5 py-1.5 rounded-md text-[11px] font-semibold text-white transition-opacity hover:opacity-90"
                  style={{ backgroundColor: activeTheme.solid }}
                >
                  <span>
                    {t("updates.open_release")} (v{updateState.latestVersion})
                  </span>
                  <ExternalLink className="w-3 h-3" />
                </a>
              </div>
            )}
          </div>

          {/* Ko-fi abaixo do botão de verificação */}
          <button
            type="button"
            onClick={onOpenKofiModal}
            title={t("header.donate_tooltip")}
            className={`w-full min-h-[44px] flex items-center gap-2.5 px-3 py-2 rounded-lg text-xs font-medium transition-colors duration-200 ${
              isDarkMode
                ? "text-zinc-300 hover:text-white hover:bg-zinc-800/40"
                : "text-zinc-700 hover:text-zinc-900 hover:bg-zinc-200/50"
            }`}
            style={{ borderLeft: "3px solid transparent" }}
          >
            <Coffee className="w-4 h-4 shrink-0 text-[#FF5E5B]" />
            <span className="truncate">{t("header.donate_btn")}</span>
          </button>

          {/* Sobre & Suporte imediatamente abaixo */}
          {renderNavButton(ABOUT_NAV_ITEM)}
        </div>
      </nav>
    </aside>
  );
};

