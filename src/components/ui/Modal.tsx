import React, { useEffect } from "react";

interface ModalProps {
  isOpen: boolean;
  onClose: () => void;
  isDarkMode: boolean;
  maxWidthClass?: string;
  centerText?: boolean;
  disableBackdropClose?: boolean;
  children: React.ReactNode;
}

export const Modal: React.FC<ModalProps> = ({
  isOpen,
  onClose,
  isDarkMode,
  maxWidthClass = "max-w-md",
  centerText = false,
  disableBackdropClose = false,
  children,
}) => {
  useEffect(() => {
    if (!isOpen) return;
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === "Escape" && !disableBackdropClose) {
        onClose();
      }
    };
    window.addEventListener("keydown", onKeyDown);
    return () => window.removeEventListener("keydown", onKeyDown);
  }, [isOpen, onClose, disableBackdropClose]);

  if (!isOpen) return null;

  return (
    <div
      role="dialog"
      aria-modal="true"
      onClick={() => {
        if (!disableBackdropClose) onClose();
      }}
      className="fixed inset-0 z-50 bg-black/75 backdrop-blur-xs flex items-center justify-center p-4"
    >
      <div
        onClick={(e) => e.stopPropagation()}
        className={`border rounded-xl p-5 ${maxWidthClass} w-full space-y-4 shadow-2xl ${
          centerText ? "text-center" : ""
        } ${
          isDarkMode
            ? "bg-[#181824] border-zinc-700/80 text-zinc-100"
            : "bg-white border-zinc-200 text-zinc-900"
        }`}
      >
        {children}
      </div>
    </div>
  );
};
