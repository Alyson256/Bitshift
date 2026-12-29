using System.Collections.Generic;

namespace Bitshift.Services.Localization
{
    internal static class TweaksTranslations
    {
        public static void Register(IDictionary<string, Dictionary<string, string>> target)
        {
            target["custom"] = new() { ["pt"] = "Ajustes de Sistema", ["en"] = "System Tweaks" };
            target["customTitle"] = new() { ["pt"] = "Ajustes de Sistema", ["en"] = "System Tweaks" };
            target["customDesc"] = new() { ["pt"] = "Selecione opções individuais para montar sua otimização ideal.", ["en"] = "Select individual options to build your ideal optimization." };
            target["applySelected"] = new() { ["pt"] = "Aplicar Selecionados", ["en"] = "Apply Selected" };
            target["executing"] = new() { ["pt"] = "Executando...", ["en"] = "Executing..." };
            target["applied"] = new() { ["pt"] = "Aplicado!", ["en"] = "Applied!" };
            target["catPerf"] = new() { ["pt"] = "Desempenho", ["en"] = "Performance" };
            target["catPriv"] = new() { ["pt"] = "Privacidade", ["en"] = "Privacy" };
            target["catNet"] = new() { ["pt"] = "Rede", ["en"] = "Network" };
            target["catSys"] = new() { ["pt"] = "Sistema", ["en"] = "System" };
            target["catUi"] = new() { ["pt"] = "Interface", ["en"] = "Interface" };
            target["catRepair"] = new() { ["pt"] = "Reparo", ["en"] = "Repair" };
            target["catAll"] = new() { ["pt"] = "Todos", ["en"] = "All" };
            target["selectAll"] = new() { ["pt"] = "Marcar Todos", ["en"] = "Select All" };
            target["clearAll"] = new() { ["pt"] = "Desmarcar Todos", ["en"] = "Uncheck All" };
            target["undoAll"] = new() { ["pt"] = "Reverter", ["en"] = "Revert" };
            target["tweakAppliedBadge"] = new() { ["pt"] = "Aplicado", ["en"] = "Applied" };
            target["tweakExecutingBadge"] = new() { ["pt"] = "Executando...", ["en"] = "Executing..." };
            target["consoleTitle"] = new() { ["pt"] = "Console de Execução (.BAT)", ["en"] = "Execution Console (.BAT)" };
            target["consoleShow"] = new() { ["pt"] = "Console", ["en"] = "Console" };
            target["consoleHide"] = new() { ["pt"] = "Ocultar Console", ["en"] = "Hide Console" };
            target["clearLogs"] = new() { ["pt"] = "Limpar Logs", ["en"] = "Clear Logs" };
            target["statusReady"] = new() { ["pt"] = "Pronto para aplicar", ["en"] = "Ready to apply" };
            target["selectedCountFormat"] = new() { ["pt"] = "{0} selecionado(s)", ["en"] = "{0} selected" };
            target["clearAllTitle"] = new() { ["pt"] = "Desmarcar Todos os Ajustes", ["en"] = "Uncheck All Tweaks" };
            target["clearAllConfirmMsg"] = new() { ["pt"] = "Deseja desmarcar todos os ajustes selecionados em todas as categorias?", ["en"] = "Uncheck all selected tweaks across every category?" };
            target["confirmApplyTitle"] = new() { ["pt"] = "Confirmar Otimizações", ["en"] = "Confirm Optimizations" };
            target["confirmApplyMsgFormat"] = new() { ["pt"] = "Deseja realmente aplicar os {0} scripts de otimização selecionados no Windows?", ["en"] = "Apply the {0} selected optimization script(s) to Windows?" };
            target["confirmApplyNoRestoreMsgFormat"] = new() { ["pt"] = "Deseja aplicar os {0} script(s) selecionado(s)?\n\nRecomendação: \"Criar Ponto de Restauração\" (01_restore_point.bat) não está marcado. Recomenda-se criá-lo antes de aplicar alterações no sistema.", ["en"] = "Apply the {0} selected script(s)?\n\nRecommendation: \"Create System Restore Point\" (01_restore_point.bat) is not checked. Creating a restore point first is strongly recommended." };
            target["execStarting"] = new() { ["pt"] = "Executando otimizações selecionadas...", ["en"] = "Running selected optimizations..." };
            target["execItemFormat"] = new() { ["pt"] = "Executando: {0}...", ["en"] = "Running: {0}..." };
            target["execItemFailedFormat"] = new() { ["pt"] = "Falha ao executar: {0}.", ["en"] = "Failed to run: {0}." };
            target["execItemFailedWithErrorFormat"] = new() { ["pt"] = "Falha ao executar {0}: {1}", ["en"] = "Failed to run {0}: {1}" };
            target["execAllSuccess"] = new() { ["pt"] = "Otimizações aplicadas com sucesso!", ["en"] = "Optimizations applied successfully!" };
            target["execCompletedWithFailures"] = new() { ["pt"] = "Execução concluída com falhas em um ou mais ajustes. Verifique o console.", ["en"] = "Completed with failures in one or more tweaks. Check the console." };
            target["execErrorFormat"] = new() { ["pt"] = "Erro ao aplicar otimizações: {0}", ["en"] = "Error applying optimizations: {0}" };
            target["restorePointFailedContinueTitle"] = new() { ["pt"] = "Falha ao Criar Ponto de Restauração", ["en"] = "Restore Point Creation Failed" };
            target["restorePointFailedContinueMsg"] = new() { ["pt"] = "Não foi possível criar/verificar um Ponto de Restauração no Windows.\n\nDeseja continuar aplicando os demais ajustes mesmo sem Ponto de Restauração?", ["en"] = "Could not create/verify a Windows System Restore Point.\n\nDo you want to continue applying the remaining tweaks without a Restore Point?" };
            target["undoTitle"] = new() { ["pt"] = "Confirmar Reversão (Undo)", ["en"] = "Confirm Revert (Undo)" };
            target["undoConfirmMsg"] = new() { ["pt"] = "Deseja reverter as otimizações para os padrões do Windows?", ["en"] = "Revert all optimizations back to Windows defaults?" };
            target["undoRunning"] = new() { ["pt"] = "Revertendo alterações para padrões do Windows...", ["en"] = "Reverting changes to Windows defaults..." };
            target["undoSuccess"] = new() { ["pt"] = "Configurações restauradas com sucesso!", ["en"] = "Settings restored successfully!" };
            target["undoWarnings"] = new() { ["pt"] = "Reversão finalizada com avisos.", ["en"] = "Revert completed with warnings." };
            target["undoFailedFormat"] = new() { ["pt"] = "Falha ao reverter: {0}", ["en"] = "Revert failed: {0}" };
            target["undoErrorFormat"] = new() { ["pt"] = "Erro ao reverter: {0}", ["en"] = "Error reverting: {0}" };

            // Batch Tweaks
            target["tweakRestorePoint"] = new() { ["pt"] = "Criar Ponto de Restauração", ["en"] = "Create System Restore Point" };
            target["tweakRestorePointDesc"] = new() { ["pt"] = "Gera um ponto de restauração no Windows antes de qualquer alteração.", ["en"] = "Creates a Windows restore point before applying any changes." };
            target["tweakServices"] = new() { ["pt"] = "Serviços Desnecessários para Manual", ["en"] = "Set Non-Essential Services to Manual" };
            target["tweakServicesDesc"] = new() { ["pt"] = "Altera serviços não essenciais (telemetria, indexação e Xbox) para inicialização sob demanda.", ["en"] = "Sets non-essential telemetry, indexing, and Xbox services to on-demand manual start." };
            target["tweakRecall"] = new() { ["pt"] = "Desativar Windows Recall (Copilot+)", ["en"] = "Disable Windows Recall (Copilot+)" };
            target["tweakRecallDesc"] = new() { ["pt"] = "Bloqueia a captura contínua de tela e logs de IA do Windows 11 Recall.", ["en"] = "Blocks background screen captures and AI logging from Windows 11 Recall." };
            target["tweakTelemetry"] = new() { ["pt"] = "Desativar Telemetria & Diagnósticos", ["en"] = "Reduce Telemetry & Diagnostics" };
            target["tweakTelemetryDesc"] = new() { ["pt"] = "Define o nível de telemetria e diagnósticos do sistema para o mínimo de segurança.", ["en"] = "Sets system telemetry and diagnostics to minimal security level." };
            target["tweakPower"] = new() { ["pt"] = "Plano de Energia de High Performance", ["en"] = "High Performance Power Plan" };
            target["tweakPowerDesc"] = new() { ["pt"] = "Ativa o plano High Performance nativo e desativa suspensão de portas USB e discos.", ["en"] = "Activates native High Performance plan and disables USB/disk sleep latency spikes." };
            target["tweakVisual"] = new() { ["pt"] = "Otimizações de Fluidez & Visual", ["en"] = "Visual Fluidity & Latency Tweaks" };
            target["tweakVisualDesc"] = new() { ["pt"] = "Acelera animações de janelas, menus e resposta de cliques na interface.", ["en"] = "Accelerates window animations, menu speeds, and input responsiveness." };
            target["tweakNetwork"] = new() { ["pt"] = "Otimização de Rede & Latência (TCP)", ["en"] = "Network & Latency Optimization (TCP)" };
            target["tweakNetworkDesc"] = new() { ["pt"] = "Ajusta parâmetros de buffer TCP/IP, acelera resolução DNS e diminui ping de pacotes.", ["en"] = "Tunes TCP/IP buffers, accelerates DNS caching, and reduces packet ping jitter." };
            target["tweakPrivacy"] = new() { ["pt"] = "Privacidade Avançada & Rastreamento", ["en"] = "Advanced Privacy & Ad Tracking" };
            target["tweakPrivacyDesc"] = new() { ["pt"] = "Desativa ID de publicidade, sugestões do Menu Iniciar e telemetria de digitação (preserva Windows Hello).", ["en"] = "Disables advertising ID, Start menu suggestions, and typing telemetry (preserves Windows Hello)." };
            target["tweakStartup"] = new() { ["pt"] = "Auditoria de Inicialização (Somente Leitura)", ["en"] = "Startup Entry Audit (Read-Only)" };
            target["tweakStartupDesc"] = new() { ["pt"] = "Lista programas e tarefas agendadas na inicialização do Windows sem alterar nada no sistema.", ["en"] = "Scans Windows startup registry entries and logon tasks without modifying your system." };
            target["tweakBloatware"] = new() { ["pt"] = "Remoção de Bloatware Puro & Promocionais", ["en"] = "Remove Pure Bloatware & Sponsored Apps" };
            target["tweakBloatwareDesc"] = new() { ["pt"] = "Remove pacotes promocionais/Bing preservando Teams (Trabalho/Escola), Outlook, OneDrive, Xbox e mídia.", ["en"] = "Removes promotional/Bing UWP bloatware while preserving Work Teams, Outlook, OneDrive, Xbox, and media apps." };
            target["tweakCleanup"] = new() { ["pt"] = "Limpeza Profunda de Cache e Temporários", ["en"] = "Deep Cache & Temp Cleanup" };
            target["tweakCleanupDesc"] = new() { ["pt"] = "Limpa cache DNS, Windows Update e pastas temporárias (sem tocar na Lixeira).", ["en"] = "Clears DNS cache, Windows Update downloads, and temp folders without touching the Recycle Bin." };
            target["tweakWin11Debloat"] = new() { ["pt"] = "Debloat Windows 11 Completo", ["en"] = "Complete Windows 11 Debloat" };
            target["tweakWin11DebloatDesc"] = new() { ["pt"] = "Desativa Copilot, Recall, widgets, anúncios e remove bloatware promocional UWP.", ["en"] = "Disables Copilot, Recall, widgets, ad suggestions, and removes pure promotional UWP bloatware." };
            target["tweakFlushDns"] = new() { ["pt"] = "Limpar Cache DNS & Rede (Flush DNS)", ["en"] = "Flush DNS & Refresh Network Cache" };
            target["tweakFlushDnsDesc"] = new() { ["pt"] = "Limpa o cache resolvedor DNS, tabela ARP e renova registros DNS sem desconectar.", ["en"] = "Clears Windows DNS resolver and ARP caches and refreshes DNS entries without dropping links." };
            target["tweakDisableEee"] = new() { ["pt"] = "Desativar Economia de Energia Ethernet (EEE)", ["en"] = "Disable Ethernet Power Saving & EEE" };
            target["tweakDisableEeeDesc"] = new() { ["pt"] = "Desativa EEE e economia de energia em placas Ethernet cabeadas (preserva Wi-Fi e Wake-on-LAN).", ["en"] = "Disables EEE and power saving on wired Ethernet adapters (preserves Wi-Fi and Wake-on-LAN)." };
            target["tweakRepairSfc"] = new() { ["pt"] = "Verificar Arquivos do Sistema (sfc /scannow)", ["en"] = "System File Checker (sfc /scannow)" };
            target["tweakRepairSfcDesc"] = new() { ["pt"] = "Verifica e repara a integridade de arquivos protegidos do sistema Windows.", ["en"] = "Scans and repairs corrupted or missing protected Windows system files." };
            target["tweakRepairDism"] = new() { ["pt"] = "Reparar Imagem do Sistema (DISM RestoreHealth)", ["en"] = "DISM System Image Repair" };
            target["tweakRepairDismDesc"] = new() { ["pt"] = "Executa CheckHealth e RestoreHealth na loja de componentes do Windows.", ["en"] = "Runs DISM CheckHealth and RestoreHealth to repair the Windows component store." };
            target["tweakRepairChkdsk"] = new() { ["pt"] = "Verificar Integridade do Disco (chkdsk /scan)", ["en"] = "Disk Integrity Scan (chkdsk /scan)" };
            target["tweakRepairChkdskDesc"] = new() { ["pt"] = "Executa verificação online do volume NTFS do sistema sem forçar reinicialização.", ["en"] = "Runs a live online NTFS volume integrity scan without forcing an immediate reboot." };
            target["tweakRepairWu"] = new() { ["pt"] = "Reparar Componentes do Windows Update", ["en"] = "Repair Windows Update Components" };
            target["tweakRepairWuDesc"] = new() { ["pt"] = "Limpa caches SoftwareDistribution/catroot2 e reinicia os serviços de atualização.", ["en"] = "Resets SoftwareDistribution/catroot2 caches and restarts BITS and Windows Update services." };
        }
    }
}
