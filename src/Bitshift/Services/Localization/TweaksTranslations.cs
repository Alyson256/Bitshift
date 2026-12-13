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
            target["execErrorFormat"] = new() { ["pt"] = "Erro ao aplicar otimizações: {0}", ["en"] = "Error applying optimizations: {0}" };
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
            target["tweakServicesDesc"] = new() { ["pt"] = "Altera serviços de telemetria, biometria e Xbox para inicialização sob demanda.", ["en"] = "Sets telemetry, biometrics, and Xbox services to on-demand manual start." };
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
            target["tweakPrivacyDesc"] = new() { ["pt"] = "Desativa ID de publicidade, sugestões de inicialização e histórico de digitação.", ["en"] = "Disables advertising ID, start menu suggestions, and typing history tracking." };
            target["tweakStartup"] = new() { ["pt"] = "Limpeza de Inicialização", ["en"] = "Startup Cleanup & Delay Removal" };
            target["tweakStartupDesc"] = new() { ["pt"] = "Desativa atrasos artificiais de boot no registro do Windows no carregamento de aplicativos.", ["en"] = "Removes artificial startup delay keys in the Windows registry during system logon." };
            target["tweakBloatware"] = new() { ["pt"] = "Remoção de Bloatware & Apps UWP", ["en"] = "Remove Bloatware & UWP Apps" };
            target["tweakBloatwareDesc"] = new() { ["pt"] = "Remove pacotes promocionais do Windows (Cortana, Notícias, Jogos pré-instalados).", ["en"] = "Removes preinstalled promotional Windows apps and useless background UWP packages." };
            target["tweakCleanup"] = new() { ["pt"] = "Limpeza Profunda de Cache e Temporários", ["en"] = "Deep Cache & Temp Cleanup" };
            target["tweakCleanupDesc"] = new() { ["pt"] = "Limpa caches de atualização do Windows, arquivos temporários de usuários e Prefetch.", ["en"] = "Clears Windows Update caches, user temp folders, crash dumps, and stale prefetch." };
            target["tweakWin11Debloat"] = new() { ["pt"] = "Debloat Windows 11 Completo", ["en"] = "Complete Windows 11 Debloat" };
            target["tweakWin11DebloatDesc"] = new() { ["pt"] = "Expurga apps UWP, Copilot, Recall, widgets da barra de tarefas e anúncios patrocinados.", ["en"] = "Removes UWP bloatware, Copilot, Recall, taskbar widgets, and sponsored suggestions." };
            target["tweakFlushDns"] = new() { ["pt"] = "Limpar Cache DNS & Rede (Flush DNS)", ["en"] = "Flush DNS & Refresh Network Cache" };
            target["tweakFlushDnsDesc"] = new() { ["pt"] = "Limpa o cache resolvedor DNS, tabela ARP e renova registros DNS sem desconectar.", ["en"] = "Clears Windows DNS resolver and ARP caches and refreshes DNS entries without dropping links." };
            target["tweakDisableEee"] = new() { ["pt"] = "Desativar Economia de Energia Ethernet (EEE)", ["en"] = "Disable Ethernet Power Saving & EEE" };
            target["tweakDisableEeeDesc"] = new() { ["pt"] = "Desativa Energy-Efficient Ethernet (EEE), Green Ethernet e suspensão do adaptador de rede.", ["en"] = "Disables Energy-Efficient Ethernet (EEE), Green Ethernet, and network adapter sleep saving." };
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
