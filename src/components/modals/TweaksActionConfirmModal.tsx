import React from "react";
import {
  CheckSquare,
  Copy,
  Download,
  Eraser,
  FileCode,
  Play,
  RotateCcw,
  Sparkles,
} from "lucide-react";
import { Modal } from "../ui/Modal";
import type { AccentTheme, TweaksPendingAction } from "../../types/bitshift";

interface TweaksActionConfirmModalProps {
  action: TweaksPendingAction | null;
  selectedCount: number;
  categoryTotalCount: number;
  categoryRecommendedCount: number;
  isExecuting: boolean;
  onClose: () => void;
  onConfirm: (action: TweaksPendingAction) => void;
  isDarkMode: boolean;
  activeTheme: AccentTheme;
  t: (key: string) => string;
}

interface ActionDialogConfig {
  title: string;
  subtitle: string;
  description: string;
  confirmLabel: string;
  tone: "accent" | "amber" | "danger";
  icon: React.ReactNode;
  metaLabel: string;
  metaValue: string;
  disabled: boolean;
}

export const TweaksActionConfirmModal: React.FC<TweaksActionConfirmModalProps> = ({
  action,
  selectedCount,
  categoryTotalCount,
  categoryRecommendedCount,
  isExecuting,
  onClose,
  onConfirm,
  isDarkMode,
  activeTheme,
  t,
}) => {
  if (!action) return null;

  const getDialogConfig = (): ActionDialogConfig => {
    switch (action.type) {
      case "recommend_category":
        return {
          title: t("tweaks.confirm_recommend_title"),
          subtitle: t("tweaks.confirm_recommend_subtitle"),
          description: t("tweaks.confirm_recommend_desc"),
          confirmLabel: t("tweaks.confirm_recommend_btn"),
          tone: "accent",
          icon: <Sparkles className="w-5 h-5" />,
          metaLabel: t("tweaks.confirm_label_category"),
          metaValue: `${t(`cat.${action.category}.label`)} (${categoryRecommendedCount}/${categoryTotalCount})`,
          disabled: false,
        };
      case "select_all_category":
        return {
          title: t("tweaks.confirm_select_all_title"),
          subtitle: t("tweaks.confirm_select_all_subtitle"),
          description: t("tweaks.confirm_select_all_desc"),
          confirmLabel: t("tweaks.confirm_select_all_btn"),
          tone: "accent",
          icon: <CheckSquare className="w-5 h-5" />,
          metaLabel: t("tweaks.confirm_label_category"),
          metaValue: `${t(`cat.${action.category}.label`)} (${categoryTotalCount})`,
          disabled: false,
        };
      case "clear_all":
        return {
          title: t("tweaks.confirm_clear_title"),
          subtitle: t("tweaks.confirm_clear_subtitle"),
          description: t("tweaks.confirm_clear_desc"),
          confirmLabel: t("tweaks.confirm_clear_btn"),
          tone: "danger",
          icon: <Eraser className="w-5 h-5" />,
          metaLabel: t("tweaks.confirm_label_selected"),
          metaValue: String(selectedCount),
          disabled: selectedCount === 0,
        };
      case "open_undo":
        return {
          title: t("tweaks.confirm_open_undo_title"),
          subtitle: t("tweaks.confirm_open_undo_subtitle"),
          description: t("tweaks.confirm_open_undo_desc"),
          confirmLabel: t("tweaks.confirm_open_undo_btn"),
          tone: "amber",
          icon: <RotateCcw className="w-5 h-5" />,
          metaLabel: t("tweaks.confirm_label_selected"),
          metaValue: String(selectedCount),
          disabled: false,
        };
      case "view_bat":
        return {
          title: t("tweaks.confirm_view_bat_title"),
          subtitle: t("tweaks.confirm_view_bat_subtitle"),
          description: t("tweaks.confirm_view_bat_desc"),
          confirmLabel: t("tweaks.confirm_view_bat_btn"),
          tone: "accent",
          icon: <FileCode className="w-5 h-5" />,
          metaLabel: t("tweaks.confirm_label_selected"),
          metaValue: String(selectedCount),
          disabled: false,
        };
      case "copy_script":
        return {
          title: t("tweaks.confirm_copy_title"),
          subtitle: t("tweaks.confirm_copy_subtitle"),
          description: t("tweaks.confirm_copy_desc"),
          confirmLabel: t("tweaks.confirm_copy_btn"),
          tone: action.mode === "undo" ? "amber" : "accent",
          icon: <Copy className="w-5 h-5" />,
          metaLabel: t("tweaks.confirm_label_file"),
          metaValue: action.fileName,
          disabled: false,
        };
      case "download_bat":
        return {
          title: t("tweaks.confirm_download_title"),
          subtitle: t("tweaks.confirm_download_subtitle"),
          description: t("tweaks.confirm_download_desc"),
          confirmLabel: t("tweaks.confirm_download_btn"),
          tone: action.mode === "undo" ? "amber" : "accent",
          icon: <Download className="w-5 h-5" />,
          metaLabel: t("tweaks.confirm_label_file"),
          metaValue: action.fileName,
          disabled: false,
        };
      case "run_apply":
        return {
          title: t("tweaks.confirm_run_apply_title"),
          subtitle: t("tweaks.confirm_run_apply_subtitle"),
          description: t("tweaks.confirm_run_apply_desc"),
          confirmLabel: t("tweaks.confirm_run_apply_btn"),
          tone: "accent",
          icon: <Play className="w-5 h-5" />,
          metaLabel: t("tweaks.confirm_label_count"),
          metaValue: String(selectedCount),
          disabled: isExecuting,
        };
      case "run_undo":
        return {
          title: t("tweaks.undo_modal_title"),
          subtitle: t("tweaks.undo_modal_subtitle"),
          description: t("tweaks.undo_modal_desc"),
          confirmLabel: t("tweaks.undo_modal_confirm"),
          tone: "amber",
          icon: <RotateCcw className="w-5 h-5" />,
          metaLabel: t("tweaks.undo_modal_count"),
          metaValue: String(selectedCount),
          disabled: isExecuting || selectedCount === 0,
        };
    }
  };

  const config = getDialogConfig();
  const isExecutionAction = action.type === "run_apply" || action.type === "run_undo";

  const iconContainerClass =
    config.tone === "amber"
      ? "bg-amber-500/15 text-amber-400"
      : config.tone === "danger"
        ? "bg-rose-500/15 text-rose-400"
        : "bg-[#0078d4]/15 text-[#3b9eff]";

  const confirmBtnClass =
    config.tone === "amber"
      ? "bg-amber-600 hover:bg-amber-500 text-white"
      : config.tone === "danger"
        ? "bg-rose-600 hover:bg-rose-500 text-white"
        : "text-white";

  return (
    <Modal
      isOpen={Boolean(action)}
      onClose={onClose}
      isDarkMode={isDarkMode}
      maxWidthClass="max-w-md"
      disableBackdropClose={isExecuting && isExecutionAction}
    >
      <div className="flex items-center gap-3">
        <div
          className={`w-10 h-10 rounded-full flex items-center justify-center shrink-0 ${iconContainerClass}`}
        >
          {config.icon}
        </div>
        <div>
          <h3 className="text-sm font-semibold">{config.title}</h3>
          <p className="text-xs text-zinc-400">{config.subtitle}</p>
        </div>
      </div>

      <p className={`text-xs leading-relaxed ${isDarkMode ? "text-zinc-300" : "text-zinc-700"}`}>
        {config.description}
      </p>

      <div
        className={`rounded-lg p-3 text-xs border flex items-center justify-between gap-2 font-mono ${
          isDarkMode ? "bg-zinc-900/90 border-zinc-800" : "bg-zinc-50 border-zinc-200"
        }`}
      >
        <span className="text-zinc-400">{config.metaLabel}</span>
        <span
          className={`font-bold truncate ${
            config.tone === "amber"
              ? "text-amber-400"
              : config.tone === "danger"
                ? "text-rose-400"
                : isDarkMode
                  ? "text-zinc-100"
                  : "text-zinc-900"
          }`}
        >
          {config.metaValue}
        </span>
      </div>

      <div className="flex items-center justify-end gap-2 pt-2">
        <button
          type="button"
          disabled={isExecuting && isExecutionAction}
          onClick={onClose}
          className={`px-3.5 min-h-[44px] rounded-lg text-xs font-medium transition-colors disabled:opacity-50 ${
            isDarkMode
              ? "bg-zinc-800 hover:bg-zinc-700 text-zinc-300"
              : "bg-zinc-100 hover:bg-zinc-200 text-zinc-700"
          }`}
        >
          {t("common.cancel")}
        </button>
        <button
          type="button"
          disabled={config.disabled}
          onClick={() => onConfirm(action)}
          className={`px-4 min-h-[44px] rounded-lg text-xs font-semibold flex items-center gap-1.5 shadow-xs transition-colors disabled:opacity-50 ${confirmBtnClass}`}
          style={config.tone === "accent" ? { backgroundColor: activeTheme.solid } : undefined}
        >
          {config.confirmLabel}
        </button>
      </div>
    </Modal>
  );
};
