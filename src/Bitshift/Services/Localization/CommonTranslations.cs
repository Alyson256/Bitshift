using System.Collections.Generic;

namespace Bitshift.Services.Localization
{
    internal static class CommonTranslations
    {
        public static void Register(IDictionary<string, Dictionary<string, string>> target)
        {
            // General UI & Sidebar
            target["theme"] = new() { ["pt"] = "Tema", ["en"] = "Theme" };
            target["dark"] = new() { ["pt"] = "Escuro", ["en"] = "Dark" };
            target["light"] = new() { ["pt"] = "Claro", ["en"] = "Light" };
            target["language"] = new() { ["pt"] = "Idioma", ["en"] = "Language" };
            target["energy"] = new() { ["pt"] = "Energia", ["en"] = "Power" };
            target["cancel"] = new() { ["pt"] = "Cancelar", ["en"] = "Cancel" };
            target["apply"] = new() { ["pt"] = "Aplicar", ["en"] = "Apply" };
            target["applying"] = new() { ["pt"] = "Aplicando...", ["en"] = "Applying..." };
            target["collapseSidebar"] = new() { ["pt"] = "Recolher menu lateral", ["en"] = "Collapse sidebar" };
            target["expandSidebar"] = new() { ["pt"] = "Expandir menu lateral", ["en"] = "Expand sidebar" };

            // Sidebar Footer, Navigation, Updates & Privileges
            target["overview"] = new() { ["pt"] = "Visão Geral", ["en"] = "Overview" };
            target["systemTweaks"] = new() { ["pt"] = "Ajustes de Sistema", ["en"] = "System Tweaks" };
            target["about"] = new() { ["pt"] = "Sobre", ["en"] = "About" };
            target["aboutAndSupport"] = new() { ["pt"] = "Sobre & Suporte", ["en"] = "About & Support" };
            target["checkUpdates"] = new() { ["pt"] = "Verificar atualizações", ["en"] = "Check for updates" };
            target["checkingUpdates"] = new() { ["pt"] = "Verificando...", ["en"] = "Checking..." };
            target["upToDate"] = new() { ["pt"] = "Atualizado", ["en"] = "Up to date" };
            target["updateAvailable"] = new() { ["pt"] = "Atualize", ["en"] = "Update" };
            target["updateError"] = new() { ["pt"] = "Indisponível", ["en"] = "Unavailable" };
            target["openRelease"] = new() { ["pt"] = "Baixar no GitHub", ["en"] = "Download on GitHub" };
            target["modeChipAdmin"] = new() { ["pt"] = "Admin Ativo", ["en"] = "Admin Active" };
            target["modeChipStandard"] = new() { ["pt"] = "Sem Admin", ["en"] = "Standard User" };
            target["adminHintActive"] = new() { ["pt"] = "Privilégios de Administrador ativos para ajustes do sistema e limpeza global de RAM.", ["en"] = "Administrator privileges active for system tweaks and global RAM cleanup." };
            target["adminHintRequired"] = new() { ["pt"] = "Executando sem privilégios de Administrador. Clique para reiniciar elevado (UAC) e liberar ajustes do sistema e limpeza global de RAM.", ["en"] = "Running without Administrator privileges. Click to restart elevated (UAC) for system tweaks and global RAM cleanup." };
            target["uacDialogTitle"] = new() { ["pt"] = "Privilégios UAC", ["en"] = "UAC Privileges" };
            target["uacAlreadyAdmin"] = new() { ["pt"] = "O BitShift já está sendo executado com privilégios de Administrador.", ["en"] = "BitShift is already running with Administrator privileges." };
            target["uacDeniedOrCancelled"] = new() { ["pt"] = "A solicitação de elevação foi negada ou cancelada.", ["en"] = "The elevation request was denied or cancelled." };
            target["uacPromptElevateTitle"] = new() { ["pt"] = "Elevação de Administrador Necessária", ["en"] = "Administrator Privileges Required" };
            target["uacPromptElevateTweaksMsg"] = new() { ["pt"] = "Esta operação requer privilégios de Administrador para aplicar ou reverter ajustes no Windows.\n\nDeseja reiniciar o BitShift como Administrador agora?", ["en"] = "This operation requires Administrator privileges to apply or revert Windows tweaks.\n\nRestart BitShift as Administrator now?" };
            target["uacPromptElevateCleanerMsg"] = new() { ["pt"] = "Limpar o Cache do Windows Update requer privilégios de Administrador.\n\nDeseja reiniciar o BitShift como Administrador agora? (Clique em Não para limpar apenas as demais categorias.)", ["en"] = "Cleaning the Windows Update Cache requires Administrator privileges.\n\nRestart BitShift as Administrator now? (Click No to clean only the remaining categories.)" };
            target["exitGuardTitle"] = new() { ["pt"] = "Operação em Andamento", ["en"] = "Operation in Progress" };
            target["exitGuardMsg"] = new() { ["pt"] = "Uma operação do sistema ainda está em andamento. Fechar o BitShift agora pode interromper reparos ou deixar serviços do Windows parados.\n\nDeseja realmente encerrar agora?", ["en"] = "A system operation is currently in progress. Closing BitShift now may interrupt repairs or leave Windows services stopped.\n\nAre you sure you want to exit now?" };
            target["operationBusyMsg"] = new() { ["pt"] = "Outra operação do sistema já está em andamento. Aguarde a conclusão antes de iniciar esta ação.", ["en"] = "Another system operation is already running. Wait for it to complete before starting this action." };

            // App-level Errors & Services
            target["startupErrorTitle"] = new() { ["pt"] = "BitShift — Erro de Inicialização", ["en"] = "BitShift — Startup Error" };
            target["startupErrorFormat"] = new() { ["pt"] = "Falha ao inicializar o BitShift:\n\n{0}", ["en"] = "Failed to initialize BitShift:\n\n{0}" };
            target["runtimeErrorTitle"] = new() { ["pt"] = "BitShift — Erro de Execução", ["en"] = "BitShift — Runtime Error" };
            target["runtimeErrorFormat"] = new() { ["pt"] = "Erro inesperado na interface do BitShift:\n\n{0}", ["en"] = "Unexpected UI error in BitShift:\n\n{0}" };

            // Execution / Mock service messages
            target["batchScriptNotFoundFormat"] = new() { ["pt"] = "[ERRO] Script não encontrado: {0}", ["en"] = "[ERROR] Script not found: {0}" };
            target["batchRunningScriptFormat"] = new() { ["pt"] = ">> Executando: {0} {1}", ["en"] = ">> Running: {0} {1}" };
            target["batchEmptyScript"] = new() { ["pt"] = "[!] Conteúdo do script .BAT está vazio.", ["en"] = "[!] .BAT script content is empty." };
            target["batchRunningTempFormat"] = new() { ["pt"] = ">> Executando script dinâmico ({0})...", ["en"] = ">> Running dynamic script ({0})..." };
            target["batchRequestingUac"] = new() { ["pt"] = "[INFO] Solicitando elevação de privilégios UAC (Administrador)...", ["en"] = "[INFO] Requesting UAC elevation (Administrator)..." };
            target["batchRunningPs"] = new() { ["pt"] = ">> Executando script PowerShell...", ["en"] = ">> Running PowerShell script..." };
            target["batchStartFailed"] = new() { ["pt"] = "Falha ao iniciar o processo.", ["en"] = "Failed to start process." };
            target["batchExitSuccessFormat"] = new() { ["pt"] = "[OK] Finalizado com sucesso (Código {0})", ["en"] = "[OK] Completed successfully (Exit code {0})" };
            target["batchExitWarnFormat"] = new() { ["pt"] = "[AVISO] Finalizado com aviso/código {0}", ["en"] = "[WARNING] Completed with warning/exit code {0}" };
            target["batchCancelledLog"] = new() { ["pt"] = "[AVISO] Operação cancelada pelo usuário.", ["en"] = "[WARNING] Operation cancelled by user." };
            target["batchCancelledErr"] = new() { ["pt"] = "Operação cancelada.", ["en"] = "Operation cancelled." };
            target["batchExceptionFormat"] = new() { ["pt"] = "[ERRO] Exceção na execução: {0}", ["en"] = "[ERROR] Execution exception: {0}" };
            target["batchIntegrityMismatchFormat"] = new()
            {
                ["pt"] = "[SEGURANÇA] Execução bloqueada: hash SHA-256 divergente em '{0}' (script modificado ou adulterado).",
                ["en"] = "[SECURITY] Execution blocked: SHA-256 hash mismatch in '{0}' (modified or tampered script)."
            };
            target["batchIntegrityUntrustedFormat"] = new()
            {
                ["pt"] = "[SEGURANÇA] Execução bloqueada: '{0}' não consta no manifesto SHA-256 oficial do BitShift.",
                ["en"] = "[SECURITY] Execution blocked: '{0}' is not in the official BitShift SHA-256 manifest."
            };
            target["batchIntegrityMissingFormat"] = new()
            {
                ["pt"] = "[SEGURANÇA] Execução bloqueada: dependência obrigatória '{0}' ausente ou ilegível.",
                ["en"] = "[SECURITY] Execution blocked: required dependency '{0}' is missing or unreadable."
            };
            target["mockSimulatingFormat"] = new() { ["pt"] = "[MOCK] Simulando {0}.", ["en"] = "[MOCK] Simulating {0}." };
            target["mockCancelledLog"] = new() { ["pt"] = "[AVISO] Operação mock cancelada.", ["en"] = "[WARNING] Mock operation cancelled." };
            target["mockUacDeniedLog"] = new() { ["pt"] = "[ERRO] UAC negado (simulado); nenhum comando foi executado.", ["en"] = "[ERROR] UAC denied (simulated); no command was executed." };
            target["mockUacDeniedErr"] = new() { ["pt"] = "UAC negado (simulado).", ["en"] = "UAC denied (simulated)." };
            target["mockFailedLogFormat"] = new() { ["pt"] = "[ERRO] Falha simulada ao executar {0}.", ["en"] = "[ERROR] Simulated failure while running {0}." };
            target["mockOutputDoneFormat"] = new() { ["pt"] = "[MOCK] {0} concluído sem executar comandos reais.", ["en"] = "[MOCK] {0} completed without running real commands." };
            target["mockSimDoneLog"] = new() { ["pt"] = "[OK] Simulação concluída.", ["en"] = "[OK] Simulation completed." };
            target["mockNetworkError"] = new() { ["pt"] = "Falha de rede simulada.", ["en"] = "Simulated network failure." };
            target["mockSimulatedError"] = new() { ["pt"] = "Falha simulada pelo modo mock.", ["en"] = "Simulated failure in mock mode." };
            target["mockInlineBat"] = new() { ["pt"] = "conteúdo .BAT", ["en"] = "inline .BAT script" };
            target["mockPsScript"] = new() { ["pt"] = "script PowerShell", ["en"] = "PowerShell script" };
            target["mockScriptPrefixFormat"] = new() { ["pt"] = "script {0}", ["en"] = "script {0}" };
        }
    }
}
