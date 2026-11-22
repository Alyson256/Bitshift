import type { CleanerCategoryDef, PcBoostPowerMode } from "../types/bitshift";

export const PC_BOOST_MODES: PcBoostPowerMode[] = [
  {
    id: "eco",
    powerPlanGuid: "a1841308-3541-4fab-bc81-f71556f20b4a",
    titleKey: "pcboost.mode_eco_title",
    badgeKey: "pcboost.mode_eco_badge",
    descKey: "pcboost.mode_eco_desc",
    effectsKeys: [
      "pcboost.mode_eco_eff1",
      "pcboost.mode_eco_eff2",
      "pcboost.mode_eco_eff3",
    ],
  },
  {
    id: "balanced",
    powerPlanGuid: "381b4222-f694-41f0-9685-ff5bb260df2e",
    titleKey: "pcboost.mode_balanced_title",
    badgeKey: "pcboost.mode_balanced_badge",
    descKey: "pcboost.mode_balanced_desc",
    effectsKeys: [
      "pcboost.mode_balanced_eff1",
      "pcboost.mode_balanced_eff2",
      "pcboost.mode_balanced_eff3",
    ],
  },
  {
    id: "performance",
    powerPlanGuid: "8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c",
    titleKey: "pcboost.mode_perf_title",
    badgeKey: "pcboost.mode_perf_badge",
    descKey: "pcboost.mode_perf_desc",
    effectsKeys: [
      "pcboost.mode_perf_eff1",
      "pcboost.mode_perf_eff2",
      "pcboost.mode_perf_eff3",
    ],
  },
];

export const CLEANER_CATEGORIES: CleanerCategoryDef[] = [
  {
    id: "win_cache",
    titleKey: "cleaner.cat_win_cache",
    descKey: "cleaner.cat_win_cache_desc",
  },
  {
    id: "temp_files",
    titleKey: "cleaner.cat_temp_files",
    descKey: "cleaner.cat_temp_files_desc",
  },
  {
    id: "update_cache",
    titleKey: "cleaner.cat_update_cache",
    descKey: "cleaner.cat_update_cache_desc",
  },
  {
    id: "old_logs",
    titleKey: "cleaner.cat_old_logs",
    descKey: "cleaner.cat_old_logs_desc",
  },
];
