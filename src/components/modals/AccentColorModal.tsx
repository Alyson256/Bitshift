import React from "react";
import { Palette, X } from "lucide-react";
import { Modal } from "../ui/Modal";
import { ACCENT_THEMES } from "../../data/themes";

interface AccentColorModalProps {
  isOpen: boolean;
  onClose: () => void;
  activeThemeId: string;
  onSelectTheme: (id: string) => void;
  isDarkMode: boolean;
  t: (key: string) => string;
}

export const AccentColorModal: React.FC<AccentColorModalProps> = ({
  isOpen,
  onClose,
  activeThemeId,
  onSelectTheme,
  isDarkMode,
  t,
}) => {
  return (
    <Modal isOpen={isOpen} onClose={onClose} isDarkMode={isDarkMode} maxWidthClass="max-w-sm">
      <div
        className={`flex items-center justify-between pb-2 border-b ${
          isDarkMode ? "border-zinc-800" : "border-zinc-200"
        }`}
      >
        <div className="flex items-center gap-2">
          <Palette className="w-4 h-4 text-zinc-400" />
          <h3 className="text-sm font-semibold">{t("theme.modal_title")}</h3>
        </div>
        <button
          type="button"
          onClick={onClose}
          aria-label={t("common.close")}
          className="text-zinc-500 hover:text-zinc-300"
        >
          <X className="w-4 h-4" />
        </button>
      </div>

      <p className={`text-xs ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
        {t("theme.modal_desc")}
      </p>

      <div className="grid grid-cols-2 gap-2.5">
        {ACCENT_THEMES.map((theme) => {
          const active = activeThemeId === theme.id;
          return (
            <button
              key={theme.id}
              type="button"
              onClick={() => {
                onSelectTheme(theme.id);
                onClose();
              }}
              className={`flex items-center gap-2.5 p-2 rounded-lg border text-left text-xs transition-all ${
                active
                  ? isDarkMode
                    ? "border-white/60 bg-zinc-800 text-white font-medium shadow-sm"
                    : "border-zinc-900 bg-zinc-100 text-zinc-900 font-medium shadow-sm"
                  : isDarkMode
                    ? "border-zinc-800 bg-zinc-900/60 text-zinc-400 hover:text-zinc-200 hover:border-zinc-700"
                    : "border-zinc-200 bg-zinc-50 text-zinc-600 hover:text-zinc-900 hover:border-zinc-300"
              }`}
            >
              <div
                className="w-4 h-4 rounded-full shrink-0 shadow-xs"
                style={{ backgroundColor: theme.solid }}
              />
              <span className="truncate">{t(theme.nameKey)}</span>
            </button>
          );
        })}
      </div>

      <div className="pt-2 flex justify-end">
        <button
          type="button"
          onClick={onClose}
          className={`px-3 py-1.5 rounded text-xs ${
            isDarkMode
              ? "bg-zinc-800 hover:bg-zinc-700 text-zinc-200"
              : "bg-zinc-100 hover:bg-zinc-200 text-zinc-800"
          }`}
        >
          {t("common.close")}
        </button>
      </div>
    </Modal>
  );
};
