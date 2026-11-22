import type { LucideIcon } from "lucide-react";

export type NavTabId = "overview" | "pcboost" | "tweaks" | "settings" | "about";
export type BatScriptMode = "apply" | "undo";

export type TweaksPendingAction =
  | { type: "recommend_category"; category: TweakCategory }
  | { type: "select_all_category"; category: TweakCategory }
  | { type: "clear_all" }
  | { type: "open_undo" }
  | { type: "view_bat" }
  | { type: "copy_script"; scriptText: string; fileName: string; mode: BatScriptMode }
  | { type: "download_bat"; scriptText: string; fileName: string; mode: BatScriptMode }
  | { type: "run_apply" }
  | { type: "run_undo" };

export interface AppSettings {
  minimizeToTray: boolean;
  showTrayNotificationOnMinimize: boolean;
  autoCheckUpdatesOnStartup: boolean;
}

export type TweakCategory =
  | "privacy"
  | "ai"
  | "appearance"
  | "system"
  | "update"
  | "explorer"
  | "start"
  | "taskbar"
  | "batch";

export interface AccentTheme {
  id: string;
  nameKey: string;
  solid: string;
  hover: string;
  subtle: string;
  border: string;
  text: string;
}

export interface SystemTweak {
  id: string;
  category: TweakCategory;
  key: string;
  title: string;
  desc: string;
  registryKey: string;
  recommended: boolean;
  commands: string[];
  undoCommands?: string[];
}

export interface CategoryMetadata {
  label: string;
  subtitle: string;
  icon: LucideIcon;
  description: string;
}

export type PcBoostSubTab = "tweaks" | "cleaner" | "ram";
export type PcBoostModeId = "eco" | "balanced" | "performance";

export interface PcBoostPowerMode {
  id: PcBoostModeId;
  powerPlanGuid: string;
  titleKey: string;
  badgeKey: string;
  descKey: string;
  effectsKeys: string[];
}

export interface CleanerCategoryDef {
  id: "win_cache" | "temp_files" | "update_cache" | "old_logs";
  titleKey: string;
  descKey: string;
}

export interface HardwareSpecRow {
  labelKey: string;
  valueKey?: string;
  value?: string;
}

export interface Win32StorageDrive {
  letter: string;
  volumeLabel?: string;
  model: string;
  interfaceSpec: string;
  usedGb: number;
  totalGb: number;
  freeGb: number;
  percent: number;
}

export interface Win32CpuSnapshot {
  model: string;
  manufacturer: string;
  architecture: string;
  physicalCores: number | null;
  logicalThreads: number | null;
  baseClockGhz: number | null;
  boostClockGhz: number | null;
  cacheSummary: string;
  socket: string;
  virtualizationEnabled: boolean | null;
  usagePercent: number | null;
}

export interface Win32GpuSnapshot {
  model: string;
  manufacturerInterface: string;
  vramTotalGb: number | null;
  vramUsedGb: number | null;
  vramBusSummary: string;
  baseClockMhz: number | null;
  boostClockMhz: number | null;
  driverVersion: string;
  resolutionRefresh: string;
  usagePercent: number | null;
}

export interface Win32RamSnapshot {
  model: string;
  totalGb: number | null;
  usableGb: number | null;
  usedGb: number | null;
  freeGb: number | null;
  usagePercent: number | null;
  memoryBus: string;
  configuredSpeed: string;
  slotsUsed: number | null;
  slotsTotal: number | null;
  installedModules: string;
  partNumber: string;
}

export interface Win32HostMeta {
  computerName: string;
  osEdition: string;
  bootMode: string;
  motherboard: string;
  biosVersion: string;
  networkAdapter: string;
}

export interface Win32HardwareSnapshot {
  connected: boolean;
  timestamp: string;
  cpu: Win32CpuSnapshot;
  gpu: Win32GpuSnapshot;
  ram: Win32RamSnapshot;
  drives: Win32StorageDrive[];
  host: Win32HostMeta;
}
