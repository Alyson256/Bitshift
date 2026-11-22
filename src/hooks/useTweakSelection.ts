import { useCallback, useMemo, useState } from "react";
import { SYSTEM_TWEAKS } from "../data/tweaks";
import { generateBatScript, generateUndoBatScript } from "../services/batGenerator";
import type { TweakCategory } from "../types/bitshift";

export function useTweakSelection() {
  const [selectedTweakIds, setSelectedTweakIds] = useState<Set<string>>(
    () => new Set(SYSTEM_TWEAKS.filter((tw) => tw.recommended).map((tw) => tw.id))
  );

  const selectedTweaks = useMemo(
    () => SYSTEM_TWEAKS.filter((tw) => selectedTweakIds.has(tw.id)),
    [selectedTweakIds]
  );

  const generatedBatScript = useMemo(
    () => generateBatScript(selectedTweaks),
    [selectedTweaks]
  );

  const generatedUndoBatScript = useMemo(
    () => generateUndoBatScript(selectedTweaks),
    [selectedTweaks]
  );

  const toggleTweak = useCallback((id: string) => {
    setSelectedTweakIds((prev) => {
      const next = new Set(prev);
      if (next.has(id)) next.delete(id);
      else next.add(id);
      return next;
    });
  }, []);

  const selectRecommendedInCategory = useCallback((category: TweakCategory) => {
    setSelectedTweakIds((prev) => {
      const next = new Set(prev);
      SYSTEM_TWEAKS.filter((tw) => tw.category === category).forEach((tw) => {
        if (tw.recommended) next.add(tw.id);
        else next.delete(tw.id);
      });
      return next;
    });
  }, []);

  const selectAllInCategory = useCallback((category: TweakCategory) => {
    setSelectedTweakIds((prev) => {
      const next = new Set(prev);
      SYSTEM_TWEAKS.filter((tw) => tw.category === category).forEach((tw) => next.add(tw.id));
      return next;
    });
  }, []);

  const clearAll = useCallback(() => {
    setSelectedTweakIds(new Set());
  }, []);

  return {
    selectedTweakIds,
    selectedTweaks,
    generatedBatScript,
    generatedUndoBatScript,
    toggleTweak,
    selectRecommendedInCategory,
    selectAllInCategory,
    clearAll,
  };
}
