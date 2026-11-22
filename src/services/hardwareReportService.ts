import type { Language } from "../i18n/types";
import type { Win32HardwareSnapshot } from "../types/bitshift";

const dash = "—";

export function generateHardwareReportText(
  specs: Win32HardwareSnapshot,
  language: Language,
  t: (key: string) => string
): string {
  const isEn = language === "en";

  const cpuCores =
    specs.cpu.physicalCores !== null && specs.cpu.logicalThreads !== null
      ? `${specs.cpu.physicalCores} ${t("overview.cores_physical_unit")} / ${specs.cpu.logicalThreads} ${t("overview.cores_logical_unit")}`
      : dash;

  const cpuFreq =
    specs.cpu.baseClockGhz !== null || specs.cpu.boostClockGhz !== null
      ? `${specs.cpu.baseClockGhz !== null ? specs.cpu.baseClockGhz.toFixed(2) : dash} GHz / ${
          specs.cpu.boostClockGhz !== null ? specs.cpu.boostClockGhz.toFixed(2) : dash
        } GHz`
      : dash;

  const virtualization =
    specs.cpu.virtualizationEnabled === null
      ? dash
      : specs.cpu.virtualizationEnabled
        ? t("overview.enabled")
        : t("overview.disabled");

  const ramCapacity =
    specs.ram.totalGb !== null
      ? specs.ram.usableGb !== null
        ? `${specs.ram.totalGb.toFixed(1)} GB (${specs.ram.usableGb.toFixed(1)} GB ${t("overview.usable_label")})`
        : `${specs.ram.totalGb.toFixed(1)} GB`
      : dash;

  const ramSlots =
    specs.ram.slotsUsed !== null && specs.ram.slotsTotal !== null
      ? `${specs.ram.slotsUsed} ${t("overview.slots_of")} ${specs.ram.slotsTotal} ${t("overview.slots_occupied")}`
      : dash;

  const gpuVram =
    specs.gpu.vramTotalGb !== null
      ? `${specs.gpu.vramTotalGb.toFixed(1)} GB (${specs.gpu.vramBusSummary || dash})`
      : dash;

  const gpuFreq =
    specs.gpu.baseClockMhz !== null || specs.gpu.boostClockMhz !== null
      ? `${specs.gpu.baseClockMhz ?? dash} MHz / ${specs.gpu.boostClockMhz ?? dash} MHz`
      : dash;

  const drivesBlock =
    specs.drives.length > 0
      ? specs.drives
          .map(
            (d) =>
              `${t("overview.drive_unit")} ${d.letter}: ${d.model} (${d.interfaceSpec}) | ${d.totalGb} GB | ${d.freeGb} GB ${t("overview.free")}`
          )
          .join("\n")
      : t("overview.storage_empty");

  return `================================================================
${t("report.header")}
${t("overview.subtitle")}
${isEn ? "Computer" : "Computador"}: ${specs.host.computerName || dash}
${isEn ? "Read Timestamp" : "Data da Leitura"}: ${new Date().toLocaleString(isEn ? "en-US" : "pt-BR")}
================================================================

[${isEn ? "PROCESSOR" : "PROCESSADOR"}]
${t("cpu_manufacturer")}: ${specs.cpu.manufacturer}
${isEn ? "Full model" : "Modelo completo"}: ${specs.cpu.model}
${t("cpu_architecture")}: ${specs.cpu.architecture}
${t("overview.cores_threads")}: ${cpuCores}
${t("overview.freq_base_boost")}: ${cpuFreq}
${t("overview.cache_levels")}: ${specs.cpu.cacheSummary}
${t("cpu_socket")}: ${specs.cpu.socket}
${t("cpu_virtualization")}: ${virtualization}

[${isEn ? "MOTHERBOARD" : "PLACA-MÃE"}]
${isEn ? "Model" : "Modelo"}: ${specs.host.motherboard}
${isEn ? "BIOS Version" : "Versão da BIOS"}: ${specs.host.biosVersion}

[${isEn ? "MEMORY (RAM)" : "MEMÓRIA RAM"}]
${t("ram_total_capacity")}: ${ramCapacity}
${t("overview.memory_bus")}: ${specs.ram.memoryBus}
${t("ram_module_configured_speed")}: ${specs.ram.configuredSpeed}
${t("ram_slots_used")}: ${ramSlots}
${t("overview.installed_modules")}: ${specs.ram.installedModules}
${t("ram_module_part_number")}: ${specs.ram.partNumber}

[${isEn ? "GRAPHICS CARD (GPU)" : "PLACA DE VÍDEO"}]
${isEn ? "Model" : "Modelo"}: ${specs.gpu.model}
${t("gpu_manufacturer_interface")}: ${specs.gpu.manufacturerInterface}
${t("gpu_vram_dedicated")}: ${gpuVram}
${t("overview.freq_base_boost")}: ${gpuFreq}
${t("gpu_driver_version")}: ${specs.gpu.driverVersion}
${t("gpu_resolution_refresh")}: ${specs.gpu.resolutionRefresh}

[${isEn ? "STORAGE" : "ARMAZENAMENTO"}]
${drivesBlock}

[${isEn ? "NETWORK" : "REDE"}]
${isEn ? "Active adapter" : "Adaptador ativo"}: ${specs.host.networkAdapter}

[${isEn ? "OPERATING SYSTEM" : "SISTEMA OPERACIONAL"}]
${isEn ? "Edition" : "Edição"}: ${specs.host.osEdition}
${isEn ? "Boot mode" : "Modo de inicialização"}: ${specs.host.bootMode}
================================================================`;
}
