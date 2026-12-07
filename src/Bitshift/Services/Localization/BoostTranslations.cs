using System.Collections.Generic;

namespace Bitshift.Services.Localization
{
    internal static class BoostTranslations
    {
        public static void Register(IDictionary<string, Dictionary<string, string>> target)
        {
            target["boostTitle"] = new() { ["pt"] = "PC Boost", ["en"] = "PC Boost" };
            target["boostDesc"] = new() { ["pt"] = "Modos de energia do sistema, limpeza de arquivos datados/temporários e otimização imediata de RAM.", ["en"] = "System power modes, dated/temporary files cleanup, and instant RAM optimization." };

            target["boostPowerSection"] = new() { ["pt"] = "MODOS DE ENERGIA DO SISTEMA", ["en"] = "SYSTEM POWER MODES" };
            target["boostEcoTitle"] = new() { ["pt"] = "Economia (Eco)", ["en"] = "Power Saver (Eco)" };
            target["boostEcoDesc"] = new() { ["pt"] = "Reduz consumo energético e clocks ociosos mantendo responsividade estável.", ["en"] = "Reduces power draw and idle clocks while keeping smooth responsiveness." };
            target["boostEcoBtn"] = new() { ["pt"] = "Ativar Eco", ["en"] = "Activate Eco" };

            target["boostBalancedTitle"] = new() { ["pt"] = "Equilibrado", ["en"] = "Balanced" };
            target["boostBalancedDesc"] = new() { ["pt"] = "Equilíbrio dinâmico padrão do Windows entre desempenho e eficiência.", ["en"] = "Windows default dynamic balance between performance and efficiency." };
            target["boostBalancedBtn"] = new() { ["pt"] = "Ativar Equilibrado", ["en"] = "Activate Balanced" };

            target["boostPerfTitle"] = new() { ["pt"] = "Alto Desempenho", ["en"] = "High Performance" };
            target["boostPerfDesc"] = new() { ["pt"] = "Prioriza máxima frequência de CPU e menor latência de resposta.", ["en"] = "Prioritizes maximum CPU frequency and lowest response latency." };
            target["boostPerfBtn"] = new() { ["pt"] = "Ativar Alto Desempenho", ["en"] = "Activate High Perf" };
            target["boostActiveBadge"] = new() { ["pt"] = "ATIVO", ["en"] = "ACTIVE" };
            target["boostPowerActivatedFormat"] = new() { ["pt"] = "Modo '{0}' ativado ({1}).", ["en"] = "Profile '{0}' activated ({1})." };
            target["boostPowerAppliedFormat"] = new() { ["pt"] = "Plano aplicado ({0}).", ["en"] = "Power plan applied ({0})." };
            target["boostPowerSimulatedFormat"] = new() { ["pt"] = "Plano '{0}' aplicado (simulado).", ["en"] = "Profile '{0}' applied (simulated)." };
            target["boostPowerEmpty"] = new() { ["pt"] = "Nenhum plano de energia disponível no cenário vazio.", ["en"] = "No power plan available in empty scenario." };
            target["boostPowerUnknown"] = new() { ["pt"] = "Perfil de energia desconhecido.", ["en"] = "Unknown power profile." };

            target["boostCleanerSection"] = new() { ["pt"] = "LIMPEZA DE ARQUIVOS DATADOS E CACHE", ["en"] = "DATED FILES & CACHE CLEANUP" };
            target["boostTotalScanned"] = new() { ["pt"] = "Total analisado:", ["en"] = "Total scanned:" };
            target["boostWinCache"] = new() { ["pt"] = "Cache do Windows (Prefetch, D3DSCache, Miniaturas)", ["en"] = "Windows Cache (Prefetch, D3DSCache, Thumbnails)" };
            target["boostTempFiles"] = new() { ["pt"] = "Arquivos Temporários (%TEMP% e Windows\\Temp)", ["en"] = "Temporary Files (%TEMP% and Windows\\Temp)" };
            target["boostUpdateCache"] = new() { ["pt"] = "Cache do Windows Update (SoftwareDistribution)", ["en"] = "Windows Update Cache (SoftwareDistribution)" };
            target["boostOldLogs"] = new() { ["pt"] = "Logs Antigos e Relatórios de Falha (WER / CrashDumps)", ["en"] = "Old Logs & Crash Reports (WER / CrashDumps)" };
            target["boostUnusedFilesFormat"] = new() { ["pt"] = "Arquivos Inativos / Datados (Downloads & Temp > {0} dias)", ["en"] = "Dated / Inactive Files (Downloads & Temp > {0} days)" };
            target["boostMinAge"] = new() { ["pt"] = "Idade mínima:", ["en"] = "Min age:" };
            target["boostDaysSuffix"] = new() { ["pt"] = "{0}d", ["en"] = "{0}d" };
            target["boostRescan"] = new() { ["pt"] = "Reanalisar", ["en"] = "Rescan" };
            target["boostCleanSelected"] = new() { ["pt"] = "Limpar Selecionados", ["en"] = "Clean Selected" };
            target["boostSelectAtLeastOne"] = new() { ["pt"] = "Selecione ao menos uma categoria para limpar.", ["en"] = "Select at least one category to clean." };
            target["boostCleanResultFormat"] = new() { ["pt"] = "Limpeza concluída: {0:F1} MB liberados ({1} arquivo(s)).", ["en"] = "Cleanup finished: {0:F1} MB freed ({1} file(s))." };

            target["boostRamSection"] = new() { ["pt"] = "OTIMIZAÇÃO DE MEMÓRIA RAM", ["en"] = "RAM MEMORY OPTIMIZATION" };
            target["boostRamInUse"] = new() { ["pt"] = "Em uso", ["en"] = "In use" };
            target["boostRamFree"] = new() { ["pt"] = "Livre", ["en"] = "Free" };
            target["boostRamDesc"] = new() { ["pt"] = "Compacta a memória gerenciada (.NET GC) e reduz o working set apenas do processo BITSHIFT (anti-cheat safe).", ["en"] = "Compacts managed memory (.NET GC) and trims the working set of the BITSHIFT process only (anti-cheat safe)." };
            target["boostCleanRamBtn"] = new() { ["pt"] = "Limpar RAM", ["en"] = "Clean RAM" };
            target["boostRamResultFormat"] = new() { ["pt"] = "RAM do aplicativo otimizada ({0}): {1:F1} MB liberados.", ["en"] = "Application RAM optimized ({0}): {1:F1} MB freed." };
        }
    }
}
