using System.Collections.Generic;

namespace Bitshift.Services.Localization
{
    internal static class BoostTranslations
    {
        public static void Register(IDictionary<string, Dictionary<string, string>> target)
        {
            target["boostTitle"] = new() { ["pt"] = "PC Boost", ["en"] = "PC Boost" };
            target["boostDesc"] = new() { ["pt"] = "Modos de operação rápidos e seguros: ajuste energia e limpeza instantânea sem alterar o Registro crítico ou exigir reinicialização.", ["en"] = "Fast and safe operation modes: adjust power and run instant cleanup without modifying critical registry keys or requiring a reboot." };

            // Sub-tabs
            target["boostTabPower"] = new() { ["pt"] = "Perfis de Energia", ["en"] = "Power Profiles" };
            target["boostTabCleaner"] = new() { ["pt"] = "Limpeza do Sistema", ["en"] = "System Cleanup" };
            target["boostTabRam"] = new() { ["pt"] = "Limpeza de RAM", ["en"] = "RAM Cleanup" };

            // Power Profiles section
            target["boostPowerSection"] = new() { ["pt"] = "Perfis de Energia (1 Clique)", ["en"] = "Power Profiles (1 Click)" };
            target["boostPowerDesc"] = new() { ["pt"] = "Alterne apenas o plano de energia do Windows imediatamente — sem alterar Registro, sem Ponto de Restauração e sem exigir reinicialização.", ["en"] = "Switch only the active Windows power plan immediately — no registry edits, no Restore Point required, and no reboot." };

            target["boostEcoTitle"] = new() { ["pt"] = "Economia de Energia", ["en"] = "Power Saver" };
            target["boostEcoDesc"] = new() { ["pt"] = "Ideal para navegação, estudo e uso em bateria, reduzindo aquecimento e consumo elétrico.", ["en"] = "Ideal for browsing, study, and battery usage, lowering heat and power consumption." };
            target["boostEcoBullet1"] = new() { ["pt"] = "Ativa plano Economia de Energia via powercfg", ["en"] = "Activates Power Saver plan via powercfg" };
            target["boostEcoBullet2"] = new() { ["pt"] = "Reduz frequência ociosa da CPU e consumo térmico", ["en"] = "Lowers idle CPU clocks and thermal output" };
            target["boostEcoBullet3"] = new() { ["pt"] = "Reversível com 1 clique para Equilibrado", ["en"] = "Reversible in 1 click back to Balanced" };

            target["boostBalancedTitle"] = new() { ["pt"] = "Equilibrado", ["en"] = "Balanced" };
            target["boostBalancedDesc"] = new() { ["pt"] = "Plano padrão recomendado para uso diário, balanceando energia e resposta sob demanda.", ["en"] = "Recommended default plan for daily use, balancing power efficiency and on-demand response." };
            target["boostBalancedBullet1"] = new() { ["pt"] = "Ativa plano Equilibrado nativo via powercfg", ["en"] = "Activates native Balanced plan via powercfg" };
            target["boostBalancedBullet2"] = new() { ["pt"] = "Escala energia da CPU conforme a carga atual", ["en"] = "Scales CPU power dynamically with current load" };
            target["boostBalancedBullet3"] = new() { ["pt"] = "Estado padrão sem alterações no Registro", ["en"] = "Default Windows behavior with zero registry edits" };

            target["boostPerfTitle"] = new() { ["pt"] = "Desempenho Máximo", ["en"] = "High Performance" };
            target["boostPerfDesc"] = new() { ["pt"] = "Entrega resposta imediata de energia e clock máximo para jogos e cargas pesadas.", ["en"] = "Delivers immediate power response and sustained clocks for gaming and heavy workloads." };
            target["boostPerfBullet1"] = new() { ["pt"] = "Ativa High / Ultimate Performance via powercfg", ["en"] = "Activates High / Ultimate Performance via powercfg" };
            target["boostPerfBullet2"] = new() { ["pt"] = "Mantém resposta máxima de energia e clock da CPU", ["en"] = "Maintains peak power readiness and CPU clock response" };
            target["boostPerfBullet3"] = new() { ["pt"] = "Elimina estados ociosos agressivos de economia", ["en"] = "Avoids aggressive idle power-saving throttling" };

            target["boostActivateBtn"] = new() { ["pt"] = "Ativar Modo", ["en"] = "Activate Mode" };
            target["boostActiveBtn"] = new() { ["pt"] = "Modo Ativo", ["en"] = "Active Mode" };
            target["boostAlreadyActiveFormat"] = new() { ["pt"] = "O modo '{0}' já está ativo no momento.", ["en"] = "The '{0}' mode is already active." };
            target["boostPowerActivatedFormat"] = new() { ["pt"] = "Modo '{0}' ativado ({1}).", ["en"] = "Profile '{0}' activated ({1})." };
            target["boostPowerAppliedFormat"] = new() { ["pt"] = "Plano aplicado ({0}).", ["en"] = "Power plan applied ({0})." };
            target["boostPowerSimulatedFormat"] = new() { ["pt"] = "Plano '{0}' aplicado (simulado).", ["en"] = "Profile '{0}' applied (simulated)." };
            target["boostPowerEmpty"] = new() { ["pt"] = "Nenhum plano de energia disponível no cenário vazio.", ["en"] = "No power plan available in empty scenario." };
            target["boostPowerUnknown"] = new() { ["pt"] = "Perfil de energia desconhecido.", ["en"] = "Unknown power profile." };

            // System Cleanup section
            target["boostCleanerSection"] = new() { ["pt"] = "Limpeza de Arquivos Datados e Cache", ["en"] = "Dated Files & Cache Cleanup" };
            target["boostCleanerDesc"] = new() { ["pt"] = "Remove caches temporários e arquivos antigos com segurança, mantendo seus documentos intactos.", ["en"] = "Safely cleans temporary caches and aged files while keeping personal documents untouched." };
            target["boostTotalScanned"] = new() { ["pt"] = "Total analisado:", ["en"] = "Total scanned:" };
            target["boostWinCache"] = new() { ["pt"] = "Cache Gráfico e de Miniaturas (D3DSCache, Thumbnails)", ["en"] = "Graphics & Thumbnail Cache (D3DSCache, Thumbnails)" };
            target["boostTempFiles"] = new() { ["pt"] = "Arquivos Temporários (%TEMP% e Windows\\Temp)", ["en"] = "Temporary Files (%TEMP% and Windows\\Temp)" };
            target["boostUpdateCache"] = new() { ["pt"] = "Cache do Windows Update (SoftwareDistribution — requer Admin)", ["en"] = "Windows Update Cache (SoftwareDistribution — requires Admin)" };
            target["boostOldLogs"] = new() { ["pt"] = "Logs Antigos (> 7 dias) e Relatórios de Falha (WER / CrashDumps)", ["en"] = "Old Logs (> 7 days) & Crash Reports (WER / CrashDumps)" };
            target["boostUnusedFilesFormat"] = new() { ["pt"] = "Downloads Incompletos / Temporários (> {0} dias — envia para a Lixeira)", ["en"] = "Incomplete / Temporary Downloads (> {0} days — moves to Recycle Bin)" };
            target["boostRecycleBin"] = new() { ["pt"] = "Esvaziar Lixeira do Windows (exclusão permanente)", ["en"] = "Empty Windows Recycle Bin (permanent deletion)" };
            target["boostRescan"] = new() { ["pt"] = "Reanalisar", ["en"] = "Rescan" };
            target["boostCleanSelected"] = new() { ["pt"] = "Limpar Selecionados", ["en"] = "Clean Selected" };
            target["boostSelectAtLeastOne"] = new() { ["pt"] = "Selecione ao menos uma categoria para limpar.", ["en"] = "Select at least one category to clean." };
            target["boostCleanResultFormat"] = new() { ["pt"] = "Limpeza concluída: {0:F1} MB liberados ({1} arquivo(s)).", ["en"] = "Cleanup finished: {0:F1} MB freed ({1} file(s))." };
            target["boostCleanAdminSkippedFormat"] = new() { ["pt"] = "Limpeza parcial ({0:F1} MB liberados, {1} arquivo(s)). Cache do Windows Update foi ignorado por exigir modo Administrador.", ["en"] = "Partial cleanup ({0:F1} MB freed, {1} file(s)). Windows Update Cache was skipped because it requires Administrator mode." };

            // RAM Cleanup section
            target["boostRamSection"] = new() { ["pt"] = "Otimização de Memória RAM", ["en"] = "RAM Memory Optimization" };
            target["boostRamInUse"] = new() { ["pt"] = "Em uso", ["en"] = "In use" };
            target["boostRamFree"] = new() { ["pt"] = "Livre", ["en"] = "Free" };
            target["boostRamDesc"] = new() { ["pt"] = "Libera o cache em espera do Windows (Standby List) e memória inativa. Execute como Admin para limpeza global.", ["en"] = "Purges the Windows Standby List cache and inactive memory. Run as Admin for global cleanup." };
            target["boostCleanRamBtn"] = new() { ["pt"] = "Limpar RAM", ["en"] = "Clean RAM" };
            target["boostProcessSingular"] = new() { ["pt"] = "processo", ["en"] = "process" };
            target["boostProcessPlural"] = new() { ["pt"] = "processos", ["en"] = "processes" };
            target["boostRamResultFormat"] = new() { ["pt"] = "Cache de RAM do sistema limpo ({0}): {1:F1} MB liberados ({2} {3}).", ["en"] = "System RAM cache cleared ({0}): {1:F1} MB freed ({2} {3})." };
            target["boostRamPartialResultFormat"] = new() { ["pt"] = "Working set do usuário limpo ({0}): {1:F1} MB liberados ({2} {3}). Execute como Admin para limpar o cache global.", ["en"] = "User working sets trimmed ({0}): {1:F1} MB freed ({2} {3}). Run as Admin to clear global standby cache." };
            target["boostRamMockDisabled"] = new() { ["pt"] = "Limpeza de cache de RAM do sistema desativada no modo mock (use a versão Release).", ["en"] = "System RAM cache cleanup is disabled in mock mode (use the Release build)." };
        }
    }
}
