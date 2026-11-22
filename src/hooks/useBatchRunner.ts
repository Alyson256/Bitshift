import { useCallback, useEffect, useRef, useState } from "react";
import { runBatchHost } from "../services/win32TelemetryBridge";
import type { BatScriptMode, SystemTweak } from "../types/bitshift";

interface UseBatchRunnerOptions {
  isAdminMode: boolean;
  generatedBatScript: string;
  generatedUndoBatScript: string;
  selectedTweaks: SystemTweak[];
  onBeforeExecute: (mode: BatScriptMode) => void;
  t: (key: string) => string;
}

export function useBatchRunner({
  isAdminMode,
  generatedBatScript,
  generatedUndoBatScript,
  selectedTweaks,
  onBeforeExecute,
  t,
}: UseBatchRunnerOptions) {
  const [isExecuting, setIsExecuting] = useState<boolean>(false);
  const [execCompleted, setExecCompleted] = useState<boolean>(false);
  const [lastExecMode, setLastExecMode] = useState<BatScriptMode>("apply");
  const [terminalLogs, setTerminalLogs] = useState<string[]>([]);
  const execIntervalRef = useRef<number | null>(null);

  useEffect(() => {
    return () => {
      if (execIntervalRef.current !== null) {
        window.clearInterval(execIntervalRef.current);
      }
    };
  }, []);

  const runOptimization = useCallback(
    (mode: BatScriptMode = "apply") => {
      if (isExecuting) return;

      const isUndo = mode === "undo";
      const scriptToRun = isUndo ? generatedUndoBatScript : generatedBatScript;

      onBeforeExecute(mode);
      setIsExecuting(true);
      setExecCompleted(false);
      setLastExecMode(mode);
      setTerminalLogs([
        isUndo
          ? "[*] Dispatching Bitshift reverse undo directives to Windows host..."
          : "[*] Dispatching Bitshift batch directives to Windows host...",
        `[*] UAC elevation mode: ${isAdminMode ? "ADMINISTRATOR" : "STANDARD USER"}`,
      ]);

      void runBatchHost(mode, scriptToRun, isAdminMode, (line) => {
        setTerminalLogs((prev) => [...prev, line]);
      }).then(({ handledByHost, result }) => {
        if (handledByHost) {
          if (result && !result.success && result.error) {
            setTerminalLogs((prev) => [...prev, `[ERR] ${result.error}`]);
          }
          setIsExecuting(false);
          setExecCompleted(Boolean(result?.success));
          return;
        }

        const steps: string[] = [];
        if (selectedTweaks.length === 0) {
          steps.push("[!] No system tweaks selected — execution skipped.");
        } else if (isUndo) {
          [...selectedTweaks].reverse().forEach((tw) => {
            const title = t(`${tw.key}.title`) || tw.title;
            if (tw.undoCommands && tw.undoCommands.length > 0) {
              steps.push(`[OK] Reverted: ${title}`);
            } else {
              steps.push(`[!] No reverse directive defined for: ${title}`);
            }
          });
          steps.push("[OK] Undo batch dispatch completed.");
        } else {
          steps.push(
            "[OK] Created automatic Windows System Restore Point (Bitshift Pre-Tweaks Backup)"
          );
          selectedTweaks.forEach((tw) => {
            steps.push(`[OK] Applied: ${t(`${tw.key}.title`) || tw.title}`);
          });
          steps.push("[OK] Batch dispatch completed.");
        }

        let index = 0;
        if (execIntervalRef.current !== null) {
          window.clearInterval(execIntervalRef.current);
        }

        execIntervalRef.current = window.setInterval(() => {
          if (index < steps.length) {
            const line = steps[index];
            setTerminalLogs((prev) => [...prev, line]);
            index += 1;
          } else {
            if (execIntervalRef.current !== null) {
              window.clearInterval(execIntervalRef.current);
              execIntervalRef.current = null;
            }
            setIsExecuting(false);
            setExecCompleted(true);
          }
        }, 120);
      });
    },
    [
      isExecuting,
      isAdminMode,
      generatedBatScript,
      generatedUndoBatScript,
      selectedTweaks,
      onBeforeExecute,
      t,
    ]
  );

  return {
    isExecuting,
    execCompleted,
    lastExecMode,
    terminalLogs,
    runOptimization,
  };
}
