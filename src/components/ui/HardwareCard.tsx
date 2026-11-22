import React from "react";
import type { LucideIcon } from "lucide-react";

interface HardwareCardProps {
  icon: LucideIcon;
  title: string;
  model: string;
  isDarkMode: boolean;
  children: React.ReactNode;
}

export const HardwareCard: React.FC<HardwareCardProps> = ({
  icon: Icon,
  title,
  model,
  isDarkMode,
  children,
}) => (
  <div
    className={`flex flex-col justify-between h-full border rounded-2xl p-5 transition-colors duration-150 overflow-hidden space-y-4 ${
      isDarkMode
        ? "bg-[#14141d] border-zinc-800/90 hover:border-zinc-700/80 shadow-sm"
        : "bg-white border-zinc-200 hover:border-zinc-300 shadow-xs"
    }`}
  >
    <div className="space-y-4">
      <div
        className={`flex items-center justify-between pb-3 border-b ${
          isDarkMode ? "border-zinc-800/70" : "border-zinc-200"
        }`}
      >
        <div className="flex items-center gap-2.5">
          <div
            className={`p-2 rounded-xl border ${
              isDarkMode
                ? "bg-zinc-800/80 border-zinc-700/60 text-zinc-300"
                : "bg-zinc-100 border-zinc-200 text-zinc-600"
            }`}
          >
            <Icon className="w-4 h-4 text-zinc-400" />
          </div>
          <div>
            <h2
              className={`text-xs font-bold uppercase tracking-wider font-mono ${
                isDarkMode ? "text-zinc-100" : "text-zinc-800"
              }`}
            >
              {title}
            </h2>
            <span className="text-[11px] text-zinc-400">{model}</span>
          </div>
        </div>
      </div>

      {children}
    </div>
  </div>
);
