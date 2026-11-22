import React, { useEffect, useRef, useState } from "react";
import { AppWindow, CheckCircle2, Cpu, LogOut, RotateCcw } from "lucide-react";
import type { AccentTheme } from "../../types/bitshift";

interface SystemTrayOverlayProps {
  windowState: "normal" | "minimized_tray" | "minimized_taskbar" | "exited";
  showBalloon: boolean;
  trayToastMessage: string | null;
  isCleaningRam: boolean;
  isDarkMode: boolean;
  activeTheme: AccentTheme;
  onDismissBalloon: () => void;
  onRestore: () => void;
  onCleanRam: () => void;
  onExit: () => void;
  onReopenFromExit: () => void;
  t: (key: string) => string;
}

export const SystemTrayOverlay: React.FC<SystemTrayOverlayProps> = ({
  windowState,
  showBalloon,
  trayToastMessage,
  isCleaningRam,
  isDarkMode,
  activeTheme,
  onDismissBalloon,
  onRestore,
  onCleanRam,
  onExit,
  onReopenFromExit,
  t,
}) => {
  const [isContextMenuOpen, setIsContextMenuOpen] = useState(false);
  const menuContainerRef = useRef<HTMLDivElement | null>(null);

  useEffect(() => {
    if (windowState !== "minimized_tray") {
      setIsContextMenuOpen(false);
      return;
    }

    const handleOutsideClick = (event: MouseEvent) => {
      if (
        menuContainerRef.current &&
        !menuContainerRef.current.contains(event.target as Node)
      ) {
        setIsContextMenuOpen(false);
      }
    };

    const handleEscape = (event: KeyboardEvent) => {
      if (event.key === "Escape") {
        setIsContextMenuOpen(false);
      }
    };

    document.addEventListener("mousedown", handleOutsideClick);
    document.addEventListener("keydown", handleEscape);
    return () => {
      document.removeEventListener("mousedown", handleOutsideClick);
      document.removeEventListener("keydown", handleEscape);
    };
  }, [windowState]);

  if (windowState === "normal") {
    return null;
  }

  if (windowState === "exited") {
    return (
      <div className="flex-1 flex items-center justify-center p-6">
        <div
          className={`max-w-md w-full border rounded-2xl p-6 text-center space-y-4 ${
            isDarkMode ? "bg-[#14141d] border-zinc-800" : "bg-white border-zinc-200 shadow-sm"
          }`}
        >
          <div
            className="w-12 h-12 rounded-xl mx-auto flex items-center justify-center font-bold text-white text-lg shadow-sm"
            style={{ backgroundColor: activeTheme.solid }}
          >
            B
          </div>
          <div className="space-y-1">
            <h2
              className={`text-base font-bold ${
                isDarkMode ? "text-zinc-100" : "text-zinc-900"
              }`}
            >
              {t("tray.exited_title")}
            </h2>
            <p className={`text-xs ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
              {t("tray.exited_desc")}
            </p>
          </div>
          <button
            type="button"
            onClick={onReopenFromExit}
            className="inline-flex items-center justify-center gap-2 px-5 min-h-[44px] rounded-lg text-xs font-bold text-white transition-opacity hover:opacity-90"
            style={{ backgroundColor: activeTheme.solid }}
          >
            <RotateCcw className="w-3.5 h-3.5" />
            {t("tray.reopen")}
          </button>
        </div>
      </div>
    );
  }

  if (windowState === "minimized_taskbar") {
    return (
      <div className="flex-1 flex flex-col items-center justify-center p-6">
        <div
          className={`max-w-md w-full border rounded-2xl p-6 text-center space-y-4 ${
            isDarkMode ? "bg-[#14141d] border-zinc-800" : "bg-white border-zinc-200 shadow-sm"
          }`}
        >
          <div className="space-y-1">
            <h2
              className={`text-base font-bold ${
                isDarkMode ? "text-zinc-100" : "text-zinc-900"
              }`}
            >
              {t("tray.taskbar_minimized_title")}
            </h2>
            <p className={`text-xs ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
              {t("tray.taskbar_minimized_desc")}
            </p>
          </div>
          <button
            type="button"
            onClick={onRestore}
            className="inline-flex items-center justify-center gap-2 px-5 min-h-[44px] rounded-lg text-xs font-bold text-white transition-opacity hover:opacity-90"
            style={{ backgroundColor: activeTheme.solid }}
          >
            <AppWindow className="w-3.5 h-3.5" />
            {t("tray.restore_btn")}
          </button>
        </div>
      </div>
    );
  }

  // windowState === "minimized_tray"
  return (
    <div className="flex-1 relative flex items-center justify-center p-6">
      {/* Subtle Desktop Background Status */}
      <div
        className={`max-w-md w-full border rounded-2xl p-6 text-center space-y-4 ${
          isDarkMode ? "bg-[#14141d] border-zinc-800" : "bg-white border-zinc-200 shadow-sm"
        }`}
      >
        <div
          className="w-12 h-12 rounded-xl mx-auto flex items-center justify-center font-bold text-white text-lg shadow-sm"
          style={{ backgroundColor: activeTheme.solid }}
        >
          B
        </div>
        <div className="space-y-1">
          <h2
            className={`text-base font-bold ${
              isDarkMode ? "text-zinc-100" : "text-zinc-900"
            }`}
          >
            {t("tray.minimized_title")}
          </h2>
          <p className={`text-xs leading-relaxed ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
            {t("tray.minimized_desc")}
          </p>
        </div>
        <button
          type="button"
          onClick={onRestore}
          className="inline-flex items-center justify-center gap-2 px-5 min-h-[44px] rounded-lg text-xs font-bold text-white transition-opacity hover:opacity-90"
          style={{ backgroundColor: activeTheme.solid }}
        >
          <AppWindow className="w-3.5 h-3.5" />
          {t("tray.open")}
        </button>
      </div>

      {/* Bottom-Right System Tray Dock + Context Menu */}
      <div
        ref={menuContainerRef}
        className="fixed bottom-4 right-4 z-50 flex flex-col items-end gap-2.5"
      >
        {/* Tray Toast / Balloon Notification */}
        {(showBalloon || trayToastMessage) && (
          <div
            role="status"
            onClick={onDismissBalloon}
            className={`max-w-xs border rounded-xl px-4 py-3 shadow-lg cursor-pointer transition-opacity duration-200 flex items-start gap-2.5 ${
              isDarkMode
                ? "bg-[#161622] border-zinc-700/80 text-zinc-100"
                : "bg-white border-zinc-200 text-zinc-900"
            }`}
          >
            <CheckCircle2 className="w-4 h-4 text-emerald-400 shrink-0 mt-0.5" />
            <div className="text-xs space-y-0.5">
              <p className="font-bold">BITSHIFT</p>
              <p className={isDarkMode ? "text-zinc-300" : "text-zinc-600"}>
                {trayToastMessage || t("tray.minimized_title")}
              </p>
            </div>
          </div>
        )}

        {/* Right-Click Context Menu */}
        {isContextMenuOpen && (
          <div
            role="menu"
            aria-label="BITSHIFT System Tray Menu"
            className={`w-64 border rounded-xl p-1.5 shadow-2xl ${
              isDarkMode
                ? "bg-[#161622] border-zinc-700/80 text-zinc-100"
                : "bg-white border-zinc-200 text-zinc-900"
            }`}
          >
            <button
              type="button"
              role="menuitem"
              onClick={() => {
                setIsContextMenuOpen(false);
                onRestore();
              }}
              className={`w-full flex items-center gap-2.5 px-3 min-h-[44px] rounded-lg text-xs font-bold text-left transition-colors ${
                isDarkMode
                  ? "hover:bg-zinc-800 text-white"
                  : "hover:bg-zinc-100 text-zinc-900"
              }`}
            >
              <AppWindow className="w-4 h-4 shrink-0" style={{ color: activeTheme.text }} />
              <span>{t("tray.open")}</span>
            </button>

            <button
              type="button"
              role="menuitem"
              disabled={isCleaningRam}
              onClick={() => {
                setIsContextMenuOpen(false);
                onCleanRam();
              }}
              className={`w-full flex items-center gap-2.5 px-3 min-h-[44px] rounded-lg text-xs font-medium text-left transition-colors disabled:opacity-50 ${
                isDarkMode
                  ? "hover:bg-zinc-800 text-zinc-200"
                  : "hover:bg-zinc-100 text-zinc-800"
              }`}
            >
              <Cpu className="w-4 h-4 shrink-0 text-emerald-400" />
              <span>{isCleaningRam ? t("tray.cleaning_ram") : t("tray.clean_ram")}</span>
            </button>

            <div
              className={`my-1 border-t ${
                isDarkMode ? "border-zinc-800" : "border-zinc-200"
              }`}
            />

            <button
              type="button"
              role="menuitem"
              onClick={() => {
                setIsContextMenuOpen(false);
                onExit();
              }}
              className={`w-full flex items-center gap-2.5 px-3 min-h-[44px] rounded-lg text-xs font-semibold text-left transition-colors ${
                isDarkMode
                  ? "hover:bg-rose-950/60 text-rose-400"
                  : "hover:bg-rose-50 text-rose-600"
              }`}
            >
              <LogOut className="w-4 h-4 shrink-0" />
              <span>{t("tray.exit")}</span>
            </button>
          </div>
        )}

        {/* Windows System Tray Pill */}
        <div
          className={`flex items-center gap-2.5 border rounded-xl px-3 py-1.5 shadow-xl ${
            isDarkMode
              ? "bg-[#12121a] border-zinc-700/80 text-zinc-200"
              : "bg-white border-zinc-300 text-zinc-800"
          }`}
        >
          <span className={`text-[11px] ${isDarkMode ? "text-zinc-400" : "text-zinc-500"}`}>
            {t("tray.hint_right_click")}
          </span>
          <button
            type="button"
            onClick={onRestore}
            onContextMenu={(e) => {
              e.preventDefault();
              setIsContextMenuOpen((prev) => !prev);
            }}
            title={t("tray.tooltip")}
            aria-label={t("tray.tooltip")}
            className="relative w-11 h-11 rounded-lg flex items-center justify-center font-bold text-white text-sm shadow-sm transition-transform active:scale-95 focus:outline-none"
            style={{ backgroundColor: activeTheme.solid }}
          >
            B
            <span className="absolute -top-0.5 -right-0.5 w-2.5 h-2.5 rounded-full bg-emerald-400 border-2 border-[#12121a]" />
          </button>
        </div>
      </div>
    </div>
  );
};
