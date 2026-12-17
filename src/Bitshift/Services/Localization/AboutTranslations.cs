using System.Collections.Generic;

namespace Bitshift.Services.Localization
{
    internal static class AboutTranslations
    {
        public static void Register(IDictionary<string, Dictionary<string, string>> target)
        {
            target["aboutTitle"] = new() { ["pt"] = "Sobre & Suporte", ["en"] = "About & Support" };
            target["aboutSubtitle"] = new()
            {
                ["pt"] = "Interface nativa do Windows 11 para gerenciamento de diretivas de registro, telemetria de hardware e scripts standalone.",
                ["en"] = "Native Windows 11 interface for managing registry policies, hardware telemetry, and standalone scripts."
            };

            target["aboutArchTitle"] = new() { ["pt"] = "Arquitetura & Especificações", ["en"] = "Architecture & Specifications" };
            target["aboutPlatformLabel"] = new() { ["pt"] = "Plataforma", ["en"] = "Platform" };
            target["aboutPlatformValue"] = new() { ["pt"] = "Windows (.NET 10 • C# 13)", ["en"] = "Windows (.NET 10 • C# 13)" };
            target["aboutAppVersionLabel"] = new() { ["pt"] = "Versão do Aplicativo", ["en"] = "Application Version" };
            target["aboutExecModeLabel"] = new() { ["pt"] = "Modo de Execução", ["en"] = "Execution Mode" };
            target["aboutExecAdmin"] = new() { ["pt"] = "Administrador (UAC Elevado)", ["en"] = "Administrator (UAC Elevated)" };
            target["aboutExecStandard"] = new() { ["pt"] = "Usuário Padrão (User-Mode)", ["en"] = "Standard User (User-Mode)" };
            target["aboutLicenseLabel"] = new() { ["pt"] = "Licença", ["en"] = "License" };
            target["aboutLicenseValue"] = new() { ["pt"] = "MIT License (Código Aberto)", ["en"] = "MIT License (Open Source)" };
            target["aboutScriptIntegrityLabel"] = new() { ["pt"] = "Integridade (.bat)", ["en"] = "Script Integrity" };
            target["aboutScriptIntegrityOkFormat"] = new()
            {
                ["pt"] = "SHA-256 Verificado ({0}/{1})",
                ["en"] = "SHA-256 Verified ({0}/{1})"
            };
            target["aboutScriptIntegrityFailFormat"] = new()
            {
                ["pt"] = "Falha SHA-256 ({0})",
                ["en"] = "SHA-256 Alert ({0})"
            };
            target["aboutBinaryShaLabel"] = new() { ["pt"] = "SHA-256 (Binário)", ["en"] = "Binary SHA-256" };
            target["aboutBinaryShaUnavailable"] = new() { ["pt"] = "Indisponível", ["en"] = "Unavailable" };
            target["aboutBinaryShaTooltipFormat"] = new()
            {
                ["pt"] = "{0}: {1}\nClique para copiar o hash SHA-256 completo",
                ["en"] = "{0}: {1}\nClick to copy full SHA-256 hash"
            };
            target["aboutBinaryShaCopiedFormat"] = new()
            {
                ["pt"] = "Copiado • {0}",
                ["en"] = "Copied • {0}"
            };
            target["aboutRepoLabel"] = new() { ["pt"] = "Repositório Oficial", ["en"] = "Official Repository" };
            target["aboutRepoShort"] = new() { ["pt"] = "Alyson256/Bitshift", ["en"] = "Alyson256/Bitshift" };

            target["aboutSupportTitle"] = new() { ["pt"] = "Apoiar o Projeto", ["en"] = "Support the Project" };
            target["aboutSupportDesc"] = new()
            {
                ["pt"] = "Escolha uma plataforma para contribuir com o desenvolvimento (destaque sugerido por região; sua escolha fica salva no atalho lateral):",
                ["en"] = "Choose a platform to support ongoing development (regional suggestions highlighted; your choice is saved to the sidebar shortcut):"
            };
            target["aboutOpenSourceNotice"] = new()
            {
                ["pt"] = "O BitShift é 100% gratuito e open-source (Licença MIT), sem funções bloqueadas ou qualquer obrigatoriedade de pagamento. Qualquer contribuição é apenas uma doação voluntária para ajudar na manutenção do software.",
                ["en"] = "BitShift is 100% free and open-source (MIT License), with no locked features or obligation to pay. Any contribution is strictly a voluntary donation to support ongoing software maintenance."
            };

            // Voluntary Feedback Prompt & About Action
            target["aboutFeedbackBtn"] = new() { ["pt"] = "Avaliar BitShift", ["en"] = "Rate BitShift" };
            target["aboutFeedbackTooltip"] = new() { ["pt"] = "Envio opcional: conte se o BitShift ajudou seu PC e ajude a manter o projeto com novas atualizações.", ["en"] = "Optional feedback: let us know if BitShift helped your PC and help keep updates coming." };

            target["feedbackTitle"] = new() { ["pt"] = "Sua opinião ajuda o BitShift", ["en"] = "Help Improve BitShift" };
            target["feedbackSubtitle"] = new() { ["pt"] = "Como foi a otimização e eficiência do seu computador com o BitShift?", ["en"] = "How was your PC optimization and efficiency with BitShift?" };
            target["feedbackPrivacyNote"] = new() { ["pt"] = "Envio 100% opcional e anônimo — nenhum dado pessoal ou de hardware do seu PC é coletado.", ["en"] = "100% optional and anonymous — no personal data or PC hardware identifiers are collected." };
            target["feedbackLevel1"] = new() { ["pt"] = "Muito Ruim", ["en"] = "Very Poor" };
            target["feedbackLevel2"] = new() { ["pt"] = "Ruim", ["en"] = "Poor" };
            target["feedbackLevel3"] = new() { ["pt"] = "Aceitável", ["en"] = "Acceptable" };
            target["feedbackLevel4"] = new() { ["pt"] = "Bom", ["en"] = "Good" };
            target["feedbackLevel5"] = new() { ["pt"] = "Muito Bom", ["en"] = "Very Good" };
            target["feedbackSelectRating"] = new() { ["pt"] = "Selecione um nível de 1 a 5 antes de enviar.", ["en"] = "Please select a rating level before sending." };
            target["feedbackCommentLabel"] = new() { ["pt"] = "Comentário ou sugestão (opcional)", ["en"] = "Comment or suggestion (optional)" };
            target["feedbackCommentTooltip"] = new() { ["pt"] = "Ajude a manter o software com atualizações e funções úteis. Sem HTML ou caracteres especiais inválidos.", ["en"] = "Help keep the software updated with useful features. Plain text only (no HTML or invalid special syntax)." };
            target["feedbackCharCountFormat"] = new() { ["pt"] = "{0} / 280", ["en"] = "{0} / 280" };
            target["feedbackDontAsk"] = new() { ["pt"] = "Não mostrar novamente", ["en"] = "Don't show again" };
            target["feedbackSubmit"] = new() { ["pt"] = "Enviar", ["en"] = "Send" };
            target["feedbackSending"] = new() { ["pt"] = "Enviando...", ["en"] = "Sending..." };
            target["feedbackSuccess"] = new() { ["pt"] = "Obrigado pelo feedback! Isso ajuda muito a evoluir o BitShift.", ["en"] = "Thank you for the feedback! It really helps improve BitShift." };
            target["feedbackNotConfigured"] = new() { ["pt"] = "Endpoint do Supabase ainda não configurado neste build (defina SupabaseUrl e SupabaseAnonKey em AppLinks.cs).", ["en"] = "Supabase endpoint is not configured in this build yet (set SupabaseUrl and SupabaseAnonKey in AppLinks.cs)." };
            target["feedbackCooldownActive"] = new() { ["pt"] = "Aguarde alguns segundos antes de enviar outro feedback.", ["en"] = "Please wait a few seconds before sending another feedback." };
            target["feedbackLimitReached"] = new() { ["pt"] = "Você já enviou sua avaliação recente (limite de 1 envio a cada 15 dias / 2x por mês).", ["en"] = "You have already submitted recent feedback (limited to once every 15 days / 2x per month)." };
            target["feedbackCommentTooLong"] = new() { ["pt"] = "O comentário excede o limite de 280 caracteres.", ["en"] = "Comment exceeds the 280-character limit." };
            target["feedbackCommentInvalidChars"] = new() { ["pt"] = "Remova símbolos ou marcações inválidas (<, >, scripts ou sintaxe SQL) do comentário.", ["en"] = "Please remove invalid markup (<, >, script tags, or SQL-like syntax) from your comment." };
            target["feedbackCommentSpam"] = new() { ["pt"] = "O comentário contém repetição excessiva de caracteres.", ["en"] = "Comment contains excessive repeated characters." };
            target["feedbackHttpErrorFormat"] = new() { ["pt"] = "Erro ao enviar feedback (HTTP {0}).", ["en"] = "Failed to send feedback (HTTP {0})." };
            target["feedbackSendErrorFormat"] = new() { ["pt"] = "Não foi possível enviar no momento: {0}", ["en"] = "Could not send right now: {0}" };

            // Sidebar support shortcut & 6-day donation callout
            target["sidebarSupportDefault"] = new() { ["pt"] = "Apoiar", ["en"] = "Support" };
            target["sidebarSupportTooltipDefault"] = new()
            {
                ["pt"] = "Escolher plataforma de apoio em Sobre & Suporte",
                ["en"] = "Choose a support platform in About & Support"
            };
            target["sidebarSupportTooltipSavedFormat"] = new()
            {
                ["pt"] = "Abrir {0} (preferência salva)",
                ["en"] = "Open {0} (saved preference)"
            };
            target["supportActionDefault"] = new() { ["pt"] = "Apoiar o Projeto", ["en"] = "Support Project" };
            target["supportActionSavedFormat"] = new() { ["pt"] = "Apoiar via {0}", ["en"] = "Support via {0}" };

            target["kofiNudgeTitle"] = new() { ["pt"] = "Gostou do BitShift?", ["en"] = "Enjoying BitShift?" };
            target["kofiNudgeBody"] = new() { ["pt"] = "Atendeu suas expectativas? Ajude a manter o desenvolvimento e novas atualizações.", ["en"] = "Did it meet your expectations? Help support ongoing development and future updates." };
            target["kofiNudgeDismiss"] = new() { ["pt"] = "Agora não", ["en"] = "Not now" };
        }
    }
}
