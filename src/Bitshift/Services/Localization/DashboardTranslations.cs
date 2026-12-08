using System.Collections.Generic;

namespace Bitshift.Services.Localization
{
    internal static class DashboardTranslations
    {
        public static void Register(IDictionary<string, Dictionary<string, string>> target)
        {
            target["dashboard"] = new() { ["pt"] = "Visão Geral", ["en"] = "Overview" };
            target["dashDesc"] = new() { ["pt"] = "Painel de telemetria e especificações de hardware do sistema.", ["en"] = "System hardware telemetry and specifications panel." };

            // Top action buttons & feedback
            target["generalSpecsBtn"] = new() { ["pt"] = "Especificações Gerais", ["en"] = "General Specs" };
            target["copySpecsBtn"] = new() { ["pt"] = "Copiar especificações", ["en"] = "Copy specs" };
            target["exportSpecsBtn"] = new() { ["pt"] = "Exportar", ["en"] = "Export" };
            target["specsCopiedMsg"] = new() { ["pt"] = "Especificações copiadas para a área de transferência.", ["en"] = "Specifications copied to clipboard." };
            target["specsCopyFailedMsg"] = new() { ["pt"] = "Não foi possível copiar para a área de transferência.", ["en"] = "Unable to copy to clipboard." };
            target["specsExportedFormat"] = new() { ["pt"] = "Exportado para {0}", ["en"] = "Exported to {0}" };
            target["exportDialogTitle"] = new() { ["pt"] = "Exportar especificações do sistema", ["en"] = "Export system specifications" };
            target["exportDialogFilter"] = new() { ["pt"] = "Arquivo JSON (*.json)|*.json|Arquivo de Texto (*.txt)|*.txt", ["en"] = "JSON File (*.json)|*.json|Text File (*.txt)|*.txt" };

            // States (loading, empty, error)
            target["loadingOverview"] = new() { ["pt"] = "Carregando especificações e telemetria...", ["en"] = "Loading hardware specs and telemetry..." };
            target["errorOverviewFormat"] = new() { ["pt"] = "Erro ao ler especificações do sistema: {0}", ["en"] = "Failed to load system specifications: {0}" };
            target["retryBtn"] = new() { ["pt"] = "Tentar novamente", ["en"] = "Retry" };
            target["noDisksDetected"] = new() { ["pt"] = "Nenhuma unidade de disco detectada.", ["en"] = "No storage drives detected." };

            // 4 Hardware Card Headers
            target["cpuCardTitle"] = new() { ["pt"] = "PROCESSADOR (CPU)", ["en"] = "PROCESSOR (CPU)" };
            target["gpuCardTitle"] = new() { ["pt"] = "PLACA DE VÍDEO (GPU)", ["en"] = "GRAPHICS CARD (GPU)" };
            target["ramCardTitle"] = new() { ["pt"] = "MEMÓRIA INSTALADA (RAM)", ["en"] = "INSTALLED MEMORY (RAM)" };
            target["diskCardTitle"] = new() { ["pt"] = "ARMAZENAMENTO (DISCO)", ["en"] = "STORAGE (DISK)" };

            // Card Telemetry & Linear Spec Labels
            target["currentLoad"] = new() { ["pt"] = "Carga atual", ["en"] = "Current load" };
            target["manufacturerLabel"] = new() { ["pt"] = "Fabricante", ["en"] = "Manufacturer" };
            target["coresThreadsLabel"] = new() { ["pt"] = "Núcleos / Threads", ["en"] = "Cores / Threads" };
            target["baseBoostLabel"] = new() { ["pt"] = "Base / Boost", ["en"] = "Base / Boost" };
            target["cacheL3"] = new() { ["pt"] = "Cache L3", ["en"] = "L3 Cache" };
            target["socket"] = new() { ["pt"] = "Soquete", ["en"] = "Socket" };
            target["virtualizationLabel"] = new() { ["pt"] = "Virtualização habilitada", ["en"] = "Virtualization enabled" };

            target["gpuVram"] = new() { ["pt"] = "VRAM dedicada", ["en"] = "Dedicated VRAM" };
            target["gpuDirectX"] = new() { ["pt"] = "DirectX", ["en"] = "DirectX" };
            target["gpuDriver"] = new() { ["pt"] = "Versão do driver", ["en"] = "Driver version" };
            target["gpuMonitor"] = new() { ["pt"] = "Monitor", ["en"] = "Monitor" };
            target["gpuDisplay"] = new() { ["pt"] = "Resolução atual / Taxa (Hz)", ["en"] = "Resolution / Refresh (Hz)" };

            target["totalCapacityLabel"] = new() { ["pt"] = "Capacidade total", ["en"] = "Total capacity" };
            target["memType"] = new() { ["pt"] = "Tipo", ["en"] = "Type" };
            target["memSpeed"] = new() { ["pt"] = "Velocidade configurada", ["en"] = "Configured speed" };
            target["memSlots"] = new() { ["pt"] = "Slots usados de total", ["en"] = "Used slots of total" };
            target["memPartNo"] = new() { ["pt"] = "Part number", ["en"] = "Part number" };

            target["diskActivity"] = new() { ["pt"] = "Atividade do disco", ["en"] = "Disk activity" };
            target["generalSpecsSection"] = new() { ["pt"] = "ESPECIFICAÇÕES GERAIS DO SISTEMA", ["en"] = "GENERAL SYSTEM SPECIFICATIONS" };
            target["ramClean"] = new() { ["pt"] = "Limpeza Rápida de RAM", ["en"] = "Quick RAM Clean" };
            target["ramFreedMsg"] = new() { ["pt"] = "de RAM liberados com sucesso.", ["en"] = "of RAM successfully freed." };
            target["ramFreedFormat"] = new() { ["pt"] = "+{0:F0} MB de RAM liberados com sucesso.", ["en"] = "+{0:F0} MB of RAM freed successfully." };
            target["optimize"] = new() { ["pt"] = "Otimizar", ["en"] = "Optimize" };
            target["optimizingRam"] = new() { ["pt"] = "Otimizando...", ["en"] = "Optimizing..." };
            target["optimized"] = new() { ["pt"] = "Otimizado!", ["en"] = "Optimized!" };
        }
    }
}
