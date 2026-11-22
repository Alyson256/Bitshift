import React from "react";
import { Coffee, ExternalLink, Info, Shield } from "lucide-react";
import { KOFI_CONFIG } from "../../services/kofiService";

interface AboutViewProps {
  osEdition: string;
  isAdminMode: boolean;
  copiedKofi: boolean;
  onCopyKofi: () => void;
  isDarkMode: boolean;
  t: (key: string) => string;
}

export const AboutView: React.FC<AboutViewProps> = ({
  osEdition,
  isAdminMode,
  copiedKofi,
  onCopyKofi,
  isDarkMode,
  t,
}) => {
  const cardClass = `border rounded-xl p-5 space-y-3 ${
    isDarkMode ? "bg-[#14141d] border-zinc-800/90" : "bg-white border-zinc-200 shadow-xs"
  }`;

  const rowBorderClass = `flex justify-between py-1 border-b ${
    isDarkMode ? "border-zinc-800/60" : "border-zinc-200"
  }`;

  return (
    <div className="space-y-5">
      {/* Header */}
      <div
        className={`border rounded-xl p-5 flex flex-col md:flex-row md:items-center justify-between gap-4 ${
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
            <Info className="w-5 h-5" />
          </div>
          <div className="space-y-1">
            <div className="flex items-center gap-2">
              <h1
                className={`text-base font-bold ${
                  isDarkMode ? "text-zinc-100" : "text-zinc-900"
                }`}
              >
                {t("nav.about")}
              </h1>
              <span
                className={`text-[10px] px-1.5 py-0.2 rounded border font-mono ${
                  isDarkMode
                    ? "bg-zinc-800 border-zinc-700 text-zinc-300"
                    : "bg-zinc-100 border-zinc-300 text-zinc-700"
                }`}
              >
                v2.1.0
              </span>
            </div>
            <p
              className={`text-xs leading-relaxed max-w-2xl ${
                isDarkMode ? "text-zinc-400" : "text-zinc-600"
              }`}
            >
              {t("about.subtitle")}
            </p>
          </div>
        </div>
      </div>

      {/* About Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        <div className={cardClass}>
          <h2
            className={`text-sm font-bold flex items-center gap-2 ${
              isDarkMode ? "text-zinc-200" : "text-zinc-900"
            }`}
          >
            <Shield className="w-4 h-4 text-zinc-400" />
            {t("about.arch_title")}
          </h2>
          <div className={`space-y-2 text-xs ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
            <div className={rowBorderClass}>
              <span>{t("about.platform")}</span>
              <span className={`font-mono ${isDarkMode ? "text-zinc-200" : "text-zinc-900"}`}>
                {osEdition}
              </span>
            </div>
            <div className={rowBorderClass}>
              <span>{t("about.exec_mode")}</span>
              <span className={`font-mono ${isDarkMode ? "text-zinc-200" : "text-zinc-900"}`}>
                {isAdminMode ? t("about.exec_admin") : t("about.exec_user")}
              </span>
            </div>
            <div className={rowBorderClass}>
              <span>{t("about.license")}</span>
              <span className={`font-mono ${isDarkMode ? "text-zinc-200" : "text-zinc-900"}`}>
                {t("about.license_val")}
              </span>
            </div>
            <div className="flex justify-between py-1">
              <span>{t("about.repo")}</span>
              <a
                href="https://github.com/Alyson256/Bitshift"
                target="_blank"
                rel="noreferrer"
                className="text-sky-500 hover:underline font-mono"
              >
                Alyson256/Bitshift
              </a>
            </div>
          </div>
        </div>

        <div className={cardClass}>
          <h2
            className={`text-sm font-bold flex items-center gap-2 ${
              isDarkMode ? "text-zinc-200" : "text-zinc-900"
            }`}
          >
            <Coffee className="w-4 h-4 text-[#FF5E5B]" />
            {t("donate.title")}
          </h2>
          <p className={`text-xs leading-relaxed ${isDarkMode ? "text-zinc-400" : "text-zinc-600"}`}>
            {t("donate.desc")}
          </p>
          <div
            className={`p-2.5 rounded-lg border flex items-center justify-between gap-2 ${
              isDarkMode
                ? "bg-zinc-900/90 border-zinc-800"
                : "bg-zinc-50 border-zinc-200"
            }`}
          >
            <code
              className={`text-xs font-mono truncate ${
                isDarkMode ? "text-zinc-300" : "text-zinc-800"
              }`}
            >
              {KOFI_CONFIG.url}
            </code>
            <div className="flex items-center gap-1.5 shrink-0">
              <a
                href={KOFI_CONFIG.url}
                target="_blank"
                rel="noopener noreferrer"
                className="px-2.5 py-1 text-xs font-semibold rounded text-white bg-[#FF5E5B] hover:bg-[#ff4b47] transition-colors inline-flex items-center gap-1"
              >
                <span>{t("donate.open_kofi")}</span>
                <ExternalLink className="w-3 h-3" />
              </a>
              <button
                type="button"
                onClick={onCopyKofi}
                className={`px-2.5 py-1 text-xs font-medium rounded border transition-colors ${
                  isDarkMode
                    ? "bg-zinc-800 hover:bg-zinc-700 text-zinc-200 border-zinc-700"
                    : "bg-white hover:bg-zinc-100 text-zinc-800 border-zinc-300"
                }`}
              >
                {copiedKofi ? t("common.copied") : t("donate.copy_link")}
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
