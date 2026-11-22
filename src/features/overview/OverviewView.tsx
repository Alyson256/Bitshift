import React from "react";
import { Check, Copy, Cpu, Download, HardDrive, Home, Layers, Monitor } from "lucide-react";
import { HardwareCard } from "../../components/ui/HardwareCard";
import { SpecRow } from "../../components/ui/SpecRow";
import { UsageMeter } from "../../components/ui/UsageMeter";
import { EMPTY_SPEC_VALUE } from "../../data/hardwareSpecs";
import type { HardwareSpecRow, Win32HardwareSnapshot } from "../../types/bitshift";

interface OverviewViewProps {
  hardwareSpecs: Win32HardwareSnapshot;
  copiedSpecsReport: boolean;
  isDarkMode: boolean;
  onCopySpecs: () => void;
  onExportSpecs: () => void;
  t: (key: string) => string;
}

export const OverviewView: React.FC<OverviewViewProps> = ({
  hardwareSpecs,
  copiedSpecsReport,
  isDarkMode,
  onCopySpecs,
  onExportSpecs,
  t,
}) => {
  const { cpu, gpu, ram, drives } = hardwareSpecs;

  const meterContainerClass = `p-3.5 rounded-xl border ${
    isDarkMode ? "bg-[#101018] border-zinc-800/80" : "bg-zinc-50 border-zinc-200"
  }`;

  const dividerClass = `divide-y text-xs pt-1 ${
    isDarkMode ? "divide-zinc-800/50" : "divide-zinc-200/80"
  }`;

  const renderSpecRows = (rows: HardwareSpecRow[]) =>
    rows.map((row) => (
      <SpecRow
        key={row.labelKey}
        label={t(row.labelKey)}
        value={row.valueKey ? t(row.valueKey) : row.value ?? EMPTY_SPEC_VALUE}
        isDarkMode={isDarkMode}
      />
    ));

  const cpuFreqText =
    cpu.baseClockGhz !== null || cpu.boostClockGhz !== null
      ? `${cpu.baseClockGhz !== null ? cpu.baseClockGhz.toFixed(2) : EMPTY_SPEC_VALUE} / ${
          cpu.boostClockGhz !== null ? cpu.boostClockGhz.toFixed(2) : EMPTY_SPEC_VALUE
        } GHz`
      : EMPTY_SPEC_VALUE;

  const cpuCoresShort =
    cpu.physicalCores !== null && cpu.logicalThreads !== null
      ? `${cpu.physicalCores}C / ${cpu.logicalThreads}T`
      : EMPTY_SPEC_VALUE;

  const cpuCoresFull =
    cpu.physicalCores !== null && cpu.logicalThreads !== null
      ? `${cpu.physicalCores} ${t("overview.cores_physical_unit")} / ${cpu.logicalThreads} ${t("overview.cores_logical_unit")}`
      : EMPTY_SPEC_VALUE;

  const virtualizationValue =
    cpu.virtualizationEnabled === null
      ? EMPTY_SPEC_VALUE
      : cpu.virtualizationEnabled
        ? t("overview.enabled")
        : t("overview.disabled");

  const cpuRows: HardwareSpecRow[] = [
    { labelKey: "cpu_manufacturer", value: cpu.manufacturer },
    { labelKey: "cpu_architecture", value: cpu.architecture },
    { labelKey: "overview.cores_threads", value: cpuCoresFull },
    { labelKey: "overview.freq_base_boost", value: cpuFreqText },
    { labelKey: "overview.cache_levels", value: cpu.cacheSummary },
    { labelKey: "cpu_socket", value: cpu.socket },
    { labelKey: "cpu_virtualization", value: virtualizationValue },
  ];

  const gpuFreqText =
    gpu.baseClockMhz !== null || gpu.boostClockMhz !== null
      ? `${gpu.baseClockMhz ?? EMPTY_SPEC_VALUE} / ${gpu.boostClockMhz ?? EMPTY_SPEC_VALUE} MHz`
      : EMPTY_SPEC_VALUE;

  const gpuVramMeterText =
    gpu.vramTotalGb !== null
      ? gpu.vramUsedGb !== null
        ? `${gpu.vramUsedGb.toFixed(1)} / ${gpu.vramTotalGb.toFixed(1)} GB VRAM`
        : `${gpu.vramTotalGb.toFixed(1)} GB VRAM`
      : EMPTY_SPEC_VALUE;

  const gpuRows: HardwareSpecRow[] = [
    { labelKey: "gpu_manufacturer_interface", value: gpu.manufacturerInterface },
    {
      labelKey: "gpu_vram_dedicated",
      value: gpu.vramTotalGb !== null ? `${gpu.vramTotalGb.toFixed(1)} GB` : EMPTY_SPEC_VALUE,
    },
    { labelKey: "overview.freq_base_boost", value: gpuFreqText },
    { labelKey: "gpu_driver_version", value: gpu.driverVersion },
    { labelKey: "gpu_resolution_refresh", value: gpu.resolutionRefresh },
  ];

  const ramMeterPrimary =
    ram.usedGb !== null && ram.totalGb !== null
      ? `${ram.usedGb.toFixed(1)} / ${ram.totalGb.toFixed(1)} GB`
      : EMPTY_SPEC_VALUE;

  const ramMeterSecondary =
    ram.freeGb !== null ? `${ram.freeGb.toFixed(1)} GB ${t("overview.free")}` : EMPTY_SPEC_VALUE;

  const ramCapacityFull =
    ram.totalGb !== null
      ? ram.usableGb !== null
        ? `${ram.totalGb.toFixed(1)} GB (${ram.usableGb.toFixed(1)} GB ${t("overview.usable_label")})`
        : `${ram.totalGb.toFixed(1)} GB`
      : EMPTY_SPEC_VALUE;

  const ramSlotsFull =
    ram.slotsUsed !== null && ram.slotsTotal !== null
      ? `${ram.slotsUsed} ${t("overview.slots_of")} ${ram.slotsTotal} ${t("overview.slots_occupied")}`
      : EMPTY_SPEC_VALUE;

  const ramRows: HardwareSpecRow[] = [
    { labelKey: "ram_total_capacity", value: ramCapacityFull },
    { labelKey: "overview.memory_bus", value: ram.memoryBus },
    { labelKey: "ram_module_configured_speed", value: ram.configuredSpeed },
    { labelKey: "ram_slots_used", value: ramSlotsFull },
    { labelKey: "overview.installed_modules", value: ram.installedModules },
    { labelKey: "ram_module_part_number", value: ram.partNumber },
  ];

  const storageHeaderModel =
    drives.length > 0 ? drives.map((d) => d.model).join(" + ") : EMPTY_SPEC_VALUE;

  return (
    <div className="space-y-6">
      {/* Section Header */}
      <div
        className={`flex flex-col sm:flex-row sm:items-center justify-between pb-3 border-b gap-3 ${
          isDarkMode ? "border-zinc-800/80" : "border-zinc-200"
        }`}
      >
        <div>
          <h1
            className={`text-base font-bold flex items-center gap-2 ${
              isDarkMode ? "text-zinc-100" : "text-zinc-900"
            }`}
          >
            <Home className="w-4 h-4 text-zinc-400" />
            {t("overview.title")}
          </h1>
          <p className={`text-xs mt-0.5 ${isDarkMode ? "text-zinc-400" : "text-zinc-500"}`}>
            {t("overview.subtitle")}
          </p>
        </div>

        <div className="flex items-center gap-2 self-start sm:self-auto shrink-0">
          <button
            type="button"
            onClick={onCopySpecs}
            className={`flex items-center gap-1.5 px-3 py-1.5 rounded-lg text-xs font-medium border transition-all shadow-xs ${
              isDarkMode
                ? "bg-zinc-800/80 hover:bg-zinc-700 text-zinc-200 border-zinc-700/70"
                : "bg-white hover:bg-zinc-100 text-zinc-700 border-zinc-300"
            }`}
            title={t("action_copy_specs")}
          >
            {copiedSpecsReport ? (
              <>
                <Check className="w-3.5 h-3.5 text-emerald-400" />
                <span className={isDarkMode ? "text-emerald-300" : "text-emerald-600"}>
                  {t("action_copied_success")}
                </span>
              </>
            ) : (
              <>
                <Copy className="w-3.5 h-3.5 text-zinc-400" />
                <span>{t("action_copy_specs")}</span>
              </>
            )}
          </button>

          <button
            type="button"
            onClick={onExportSpecs}
            className={`flex items-center gap-1.5 px-3.5 py-1.5 rounded-lg text-xs font-medium border transition-all shadow-xs ${
              isDarkMode
                ? "bg-zinc-900 hover:bg-zinc-800 text-zinc-200 hover:text-white border-zinc-700/80"
                : "bg-zinc-900 hover:bg-zinc-800 text-white border-zinc-800"
            }`}
            title={t("action_export")}
          >
            <Download className="w-3.5 h-3.5 text-zinc-400" />
            <span>{t("action_export")}</span>
          </button>
        </div>
      </div>

      {/* 2x2 Hardware Grid: CPU, GPU, RAM, Storage */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-5 items-stretch">
        {/* 1. Processor (CPU) */}
        <HardwareCard
          icon={Cpu}
          title={t("overview.cpu_title")}
          model={cpu.model}
          isDarkMode={isDarkMode}
        >
          <div className={meterContainerClass}>
            <UsageMeter
              percent={cpu.usagePercent}
              primaryText={cpuFreqText}
              secondaryText={cpuCoresShort}
              isDarkMode={isDarkMode}
            />
          </div>
          <div className={dividerClass}>{renderSpecRows(cpuRows)}</div>
        </HardwareCard>

        {/* 2. Graphics Card (GPU) */}
        <HardwareCard
          icon={Monitor}
          title={t("overview.gpu_title")}
          model={gpu.model}
          isDarkMode={isDarkMode}
        >
          <div className={meterContainerClass}>
            <UsageMeter
              percent={gpu.usagePercent}
              primaryText={gpuVramMeterText}
              secondaryText={gpu.vramBusSummary}
              isDarkMode={isDarkMode}
            />
          </div>
          <div className={dividerClass}>{renderSpecRows(gpuRows)}</div>
        </HardwareCard>

        {/* 3. Installed Memory (RAM) */}
        <HardwareCard
          icon={HardDrive}
          title={t("overview.ram_title")}
          model={ram.model}
          isDarkMode={isDarkMode}
        >
          <div className={meterContainerClass}>
            <UsageMeter
              percent={ram.usagePercent}
              primaryText={ramMeterPrimary}
              secondaryText={ramMeterSecondary}
              isDarkMode={isDarkMode}
            />
          </div>
          <div className={dividerClass}>{renderSpecRows(ramRows)}</div>
        </HardwareCard>

        {/* 4. Storage (Disk) */}
        <HardwareCard
          icon={Layers}
          title={t("overview.storage_title")}
          model={storageHeaderModel}
          isDarkMode={isDarkMode}
        >
          <div className={`${meterContainerClass} space-y-3`}>
            {drives.length > 0 ? (
              drives.map((drive, idx) => (
                <div
                  key={drive.letter}
                  className={
                    idx > 0
                      ? `pt-1.5 border-t ${
                          isDarkMode ? "border-zinc-800/60" : "border-zinc-200"
                        }`
                      : undefined
                  }
                >
                  <UsageMeter
                    compact
                    percent={drive.percent}
                    primaryText={`${drive.usedGb} / ${drive.totalGb} GB (${drive.letter})`}
                    secondaryText={`${drive.freeGb} GB ${t("overview.free")}`}
                    isDarkMode={isDarkMode}
                  />
                </div>
              ))
            ) : (
              <UsageMeter
                compact
                percent={null}
                primaryText={EMPTY_SPEC_VALUE}
                secondaryText={EMPTY_SPEC_VALUE}
                isDarkMode={isDarkMode}
              />
            )}
          </div>

          <div className={dividerClass}>
            {drives.length > 0 ? (
              drives.map((drive) => (
                <React.Fragment key={drive.letter}>
                  <SpecRow
                    label={`${t("overview.drive_unit")} ${drive.letter}`}
                    value={drive.model}
                    isDarkMode={isDarkMode}
                  />
                  <SpecRow
                    label={`${t("overview.drive_interface")} (${drive.letter})`}
                    value={drive.interfaceSpec}
                    isDarkMode={isDarkMode}
                  />
                </React.Fragment>
              ))
            ) : (
              <div className="py-2 text-zinc-500 font-mono text-[11px]">
                {t("overview.storage_empty")}
              </div>
            )}
          </div>
        </HardwareCard>
      </div>
    </div>
  );
};
