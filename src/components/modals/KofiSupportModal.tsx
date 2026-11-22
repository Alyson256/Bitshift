import React from "react";
import { Check, Coffee, Copy, ExternalLink, X } from "lucide-react";
import { Modal } from "../ui/Modal";
import { KOFI_CONFIG } from "../../services/kofiService";

interface KofiSupportModalProps {
  isOpen: boolean;
  onClose: () => void;
  copiedKofi: boolean;
  onCopyKofi: () => void;
  isDarkMode: boolean;
  t: (key: string) => string;
}

export const KofiSupportModal: React.FC<KofiSupportModalProps> = ({
  isOpen,
  onClose,
  copiedKofi,
  onCopyKofi,
  isDarkMode,
  t,
}) => {
  return (
    <Modal
      isOpen={isOpen}
      onClose={onClose}
      isDarkMode={isDarkMode}
      maxWidthClass="max-w-sm"
      centerText
    >
      <div
        className={`flex items-center justify-between pb-2 border-b ${
          isDarkMode ? "border-zinc-800" : "border-zinc-200"
        }`}
      >
        <div className="flex items-center gap-2">
          <Coffee className="w-4 h-4 text-[#FF5E5B]" />
          <h3 className="text-sm font-semibold">{t("donate.modal_title")}</h3>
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

      <p className={`text-xs leading-relaxed ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
        {t("donate.modal_desc")}
      </p>

      <div
        className={`text-xs font-mono p-2.5 rounded-lg border break-all select-all ${
          isDarkMode
            ? "text-zinc-300 bg-zinc-900 border-zinc-800"
            : "text-zinc-700 bg-zinc-50 border-zinc-200"
        }`}
      >
        {KOFI_CONFIG.url}
      </div>

      <div className="flex flex-col gap-2 pt-1">
        <a
          href={KOFI_CONFIG.url}
          target="_blank"
          rel="noopener noreferrer"
          className="w-full min-h-[44px] flex items-center justify-center gap-2 px-4 py-2 rounded-lg text-xs font-bold text-white bg-[#FF5E5B] hover:bg-[#ff4b47] transition-colors shadow-xs"
        >
          <Coffee className="w-4 h-4" />
          <span>{t("donate.open_kofi")}</span>
          <ExternalLink className="w-3.5 h-3.5 opacity-90" />
        </a>

        <div className="flex items-center justify-center gap-2">
          <button
            type="button"
            onClick={onCopyKofi}
            className={`flex-1 min-h-[40px] flex items-center justify-center gap-1.5 px-3 py-1.5 rounded-lg text-xs font-medium transition-colors ${
              isDarkMode
                ? "bg-zinc-800 hover:bg-zinc-700 text-zinc-200"
                : "bg-zinc-100 hover:bg-zinc-200 text-zinc-800"
            }`}
          >
            {copiedKofi ? <Check className="w-3.5 h-3.5" /> : <Copy className="w-3.5 h-3.5" />}
            <span>{copiedKofi ? t("donate.link_copied") : t("donate.copy_link")}</span>
          </button>
          <button
            type="button"
            onClick={onClose}
            className={`min-h-[40px] px-4 py-1.5 rounded-lg text-xs font-medium transition-colors ${
              isDarkMode
                ? "bg-zinc-800 hover:bg-zinc-700 text-zinc-300"
                : "bg-zinc-100 hover:bg-zinc-200 text-zinc-700"
            }`}
          >
            {t("common.close")}
          </button>
        </div>
      </div>
    </Modal>
  );
};
