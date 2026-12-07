using System.Collections.Generic;

namespace Bitshift.Services.Localization
{
    internal static class CommonTranslations
    {
        public static void Register(IDictionary<string, Dictionary<string, string>> target)
        {
            // Tooltips
            target["tooltipDpc"] = new() { ["pt"] = "Mede o pico de tempo de drivers processando tarefas adiadas. Valores altos causam engasgos (stuttering) no sistema.", ["en"] = "Measures peak driver latency processing deferred tasks. High values cause system stuttering." };
            target["tooltipIsr"] = new() { ["pt"] = "Mede o tempo que o processador gasta lidando com interrupções de hardware (como mouse/teclado). Valores altos causam atrasos (input lag).", ["en"] = "Measures the time the processor spends handling hardware interrupts (like mouse/keyboard). High values cause input lag." };
            target["tooltipPagefaults"] = new() { ["pt"] = "Ocorre quando o sistema precisa buscar no disco dados que deveriam estar na RAM. Quanto menor, mais rápido o sistema responde.", ["en"] = "Occurs when the system has to fetch data from the disk that should be in the RAM. The lower, the faster the system responds." };
            target["tooltipReliability"] = new() { ["pt"] = "Indica a capacidade do sistema de lidar com áudio, vídeo e jogos sem engasgos, quedas de quadros ou desfoque de movimento.", ["en"] = "Indicates the system's ability to handle audio, video, and gaming without stutters, dropped frames, or motion blur." };
            target["tooltipCpu"] = new() { ["pt"] = "Unidade Central de Processamento. Mede o nível de atividade do processador principal.", ["en"] = "Central Processing Unit. Measures the activity level of the main processor." };
            target["tooltipGpu"] = new() { ["pt"] = "Unidade de Processamento Gráfico. Mede o nível de atividade da placa de vídeo.", ["en"] = "Graphics Processing Unit. Measures the activity level of the graphics card." };
            target["tooltipRam"] = new() { ["pt"] = "Memória de Acesso Aleatório. Mede a quantidade de memória volátil em uso.", ["en"] = "Random Access Memory. Measures the amount of volatile memory in use." };
            target["tooltipDisk"] = new() { ["pt"] = "Mede a taxa de leitura e escrita do armazenamento (SSD/HDD).", ["en"] = "Measures the read and write rate of the system storage (SSD/HDD)." };
            target["tooltipEnergy"] = new() { ["pt"] = "Mede o consumo elétrico estimado do sistema em tempo real (Watts).", ["en"] = "Measures the estimated electrical power consumption of the system in real-time (Watts)." };

            // General UI & Sidebar
            target["coreEngine"] = new() { ["pt"] = "Motor Central", ["en"] = "Core Engine" };
            target["theme"] = new() { ["pt"] = "Tema", ["en"] = "Theme" };
            target["dark"] = new() { ["pt"] = "Escuro", ["en"] = "Dark" };
            target["light"] = new() { ["pt"] = "Claro", ["en"] = "Light" };
            target["language"] = new() { ["pt"] = "Idioma", ["en"] = "Language" };
            target["energy"] = new() { ["pt"] = "Energia", ["en"] = "Power" };
            target["waitingData"] = new() { ["pt"] = "Aguardando...", ["en"] = "Waiting..." };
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
            target["sidebarProfile"] = new() { ["pt"] = "Perfil", ["en"] = "Profile" };
            target["sidebarColor"] = new() { ["pt"] = "Cor", ["en"] = "Color" };
            target["sidebarAdminBtn"] = new() { ["pt"] = "Modo ADM (UAC)", ["en"] = "Admin Mode (UAC)" };
            target["modeAdmin"] = new() { ["pt"] = "Modo Administrador (Elevado)", ["en"] = "Administrator Mode (Elevated)" };
            target["modeStandard"] = new() { ["pt"] = "Modo Seguro (Ring-3)", ["en"] = "Standard Mode (Ring-3)" };
            target["modeChipAdmin"] = new() { ["pt"] = "Admin Ativo", ["en"] = "Admin Active" };
            target["modeChipStandard"] = new() { ["pt"] = "Modo padrão", ["en"] = "Standard mode" };
            target["adminHintActive"] = new() { ["pt"] = "Acesso elevado ativo para otimizações.", ["en"] = "Elevated access active for system tweaks." };
            target["adminHintRequired"] = new() { ["pt"] = "Requer Admin para aplicar alterações.", ["en"] = "Admin privileges required to apply tweaks." };
            target["uacDialogTitle"] = new() { ["pt"] = "Privilégios UAC", ["en"] = "UAC Privileges" };
            target["uacAlreadyAdmin"] = new() { ["pt"] = "O BITSHIFT já está sendo executado com privilégios de Administrador.", ["en"] = "BITSHIFT is already running with Administrator privileges." };
            target["uacDeniedOrCancelled"] = new() { ["pt"] = "A solicitação de elevação foi negada ou cancelada.", ["en"] = "The elevation request was denied or cancelled." };

            // App-level Errors & Services
            target["startupErrorTitle"] = new() { ["pt"] = "BITSHIFT — Erro de Inicialização", ["en"] = "BITSHIFT — Startup Error" };
            target["startupErrorFormat"] = new() { ["pt"] = "Falha ao inicializar o BITSHIFT:\n\n{0}", ["en"] = "Failed to initialize BITSHIFT:\n\n{0}" };
            target["runtimeErrorTitle"] = new() { ["pt"] = "BITSHIFT — Erro de Execução", ["en"] = "BITSHIFT — Runtime Error" };
            target["runtimeErrorFormat"] = new() { ["pt"] = "Erro inesperado na interface do BITSHIFT:\n\n{0}", ["en"] = "Unexpected UI error in BITSHIFT:\n\n{0}" };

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
