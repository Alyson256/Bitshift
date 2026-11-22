import type { TranslationDictionary } from "./types";

export const OVERVIEW_TRANSLATIONS: TranslationDictionary = {
  "overview.title": { pt: "Visão Geral", en: "Overview" },
  "overview.subtitle": {
    pt: "Painel de telemetria e especificações de hardware do sistema.",
    en: "System hardware telemetry and specifications dashboard.",
  },
  "overview.cpu_title": { pt: "Processador (CPU)", en: "Processor (CPU)" },
  "overview.gpu_title": { pt: "Placa de Vídeo (GPU)", en: "Graphics Card (GPU)" },
  "overview.ram_title": { pt: "Memória Instalada (RAM)", en: "Installed Memory (RAM)" },
  "overview.storage_title": { pt: "Armazenamento (Disco)", en: "Storage (Disk)" },
  "overview.freq_base_boost": { pt: "Base / Boost", en: "Base / Boost" },
  "overview.cores_threads": { pt: "Núcleos / Threads", en: "Cores / Threads" },
  "overview.cores_physical_unit": { pt: "Físicos", en: "Physical" },
  "overview.cores_logical_unit": { pt: "Lógicos", en: "Logical" },
  "overview.cache_levels": { pt: "Cache L1 / L2 / L3", en: "L1 / L2 / L3 Cache" },
  "overview.memory_bus": { pt: "Tipo / Barramento", en: "Type / Bus" },
  "overview.installed_modules": { pt: "Módulos instalados", en: "Installed modules" },
  "overview.drive_unit": { pt: "Unidade", en: "Drive" },
  "overview.drive_interface": { pt: "Interface", en: "Interface" },
  "overview.storage_empty": {
    pt: "Nenhuma unidade de disco detectada.",
    en: "No storage drives detected.",
  },
  "overview.free": { pt: "livres", en: "free" },
  "overview.usable_label": { pt: "Utilizável", en: "Usable" },
  "overview.slots_of": { pt: "de", en: "of" },
  "overview.slots_occupied": { pt: "slots ocupados", en: "slots occupied" },
  "overview.enabled": { pt: "Habilitada", en: "Enabled" },
  "overview.disabled": { pt: "Desabilitada", en: "Disabled" },
  "overview.theme_light": { pt: "Modo Claro", en: "Light Mode" },
  "overview.theme_dark": { pt: "Modo Escuro", en: "Dark Mode" },

  "action_copy_specs": { pt: "Copiar especificações", en: "Copy specifications" },
  "action_export": { pt: "Exportar", en: "Export" },
  "action_copied_success": { pt: "Copiado com sucesso!", en: "Copied successfully!" },
  "report.header": {
    pt: "BITSHIFT - ESPECIFICAÇÕES DE HARDWARE E SISTEMA",
    en: "BITSHIFT - SYSTEM & HARDWARE SPECIFICATIONS",
  },

  "cpu_manufacturer": { pt: "Fabricante", en: "Manufacturer" },
  "cpu_architecture": { pt: "Arquitetura", en: "Architecture" },
  "cpu_socket": { pt: "Soquete", en: "Socket" },
  "cpu_virtualization": { pt: "Virtualização habilitada", en: "Virtualization enabled" },

  "gpu_manufacturer": { pt: "Fabricante", en: "Manufacturer" },
  "gpu_manufacturer_interface": {
    pt: "Fabricante / Interface",
    en: "Manufacturer / Interface",
  },
  "gpu_vram_dedicated": { pt: "VRAM dedicada", en: "Dedicated VRAM" },
  "gpu_driver_version": { pt: "Versão do driver", en: "Driver version" },
  "gpu_resolution_refresh": {
    pt: "Resolução atual / Taxa de atualização",
    en: "Current resolution / Refresh rate",
  },

  "ram_total_capacity": { pt: "Capacidade total", en: "Total capacity" },
  "ram_slots_used": { pt: "Slots usados de total", en: "Slots used of total" },
  "ram_module_configured_speed": {
    pt: "Velocidade configurada",
    en: "Configured speed",
  },
  "ram_module_part_number": { pt: "Part number", en: "Part number" },
};
