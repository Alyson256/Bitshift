import { useCallback, useEffect, useState } from "react";
import { PC_BOOST_MODES } from "../data/pcBoost";
import type { Language } from "../i18n";
import {
  applyPowerProfileHost,
  cleanRamHost,
  cleanSystemHost,
  scanCleanerHost,
} from "../services/win32TelemetryBridge";
import type { PcBoostModeId, PcBoostSubTab } from "../types/bitshift";

const INITIAL_CLEANER_SELECTION: Record<string, boolean> = {
  win_cache: true,
  temp_files: true,
  update_cache: false,
  old_logs: true,
  unused_files: true,
};

const INITIAL_SCANNED_SIZES: Record<string, number | null> = {
  win_cache: null,
  temp_files: null,
  update_cache: null,
  old_logs: null,
  unused_files: null,
};

interface UsePcBoostActionsOptions {
  language: Language;
  hostConnected: boolean;
  initialPowerMode?: PcBoostModeId;
  scheduleTimeout: (fn: () => void, ms: number) => number;
}

export function usePcBoostActions({
  language,
  hostConnected,
  initialPowerMode,
  scheduleTimeout,
}: UsePcBoostActionsOptions) {
  const [pcBoostSubTab, setPcBoostSubTab] = useState<PcBoostSubTab>("tweaks");
  const [activeBoostMode, setActiveBoostMode] = useState<PcBoostModeId>("balanced");
  const [boostModeResult, setBoostModeResult] = useState<{
    mode: PcBoostModeId;
    timestamp: string;
  } | null>(null);

  const [cleanerSelection, setCleanerSelection] = useState<Record<string, boolean>>(
    INITIAL_CLEANER_SELECTION
  );
  const [unusedDaysThreshold, setUnusedDaysThreshold] = useState<number>(30);
  const [cleanerScannedSizesMb, setCleanerScannedSizesMb] =
    useState<Record<string, number | null>>(INITIAL_SCANNED_SIZES);
  const [isCleaningSystem, setIsCleaningSystem] = useState<boolean>(false);
  const [systemCleanResult, setSystemCleanResult] = useState<{ timestamp: string } | null>(null);

  const [isCleaningRam, setIsCleaningRam] = useState<boolean>(false);
  const [ramCleanResult, setRamCleanResult] = useState<{ timestamp: string } | null>(null);

  useEffect(() => {
    if (initialPowerMode) {
      setActiveBoostMode(initialPowerMode);
    }
  }, [initialPowerMode]);

  useEffect(() => {
    if (!hostConnected && pcBoostSubTab !== "cleaner") return;

    let cancelled = false;
    const timer = window.setTimeout(() => {
      void scanCleanerHost(unusedDaysThreshold).then((sizes) => {
        if (!cancelled && sizes) {
          setCleanerScannedSizesMb(sizes);
        }
      });
    }, 250);

    return () => {
      cancelled = true;
      window.clearTimeout(timer);
    };
  }, [hostConnected, pcBoostSubTab, unusedDaysThreshold]);

  const formatTimestamp = useCallback(
    () => new Date().toLocaleTimeString(language === "pt" ? "pt-BR" : "en-US"),
    [language]
  );

  const cleanRam = useCallback(() => {
    if (isCleaningRam) return;
    setIsCleaningRam(true);
    setRamCleanResult(null);

    void cleanRamHost().then(({ handledByHost }) => {
      if (handledByHost) {
        setIsCleaningRam(false);
        setRamCleanResult({ timestamp: formatTimestamp() });
      } else {
        scheduleTimeout(() => {
          setIsCleaningRam(false);
          setRamCleanResult({ timestamp: formatTimestamp() });
        }, 900);
      }
    });
  }, [isCleaningRam, scheduleTimeout, formatTimestamp]);

  const selectBoostMode = useCallback(
    (mode: PcBoostModeId) => {
      const modeMeta = PC_BOOST_MODES.find((entry) => entry.id === mode);
      setActiveBoostMode(mode);
      void applyPowerProfileHost(mode, modeMeta?.powerPlanGuid).then(({ success }) => {
        if (success) {
          setBoostModeResult({ mode, timestamp: formatTimestamp() });
        }
      });
    },
    [formatTimestamp]
  );

  const toggleCleanerItem = useCallback((id: string) => {
    setCleanerSelection((prev) => ({ ...prev, [id]: !prev[id] }));
  }, []);

  const cleanSystem = useCallback(() => {
    if (isCleaningSystem || !Object.values(cleanerSelection).some(Boolean)) return;
    setIsCleaningSystem(true);
    setSystemCleanResult(null);

    const selectedCategories = Object.keys(cleanerSelection).filter((k) => cleanerSelection[k]);
    void cleanSystemHost(selectedCategories, unusedDaysThreshold).then(
      ({ handledByHost, result }) => {
        if (handledByHost) {
          if (result?.scannedSizesMb) {
            setCleanerScannedSizesMb(result.scannedSizesMb);
          }
          setIsCleaningSystem(false);
          setSystemCleanResult({ timestamp: formatTimestamp() });
        } else {
          scheduleTimeout(() => {
            setIsCleaningSystem(false);
            setSystemCleanResult({ timestamp: formatTimestamp() });
          }, 900);
        }
      }
    );
  }, [
    isCleaningSystem,
    cleanerSelection,
    unusedDaysThreshold,
    scheduleTimeout,
    formatTimestamp,
  ]);

  return {
    pcBoostSubTab,
    setPcBoostSubTab,
    activeBoostMode,
    boostModeResult,
    dismissBoostModeResult: () => setBoostModeResult(null),
    selectBoostMode,
    cleanerSelection,
    toggleCleanerItem,
    unusedDaysThreshold,
    setUnusedDaysThreshold,
    cleanerScannedSizesMb,
    isCleaningSystem,
    systemCleanResult,
    dismissSystemCleanResult: () => setSystemCleanResult(null),
    cleanSystem,
    isCleaningRam,
    ramCleanResult,
    dismissRamCleanResult: () => setRamCleanResult(null),
    cleanRam,
  };
}
