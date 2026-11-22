import React from "react";

interface SpecRowProps {
  label: string;
  value: string;
  isDarkMode: boolean;
}

export const SpecRow: React.FC<SpecRowProps> = ({ label, value, isDarkMode }) => (
  <div className="flex items-center justify-between py-1.5 gap-3">
    <span className="text-zinc-400 font-medium">{label}</span>
    <span
      className={`font-mono text-right ${
        isDarkMode ? "text-white" : "text-zinc-900"
      }`}
    >
      {value}
    </span>
  </div>
);
