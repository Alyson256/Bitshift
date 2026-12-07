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
            target["aboutRepoLabel"] = new() { ["pt"] = "Repositório Oficial", ["en"] = "Official Repository" };
            target["aboutRepoShort"] = new() { ["pt"] = "Alyson256/Bitshift", ["en"] = "Alyson256/Bitshift" };

            target["aboutKofiTitle"] = new() { ["pt"] = "Apoiar via Ko-fi", ["en"] = "Support via Ko-fi" };
            target["aboutKofiDesc"] = new() { ["pt"] = "Projeto de código aberto e distribuição livre. Contribua com segurança pelo Ko-fi, sem exposição de dados pessoais ou bancários:", ["en"] = "Open-source and free software project. Support safely via Ko-fi without sharing personal or banking data:" };
            target["aboutKofiOpenBtn"] = new() { ["pt"] = "Abrir Ko-fi", ["en"] = "Open Ko-fi" };
            target["aboutKofiCopyBtn"] = new() { ["pt"] = "Copiar Link", ["en"] = "Copy Link" };
            target["aboutKofiCopied"] = new() { ["pt"] = "Link do Ko-fi copiado!", ["en"] = "Ko-fi link copied!" };
        }
    }
}
