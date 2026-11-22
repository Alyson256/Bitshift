import React from "react";
import { ShieldCheck } from "lucide-react";
import { Modal } from "../ui/Modal";
import type { AccentTheme } from "../../types/bitshift";

interface UacModalProps {
  isOpen: boolean;
  onClose: () => void;
  isAdminMode: boolean;
  onToggleAdminMode: () => void;
  isDarkMode: boolean;
  activeTheme: AccentTheme;
  t: (key: string) => string;
}

export const UacModal: React.FC<UacModalProps> = ({
  isOpen,
  onClose,
  isAdminMode,
  onToggleAdminMode,
  isDarkMode,
  activeTheme,
  t,
}) => {
  return (
    <Modal isOpen={isOpen} onClose={onClose} isDarkMode={isDarkMode} maxWidthClass="max-w-md">
      <div className="flex items-center gap-3">
        <div
          className={`p-2.5 rounded-lg border ${
            isDarkMode
              ? "bg-zinc-800/80 border-zinc-700/60 text-zinc-200"
              : "bg-zinc-100 border-zinc-200 text-zinc-700"
          }`}
        >
          <ShieldCheck className="w-5 h-5" />
        </div>
        <div>
          <h3 className="text-sm font-semibold">{t("uac.modal_title")}</h3>
          <p className={`text-xs ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
            {t("uac.modal_subtitle")}
          </p>
        </div>
      </div>

      <p
        className={`text-xs leading-relaxed ${
          isDarkMode ? "text-zinc-300" : "text-zinc-700"
        }`}
      >
        {t("uac.modal_desc")}
      </p>

      <div
        className={`rounded-lg p-3 text-xs border space-y-1 font-mono text-[11px] ${
          isDarkMode
            ? "bg-zinc-900/90 border-zinc-800"
            : "bg-zinc-50 border-zinc-200"
        }`}
      >
        <div className="flex justify-between text-zinc-400">
          <span>{t("uac.elevation_level")}</span>
          <span className={`font-semibold ${isDarkMode ? "text-zinc-200" : "text-zinc-900"}`}>
            {isAdminMode ? t("uac.elevation_highest") : t("uac.elevation_standard")}
          </span>
        </div>
        <div className="flex justify-between text-zinc-400">
          <span>{t("uac.restore_point")}</span>
          <span className={isDarkMode ? "text-zinc-300" : "text-zinc-700"}>
            {t("uac.restore_auto")}
          </span>
        </div>
      </div>

      <div className="flex items-center justify-end gap-2 pt-2">
        <button
          type="button"
          onClick={() => {
            onToggleAdminMode();
            onClose();
          }}
          className={`px-3 py-1.5 rounded text-xs transition-colors ${
            isDarkMode
              ? "bg-zinc-800 hover:bg-zinc-700 text-zinc-300"
              : "bg-zinc-100 hover:bg-zinc-200 text-zinc-800"
          }`}
        >
          {isAdminMode ? t("uac.switch_standard") : t("uac.switch_admin")}
        </button>
        <button
          type="button"
          onClick={onClose}
          className="px-4 py-1.5 rounded text-xs font-semibold text-white"
          style={{ backgroundColor: activeTheme.solid }}
        >
          {t("common.confirm")}
        </button>
      </div>
    </Modal>
  );
};
