import React from "react";

interface ToggleSwitchProps {
  checked: boolean;
  onToggle: () => void;
  accentColor: string;
  isDarkMode: boolean;
  label?: string;
  size?: "sm" | "md";
  stopPropagation?: boolean;
}

export const ToggleSwitch: React.FC<ToggleSwitchProps> = ({
  checked,
  onToggle,
  accentColor,
  isDarkMode,
  label,
  size = "md",
  stopPropagation = false,
}) => {
  const handleClick = (e: React.MouseEvent<HTMLButtonElement>) => {
    if (stopPropagation) {
      e.stopPropagation();
    }
    onToggle();
  };

  const trackClass = size === "sm" ? "w-10 h-5" : "w-11 h-6";
  const thumbClass =
    size === "sm"
      ? `w-3.5 h-3.5 ${checked ? "translate-x-5" : "translate-x-0.5"}`
      : `w-4 h-4 ${checked ? "translate-x-5" : "translate-x-0.5"}`;

  const uncheckedBg = isDarkMode
    ? "border-zinc-600 bg-zinc-800/80"
    : "border-zinc-300 bg-zinc-200";

  return (
    <button
      type="button"
      role="switch"
      aria-checked={checked}
      aria-label={label}
      onClick={handleClick}
      className={`${trackClass} rounded-full transition-colors relative cursor-pointer border shrink-0 focus:outline-none focus-visible:ring-2 focus-visible:ring-offset-1 ${
        checked ? "border-transparent" : uncheckedBg
      }`}
      style={{ backgroundColor: checked ? accentColor : undefined }}
    >
      <span
        className={`${thumbClass} block rounded-full bg-white absolute top-0.5 transition-transform shadow-xs`}
      />
    </button>
  );
};
