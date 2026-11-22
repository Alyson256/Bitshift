import React from "react";

interface UsageMeterProps {
  percent: number | null;
  primaryText: string;
  secondaryText: string;
  isDarkMode: boolean;
  compact?: boolean;
}

export const UsageMeter: React.FC<UsageMeterProps> = ({
  percent,
  primaryText,
  secondaryText,
  isDarkMode,
  compact = false,
}) => {
  const hasPercent = percent !== null && Number.isFinite(percent);
  const clamped = hasPercent ? Math.min(100, Math.max(0, percent)) : 0;

  return (
    <div className="space-y-1.5">
      <div className="flex items-baseline justify-between gap-2">
        <div className="flex items-baseline gap-2.5 min-w-0">
          <span
            className={`${
              compact ? "text-lg" : "text-2xl"
            } font-black font-mono tracking-tight shrink-0 ${
              isDarkMode ? "text-white" : "text-zinc-900"
            }`}
          >
            {hasPercent ? `${Math.round(clamped)}%` : "—"}
          </span>
          <span
            className={`text-xs font-mono truncate ${
              isDarkMode ? "text-white" : "text-zinc-800"
            }`}
          >
            {primaryText}
          </span>
        </div>
        <span
          className={`${
            compact ? "text-[11px]" : "text-xs"
          } text-zinc-400 font-mono shrink-0`}
        >
          {secondaryText}
        </span>
      </div>

      <div
        className={`w-full h-2 rounded-full overflow-hidden ${
          isDarkMode ? "bg-zinc-800/90" : "bg-zinc-200"
        }`}
      >
        <div
          className={`h-full rounded-full transition-all duration-300 ${
            isDarkMode ? "bg-zinc-300" : "bg-zinc-700"
          }`}
          style={{ width: `${clamped}%` }}
        />
      </div>
    </div>
  );
};
